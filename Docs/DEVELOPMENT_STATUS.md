# Development status · 15 December 2026

**Current milestone:** the museum foundation and AR interaction implementation are present locally. MVP acceptance remains open pending Unity import, Play Mode and physical device validation.

| Area | Implemented in source | Still to verify or deliver |
| --- | --- | --- |
| Scene and Android | Museum startup scene, MuseAR identity, portrait, app icon, API 30 floor, ARM64, development build command | Import/render in Unity, inspect merged manifest and launcher icon, build APK, verify identifier with publisher |
| AR | Four biology bindings, event-driven status handling, two simultaneous targets, selection lock, loss grace, delayed instance release and reentry | Actual recognition, physical card calibration, camera permission/lifecycle and recovery |
| Interaction | Child pivots, normalized renderer bounds, horizontal and vertical rotation, pinch, pan, bounds, reset, camera-independent inspection | Verify handedness, model orientation, ground alignment, camera framing and two-model isolation on device |
| Visitor UI | Welcome, home, scanner, exhibit controls, info, collection search/filter, photo capture, settings and help | Review contrast, portrait layout, touch areas and screenshots in the running app |
| Learning | Four source-linked anatomy labels and quizzes, persistent discoveries and scores, optional clip controls | Curator review, narration assets, Hindi and Marathi translations, audio progress and animal sounds |
| Assets and advanced features | Three future wildlife catalog entries, architecture and asset requirements | Reviewed animal models, matched anatomy/fossil layers, focus landmarks, production animation and guide backend |
| Verification | Repository checks and Android/editor reference compilation, editor validators, EditMode/PlayMode test sources | Unity test execution, device performance, release evaluation and portfolio video |

## Workspace changes

Project-specific runtime code, scenes, exhibit assets, UI prefab, textures, editor tooling and tests live in `Assets/MuseAR`. Standard TMP runtime resources are under `Assets/TextMesh Pro`. Documentation is in `Docs` and README.md. Reproducible checks are in `Tools`. ProjectSettings/EditorBuildSettings.asset, ProjectSettings/ProjectSettings.asset, the key-free Vuforia template and .gitignore changed. The existing ignored local Vuforia configuration was adjusted to two simultaneous targets while retaining its app key.

## Decisions and dependencies

Use human anatomy for the first collection because its real target database and matching models already exist. Load one model per opened or visible exhibit. Preserve the original scene, target databases, package versions, GUIDs and APK. The configured company name remains the existing project value. App content is English in this iteration. The clean-checkout configuration needs the museum owner's Vuforia app license for scanning.

A licensed Unity Editor and a supported Android phone are the outstanding execution dependencies. Open **Tools > MuseAR > Validate Project**, run Test Runner, then **Tools > MuseAR > Build Development APK**. Record the physical acceptance matrix before advancing to AI integration. Publication additionally requires asset-rights review. [Test report](TEST_REPORT.md) · [Asset requirements](ASSET_REQUIREMENTS.md)

