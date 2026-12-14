# Verification report · 15 December 2026

| Check | Result | Interpretation |
| --- | --- | --- |
| Python repository validator | Passed | Seven exhibit records, four unique XML target bindings with DAT companions, four resolvable model resources, local scene/prefab file IDs, metadata and Git key exclusions. |
| Android and editor managed compilation | Passed using Unity 2022.3.25f1 Roslyn and cached platform references | Includes the Android permission branch and calls into Vuforia 10.22.5. This does not exercise asset import, IL2CPP or Gradle. |
| Editor tooling and test assembly compilation | Compiled against installed assemblies | Unity Test Runner execution requires an active editor license. |
| Unity batch startup | Blocked, exit 1 | The license client reported no valid Unity Editor license before project load. |
| Device inventory | ADB returned no attached devices | Physical image recognition, camera lifecycle and mobile gestures remain unmeasured. |
| Android APK, UI screenshots, measured FPS | Pending | The original Swayam Bio APK cannot validate MuseAR. |

From the repository root, run `python Tools/validate_project.py`. On Windows with matching Unity and cached reference assemblies, run `.\Tools\Compile-AgainstUnity.ps1`. Both commands leave Git history untouched. The compiler writes its temporary outputs under Logs.

## Unity acceptance

1. Activate the editor, open the project and run **Tools > MuseAR > Validate Project**. Review the Console and inspect the startup scene and action prefab in the Inspector.
2. In **Window > General > Test Runner**, run the MuseAR EditMode tests for catalog consistency and wildlife preview availability. Run PlayMode tests for anchor isolation, scale limits, pan, reset and collection-to-inspection navigation.
3. Play the Museum scene in portrait. Check the featured plate, search and category filters, back navigation, large text, short viewports and safe area. Open Info, answer incorrectly, retry, answer correctly and restart. Verify progress persistence.
4. Test a catalog copy with no model or recording. Inspect the unavailable affordances. Test a missing target in a disposable fixture and confirm editor validation reports its exhibit. Capture the exact error and fix the fixture before building.

## Physical Android matrix

| Scenario | Expected evidence |
| --- | --- |
| First launch and camera permission | Home and collection open. Grant enables scanning. Denial and permanent denial offer understandable instructions and an offline route. |
| Four valid markers and unrelated artwork | Record each card and displayed specimen. An unknown card earns no stamp. |
| Cover, uncover, switch | Momentary loss is debounced. Longer loss hides the instance. Recovery restores a single instance. Compare behavior before and after eight seconds. |
| Two markers, lock and UI input | Both models can be visible. Tap to select, lock one, then rotate. The second model and observer roots retain their pose. Tapping UI has no model effect. |
| Viewing angle, distance and low light | Record marker print width, angle, distance and conditions. Check jitter, clipping, ground contact and reacquisition. |
| Touch and gallery framing | Horizontal and vertical drag, pinch bounds, combined two-finger pan, reset, close inspection, photo, portrait cutouts and Android Back. |
| Lifecycle | Background/resume, reenter scanner after inspection, deny camera, retry after granting in Settings, run offline. Check duplicate observers, cameras and callbacks. |
| Performance | Record device, OS, build type, active model count, FPS, frame time, memory and APK size. Repeat one-target and two-target scans for several minutes. Confirm final results on a release build. |

The target is stable 30 FPS or better on a representative supported Android device. No device performance result is available. AI integration tests are scoped in AI_BACKEND_SETUP.md for the later guide phase.

