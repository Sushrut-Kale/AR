# MuseAR

**Beyond the Glass – Explore, Interact and Discover.**

MuseAR is a Unity Android museum companion for visitors who want a closer look at a specimen behind glass. Scan a printed biology card, select the corresponding model, then put the card down and continue inspecting the specimen in 3D.

**Development status, 15 December 2026.** The initial museum implementation compiles against the installed Unity Android and editor assemblies. Image recognition, visual quality and performance on a phone await the first MuseAR device run. The historical Swayam Bio APK predates these changes. [Test report](Docs/TEST_REPORT.md)

## The collection

| Marker in AR_Biology | Exhibit | In the visitor experience |
| --- | --- | --- |
| skull | Human skull | Rotate from face to braincase |
| ribcage | Rib cage | Examine the thoracic cage |
| skeleton | Human skeleton | Explore the overall skeleton |
| digestive | Digestive system | Inspect the shape of the digestive tract |

Each entry has a source-linked exhibit label, an offline quiz and a marker-independent viewer. The encyclopedia includes tiger, elephant and lion as clearly identified future exhibits. The original scene and its fantasy models remain available in the project.

## Run locally

1. Install Git LFS and Unity **2022.3.25f1** with Android Build Support, SDK, NDK and OpenJDK. Clone the repository and run `git lfs pull` in the project directory.
2. Before opening a fresh checkout, copy `VuforiaConfiguration.asset.example` to `Assets/Resources/VuforiaConfiguration.asset`. Keep an existing local configuration if present.
3. Open the project in Unity Hub with an active editor license. Enter your own Vuforia app key in the local Vuforia Engine configuration.
4. Choose **Tools > MuseAR > Validate Project**, then **Tools > MuseAR > Open museum**. Press **Play**, choose **Explore collection**, open **The human skull**, and choose **Inspect in 3D**.
5. For a physical scan, build the development APK and use the biology marker artwork under `Assets/Editor/Vuforia/ImageTargetTextures/AR_Biology`. The marker names and physical dimensions must agree with the database. [Vuforia setup](Docs/VUFORIA_SETUP.md) · [Android build](Docs/ANDROID_BUILD_GUIDE.md)

## Visitor workflow

Scan or browse from Home. The scanner creates observers for catalog entries with a real database binding. A tracked card opens its exhibit controls and earns a passport discovery. In either viewer, drag the specimen, pinch, pan or reset. Open **Info** for the source and quiz. **Inspect in 3D** leaves the scanning session and frames an independent copy. [User guide](Docs/USER_GUIDE.md)

## Project structure

| Path | Contents |
| --- | --- |
| Assets/MuseAR/Scenes | Museum entry scene |
| Assets/MuseAR/Scripts | Navigation, uGUI and TMP layout, observer lifecycle, selected-model interaction, exhibit data |
| Assets/MuseAR/Data, Prefabs, Textures | Inspector-editable exhibit records, reusable action prefab, marker plates and MuseAR icon |
| Assets/MuseAR/Editor, Tests | Setup, validation, Android build command and Unity regression tests |
| Assets/StreamingAssets/Vuforia | Original paired XML and DAT databases |
| Assets/Resources | Existing models loaded when requested and local Vuforia configuration |
| Tools, Docs | Offline repository checks, Windows reference compilation, architecture and testing guides |

Unity 2022 LTS, Vuforia Engine 10.22.5, C#, uGUI, TMP 3.0.6 and local PlayerPrefs power this iteration. The existing LeanTouch packages remain available to the original sample. The museum uses one gesture owner to isolate the selected specimen. [System architecture and workflows](Docs/ARCHITECTURE.md)

## Demonstration and performance

**Screenshots.** Device captures are pending. The app can save a clean exhibit image to its app-specific storage.

**Demonstration video.** A recorded walkthrough is pending. The intended sequence is scan, rotate, inspect off-marker, answer one question and reopen the passport.

**Performance.** The target is sustained 30 FPS on a representative Android phone. A development overlay reports FPS, frame time, allocated Unity memory and tracked count. Device measurements are pending. [Acceptance procedure](Docs/TEST_REPORT.md)

## Development and distribution

The next milestone is physical tracking and device acceptance. Later stages add reviewed wildlife assets, matched anatomy, translations and an exhibit-aware guide. The current educational experience works from local exhibit data. The AI backend is a later integration with a defined dependency on stable AR. [Development status](Docs/DEVELOPMENT_STATUS.md) · [AI integration status](Docs/AI_BACKEND_SETUP.md)

This workspace contains third-party SDK and art assets. Their licenses and redistribution permissions must be reviewed individually before public distribution. A project-wide software license has not been selected. [Asset credits](Docs/ASSET_CREDITS.md) · [Portfolio case study](Docs/PORTFOLIO_CASE_STUDY.md)

