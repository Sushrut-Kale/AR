# Repository audit · 15 December 2026

The starting revision is `fbb5a34` on main. The working tree was clean. The only remote points to Sushrut-Kale/AR. No README or project documentation was present. Git LFS holds the local Vuforia tarball. The app license is populated in the ignored local configuration. Its tracked template has empty key fields.

| Area | Finding | Implementation decision |
| --- | --- | --- |
| Editor and packages | ProjectVersion specifies 2022.3.25f1. Manifest and lock agree on Vuforia 10.22.5 from a local tarball. TMP 3.0.6, uGUI and Test Framework 1.1.33 are installed. LeanTouch and LeanCommon live under Plugins. | Keep dependencies pinned. |
| Original scene | SampleScene contains ARCamera, LeanTouch, one disabled directional light and four active observer roots. Twelve drag, scale and rotate components have empty RequiredSelectable references. Prefab overrides include a local X of 46.34 and a nested Y of −216.8. | Preserve the scene as a reference. Create independent pivots, normalization and a single selection owner in MuseAR. |
| Marker data | Swayamvijay43 has five dragon entries. The scene binds dragon4, dragon7, dragon9 and dragon2. AR_Biology has skull, ribcage, digestive and skeleton. VuforiaMars_Images contains sample targets. Each XML has a nonempty binary DAT companion. Database widths for biology are 6 project units. | Use the four biology markers with their corresponding models. Physical print size needs calibration in the museum. |
| Models | Scene source GUIDs resolve to Nightmare/Albino, SoulEater/Blue, TerrorBringer/Blue and Usurper/Red. The fantasy pack has four animator controllers, material variants and demonstration scenes. Resources holds four anatomy FBXs totalling about 24 MiB on disk, a material and Vuforia configuration. The FBXs use imported materials. | Load one resource by exhibit key on demand. The four previously unreferenced anatomy models now have a purpose. No asset deletion or species substitution. |
| Rendering and mobile | Built-in render pipeline, automatic Android graphics APIs. Existing product Swayam Bio, version 0.1, min SDK 30, auto target SDK, ARM64, legacy Input Manager. Build scene list empty. Original APK is 70,211,364 bytes. | Retain SDK floor and architecture. Use portrait and register MuseAR first. |
| Code | Project scripts consist of vendor migration and bundled interaction/examples. No museum UI, exhibit data layer, passport or separate inspection scene. | Keep vendor sources intact. |
| Tools | Matching Unity Editor, Android SDK/NDK/OpenJDK and Roslyn present. ADB listed zero devices. Unity batch launch exited 1 before project load because no active editor license was available. | Compile against installed reference assemblies, validate assets offline, provide an editor validation entry point. Physical recognition and rendering remain a device gate. |

API inspection used the installed Vuforia managed XML documentation and bundled DefaultObserverEventHandler source. ObserverFactory accepts a StreamingAssets-relative XML path and registered target name. ObserverBehaviour exposes OnTargetStatusChanged. ImageTargetBehaviour.GetSize returns the target size. The original local and template settings allow one simultaneous target.

## Section 1 review · 18 December 2026

The review started at `ca8f638` with a clean working tree. Commit `432f8f3` added guards for a missing Vuforia configuration, an unavailable observer factory and destroyed observers during shutdown. It also tagged the AR camera MainCamera and set its startup background to black.

| Component | Current implementation and findings |
| --- | --- |
| Tracking and bindings | MuseumScanner registers catalog entries through Vuforia's observer factory. The skull, rib cage, skeleton and digestive exhibits each resolve to an existing model and an AR_Biology XML/DAT binding. The scanner waits 350 ms before hiding a lost target and retains its view for a further eight seconds. |
| Gestures and 3D inspection | VisitorGestures raycasts the selected model, blocks gestures that begin over UI and honors selection lock. ExhibitView applies rotation, pan, zoom and reset to the child pivot. The existing Inspect action closes the scanner and creates a separate gallery instance. |
| Gallery and wildlife expansion | Four gallery assets and five wildlife profiles exist. All five wildlife profiles have empty model and marker fields. The collection still groups by the exhibit category string. MuseumApp has no call that loads the gallery assets or opens InspectionStudio. Hotspot positions, camera focus, layers, clip controls and gallery availability therefore still need visitor-facing integration. |
| Navigation and persistence | Home links to the scanner, collection, passport and settings. Exhibit info links to supported 3D models and quizzes. Successful recognition writes a discovery keyed by exhibit ID. A correct quiz answer writes a separate key. Both persist in PlayerPrefs and are covered by the visitor-progress reset. |
| Editor and Android | Setup, validation, exhibit creation and development-build commands are present. Museum.unity is first in the build settings. The Android configuration specifies MuseAR 1.0.0, com.musear.explorer, portrait, ARM64 and a minimum API of 30. |

Before cleaning the generated cache, the installed Roslyn compiler successfully compiled the Android runtime, editor runtime, editor tools and both Unity test assemblies. After cleanup, `python Tools/validate_project.py` passed on nine exhibit records, four marker bindings, serialized references, metadata and key exclusions. The Unity Editor startup attempt exited with code 1 before loading the project because its editor license was inactive. ADB listed no devices. Test Runner results, a new APK and physical tracking measurements are still pending.

The cleanup moved the generated Library, Logs, Temp, five root C# project files and the solution outside the repository. A licensed Unity import will rebuild the cache and regenerate IDE files. The standalone reference-compile tool needs the Bee compiler responses from a populated Library folder.

