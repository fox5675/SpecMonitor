plugins {
    id("com.android.application")
    id("org.jetbrains.kotlin.android")
}

// >>> Versionsnummer der App – nur hier ändern <<<
val appVersionName = "Official 0.1"
val appVersionCode = 1   // neue, eigene App (offiziell) – Zählung beginnt neu

// APK heißt dann z. B. SpecMonitor_Official_0.1-debug.apk
base { archivesName.set("SpecMonitor_" + appVersionName.replace(" ", "_")) }

android {
    namespace = "de.fox.specmonitor"
    compileSdk = 35

    defaultConfig {
        // Offizielle App: eigene App-ID, unabhängig von den Demo-Apps (de.fox.specmonitor)
        applicationId = "de.foxtech.specmonitor"
        minSdk = 26
        targetSdk = 35
        versionCode = appVersionCode
        versionName = appVersionName
    }

    buildTypes {
        release {
            isMinifyEnabled = false
        }
    }

    compileOptions {
        sourceCompatibility = JavaVersion.VERSION_17
        targetCompatibility = JavaVersion.VERSION_17
    }
    kotlinOptions {
        jvmTarget = "17"
    }
}
