// Spec Monitor App Official 0.1 – Entwickler: Fox, mit Unterstützung von KI (Claude)
package de.fox.specmonitor

import android.content.BroadcastReceiver
import android.content.Context
import android.content.Intent
import android.provider.Settings

/** Startet die App nach dem Einschalten des Handys – wenn in den Einstellungen aktiviert. */
class BootReceiver : BroadcastReceiver() {
    override fun onReceive(context: Context, intent: Intent) {
        if (intent.action != Intent.ACTION_BOOT_COMPLETED) return
        val prefs = context.getSharedPreferences(MainActivity.PREFS, Context.MODE_PRIVATE)
        if (prefs.getString("autostart", "") != "1") return
        if (!Settings.canDrawOverlays(context)) return // ohne diese Erlaubnis blockiert Android den Start
        context.startActivity(
            Intent(context, MainActivity::class.java).addFlags(Intent.FLAG_ACTIVITY_NEW_TASK)
        )
    }
}
