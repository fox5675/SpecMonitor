// Spec Monitor App Official 0.1
// Entwickler: Fox, mit Unterstützung von KI (Claude)
//
// Der Android-Teil: Vollbild, Querformat, Display an, PC-Suche im WLAN,
// Hintergrundbild, Helligkeit, Autostart. Die Anzeige selbst ist die Webseite
// in app/src/main/assets/web/index.html.

package de.fox.specmonitor

import android.app.Activity
import android.content.Intent
import android.content.IntentFilter
import android.graphics.Bitmap
import android.graphics.BitmapFactory
import android.graphics.Color
import android.net.Uri
import android.os.BatteryManager
import android.os.Build
import android.os.PowerManager
import android.os.VibrationEffect
import android.os.Vibrator
import android.os.Bundle
import android.provider.MediaStore
import android.provider.Settings
import android.util.Base64
import android.view.View
import android.view.WindowInsets
import android.view.WindowInsetsController
import android.view.WindowManager
import android.webkit.JavascriptInterface
import android.webkit.WebView
import android.webkit.WebViewClient
import org.json.JSONArray
import org.json.JSONObject
import java.io.File
import java.io.FileOutputStream
import java.net.DatagramPacket
import java.net.DatagramSocket
import java.net.InetAddress
import java.net.NetworkInterface
import java.net.SocketTimeoutException

class MainActivity : Activity() {

    private lateinit var web: WebView
    private val prefs by lazy { getSharedPreferences(PREFS, MODE_PRIVATE) }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        window.addFlags(WindowManager.LayoutParams.FLAG_KEEP_SCREEN_ON) // Display bleibt an
        if (Build.VERSION.SDK_INT >= 27) setShowWhenLocked(true)        // als Anzeige auch über dem Sperrbildschirm

        web = WebView(this)
        web.setBackgroundColor(Color.BLACK)
        setContentView(web)

        with(web.settings) {
            javaScriptEnabled = true
            domStorageEnabled = true
            allowFileAccess = true
        }
        web.webViewClient = WebViewClient()
        web.addJavascriptInterface(Bridge(), "Android")
        web.loadUrl("file:///android_asset/web/index.html")

        hideSystemBars()
    }

    override fun onWindowFocusChanged(hasFocus: Boolean) {
        super.onWindowFocusChanged(hasFocus)
        if (hasFocus) hideSystemBars()
    }

    /** Statusleiste und Navigationsleiste ausblenden (Vollbild). */
    private fun hideSystemBars() {
        if (Build.VERSION.SDK_INT >= 30) {
            window.setDecorFitsSystemWindows(false)
            window.insetsController?.let {
                it.hide(WindowInsets.Type.systemBars())
                it.systemBarsBehavior = WindowInsetsController.BEHAVIOR_SHOW_TRANSIENT_BARS_BY_SWIPE
            }
        } else {
            @Suppress("DEPRECATION")
            window.decorView.systemUiVisibility = (View.SYSTEM_UI_FLAG_IMMERSIVE_STICKY
                    or View.SYSTEM_UI_FLAG_FULLSCREEN
                    or View.SYSTEM_UI_FLAG_HIDE_NAVIGATION
                    or View.SYSTEM_UI_FLAG_LAYOUT_STABLE
                    or View.SYSTEM_UI_FLAG_LAYOUT_HIDE_NAVIGATION
                    or View.SYSTEM_UI_FLAG_LAYOUT_FULLSCREEN)
        }
    }

    /** Zurück-Taste: erst fragt die Anzeige, ob sie selbst zurück kann (z. B. aus den Einstellungen). */
    @Deprecated("Deprecated in Java")
    override fun onBackPressed() {
        web.evaluateJavascript("(window.onBack && window.onBack()) ? 'y' : 'n'") { r ->
            if (r != "\"y\"") moveTaskToBack(true)
        }
    }

    private fun js(code: String) = runOnUiThread { web.evaluateJavascript(code, null) }

    // ------------------------------------------------------------ Hintergrundbild

    private fun bgFile() = File(filesDir, "background.jpg")

    private fun bgDataUrl(): String =
        if (bgFile().exists()) "data:image/jpeg;base64," + Base64.encodeToString(bgFile().readBytes(), Base64.NO_WRAP) else ""

    /** Bild verkleinern (max. 1600 px) und in der App speichern. */
    private fun saveBackground(uri: Uri): String? = try {
        val bounds = BitmapFactory.Options().apply { inJustDecodeBounds = true }
        contentResolver.openInputStream(uri)?.use { BitmapFactory.decodeStream(it, null, bounds) }
        var sample = 1
        while (bounds.outWidth / sample > 3200 || bounds.outHeight / sample > 3200) sample *= 2
        val bmp = contentResolver.openInputStream(uri)?.use {
            BitmapFactory.decodeStream(it, null, BitmapFactory.Options().apply { inSampleSize = sample })
        }
        if (bmp == null) null else {
            val scale = minOf(1f, 1600f / maxOf(bmp.width, bmp.height))
            val out = if (scale < 1f)
                Bitmap.createScaledBitmap(bmp, (bmp.width * scale).toInt(), (bmp.height * scale).toInt(), true)
            else bmp
            FileOutputStream(bgFile()).use { out.compress(Bitmap.CompressFormat.JPEG, 85, it) }
            bgDataUrl()
        }
    } catch (e: Exception) {
        null
    }

    @Deprecated("Deprecated in Java")
    override fun onActivityResult(requestCode: Int, resultCode: Int, data: Intent?) {
        super.onActivityResult(requestCode, resultCode, data)
        if (requestCode == PICK_IMAGE && resultCode == RESULT_OK) {
            val uri = data?.data ?: return
            Thread {
                val url = saveBackground(uri) ?: ""
                js("window.onBackground && window.onBackground(${JSONObject.quote(url)})")
            }.start()
        }
    }

    // ------------------------------------------------------------ PC im WLAN suchen

    /** Schickt "SPECMON_DISCOVER" per Broadcast und sammelt 2,5 s lang Antworten. */
    private fun discover(): String {
        val found = JSONArray()
        val seen = HashSet<String>()
        try {
            DatagramSocket().use { s ->
                s.broadcast = true
                s.soTimeout = 400
                val msg = "SPECMON_DISCOVER".toByteArray()
                val targets = mutableListOf(InetAddress.getByName("255.255.255.255"))
                broadcastAddress()?.let { targets.add(it) }
                val buf = ByteArray(4096)
                val end = System.currentTimeMillis() + 2500
                var lastSend = 0L
                while (System.currentTimeMillis() < end) {
                    if (System.currentTimeMillis() - lastSend > 800) {
                        for (t in targets) try {
                            s.send(DatagramPacket(msg, msg.size, t, DISCOVERY_PORT))
                        } catch (_: Exception) {
                        }
                        lastSend = System.currentTimeMillis()
                    }
                    try {
                        val p = DatagramPacket(buf, buf.size)
                        s.receive(p)
                        val o = JSONObject(String(p.data, 0, p.length, Charsets.UTF_8))
                        val host = p.address.hostAddress
                        if (host != null && o.optString("app") == "specmonitor" && seen.add(host)) {
                            o.put("host", host)
                            found.put(o)
                        }
                    } catch (_: SocketTimeoutException) {
                    } catch (_: Exception) {
                    }
                }
            }
        } catch (_: Exception) {
        }
        return found.toString()
    }

    private fun broadcastAddress(): InetAddress? = try {
        NetworkInterface.getNetworkInterfaces().toList()
            .flatMap { it.interfaceAddresses }
            .firstOrNull { it.broadcast != null && !it.address.isLoopbackAddress }
            ?.broadcast
    } catch (e: Exception) {
        null
    }

    // ------------------------------------------------------------ Brücke zur Anzeige

    /** Alles hier kann die Anzeige (JavaScript) über window.Android aufrufen. */
    inner class Bridge {
        @JavascriptInterface
        fun getPref(key: String): String = prefs.getString(key, "") ?: ""

        @JavascriptInterface
        fun setPref(key: String, value: String) = prefs.edit().putString(key, value).apply()

        @JavascriptInterface
        fun appVersion(): String = try {
            packageManager.getPackageInfo(packageName, 0).versionName ?: "?"
        } catch (e: Exception) {
            "?"
        }

        @JavascriptInterface
        fun deviceName(): String = "${Build.MANUFACTURER} ${Build.MODEL}".trim()

        @JavascriptInterface
        fun discover() {
            Thread { js("window.onDiscover && window.onDiscover(${JSONObject.quote(this@MainActivity.discover())})") }.start()
        }

        @JavascriptInterface
        fun getBackground(): String = bgDataUrl()

        @JavascriptInterface
        fun clearBackground() {
            bgFile().delete()
        }

        @JavascriptInterface
        fun pickBackground() = runOnUiThread {
            // Android 13+: die Fotoauswahl von Android zeigt alle Fotos und Alben vom Handy.
            // Ältere Versionen: die Galerie.
            val i = if (Build.VERSION.SDK_INT >= 33)
                Intent(MediaStore.ACTION_PICK_IMAGES).apply { type = "image/*" }
            else
                Intent(Intent.ACTION_PICK, MediaStore.Images.Media.EXTERNAL_CONTENT_URI).apply { type = "image/*" }
            try {
                @Suppress("DEPRECATION")
                startActivityForResult(i, PICK_IMAGE)
            } catch (_: Exception) {
            }
        }

        /** v < 0: Helligkeit vom System, sonst 0.01 … 1.0 */
        @JavascriptInterface
        fun setBrightness(v: Float) = runOnUiThread {
            val lp = window.attributes
            lp.screenBrightness = if (v < 0) WindowManager.LayoutParams.BRIGHTNESS_OVERRIDE_NONE else v.coerceIn(0.01f, 1f)
            window.attributes = lp
        }

        /** Akku des Handys: Ladestand, Temperatur, lädt ja/nein (als JSON). */
        @JavascriptInterface
        fun batteryInfo(): String {
            val i = registerReceiver(null, IntentFilter(Intent.ACTION_BATTERY_CHANGED)) ?: return "{}"
            val level = i.getIntExtra(BatteryManager.EXTRA_LEVEL, -1)
            val scale = i.getIntExtra(BatteryManager.EXTRA_SCALE, 100)
            val temp = i.getIntExtra(BatteryManager.EXTRA_TEMPERATURE, -1000) / 10.0
            val plugged = i.getIntExtra(BatteryManager.EXTRA_PLUGGED, 0) != 0
            return JSONObject()
                .put("level", if (level >= 0 && scale > 0) level * 100 / scale else -1)
                .put("temp", temp)
                .put("plugged", plugged)
                .toString()
        }

        /** Display anlassen (true) oder normal ausgehen lassen (false). */
        @JavascriptInterface
        fun setKeepScreenOn(on: Boolean) = runOnUiThread {
            if (on) window.addFlags(WindowManager.LayoutParams.FLAG_KEEP_SCREEN_ON)
            else window.clearFlags(WindowManager.LayoutParams.FLAG_KEEP_SCREEN_ON)
        }

        /** Display wieder einschalten (wenn der PC wieder da ist). */
        @JavascriptInterface
        fun wakeScreen() = runOnUiThread {
            if (Build.VERSION.SDK_INT >= 27) setTurnScreenOn(true)
            try {
                val pm = getSystemService(POWER_SERVICE) as PowerManager
                @Suppress("DEPRECATION")
                pm.newWakeLock(
                    PowerManager.SCREEN_BRIGHT_WAKE_LOCK or PowerManager.ACQUIRE_CAUSES_WAKEUP,
                    "SpecMonitor:wake"
                ).acquire(3000)
            } catch (_: Exception) {
            }
        }

        /** Kurz vibrieren (Warnung). */
        @JavascriptInterface
        fun vibrate(ms: Int) {
            try {
                @Suppress("DEPRECATION")
                val v = getSystemService(VIBRATOR_SERVICE) as Vibrator
                v.vibrate(VibrationEffect.createOneShot(ms.toLong().coerceIn(50, 2000), VibrationEffect.DEFAULT_AMPLITUDE))
            } catch (_: Exception) {
            }
        }

        /** Autostart braucht die Erlaubnis "Über anderen Apps einblenden". */
        @JavascriptInterface
        fun canAutostart(): Boolean = Settings.canDrawOverlays(this@MainActivity)

        @JavascriptInterface
        fun openAutostartSettings() = runOnUiThread {
            try {
                startActivity(Intent(Settings.ACTION_MANAGE_OVERLAY_PERMISSION, Uri.parse("package:$packageName")))
            } catch (_: Exception) {
            }
        }
    }

    companion object {
        const val PREFS = "specmon"
        const val PICK_IMAGE = 42
        const val DISCOVERY_PORT = 48801
    }
}
