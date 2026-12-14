# Android build

1. Activate Unity 2022.3.25f1 in Unity Hub. Install its Android SDK/NDK/OpenJDK modules. Open this project, then switch to **Android** in **File > Build Settings**.
2. Set the local Vuforia app key. Run **Tools > MuseAR > Setup Project** and **Validate Project**. Setup keeps other scene entries and puts the museum scene first.
3. Inspect **Player Settings**. Product MuseAR, version 1.0.0, proposed Android ID com.musear.explorer, portrait, minimum API 30, ARM64 and the existing IL2CPP backend are configured. The default artwork is a MuseAR monogram. Review launcher/adaptive icon appearance on a device. The company field is configurable.
4. Choose **Tools > MuseAR > Build Development APK**. Output goes to `Builds/MuseAR-development.apk`. Install on a supported ARM64 phone with USB debugging using `adb install -r Builds/MuseAR-development.apk`. Launch MuseAR and follow the device matrix.
5. For a release candidate, use **File > Build Settings**, turn off **Development Build**, configure private signing locally and select a distinct output path. Review the merged Android manifest, supported graphics API and target SDK for the distribution channel. Verify store identifier availability in the publisher account.

The inherited Android build cache shows the CAMERA permission and optional ARCore metadata. A merged INTERNET permission also appeared in that historical build. The MuseAR player must be inspected after its first build. Its visitor experience uses local content; the browser opens source URLs on explicit selection.

The old swayam bio.apk is preserved. There is no validated MuseAR APK or signing configuration in this release of the source.

