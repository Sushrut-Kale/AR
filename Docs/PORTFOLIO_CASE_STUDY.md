# Case study · Beyond the Glass

A museum visitor looking at a specimen through glass can change their own position only within the space available. A digital specimen can turn in place and stay available after the visitor lowers the camera. MuseAR explores that interaction using four anatomy models already present in the project.

The original demo paired anatomy labels with fantasy models and let gestures modify tracked target roots. The new design gives Vuforia ownership of the target pose, puts all gestures on a child model pivot and retains a single selected object. A data asset binds the exact marker to the museum record, model, source and quiz.

Standalone inspection creates a gallery instance from the same model definition. The gallery camera and controls work without a marker. Local discoveries provide a reason to continue exploring and the visitor can clear them without an account.

**Engineering evidence.** A source audit identified registration, hierarchy and content mismatches. Reference compilation checks Android and editor APIs against the installed Unity assemblies. A repository validator checks target bindings, local file IDs, model resources and publishable files for copies of the local license keys. Unity interaction tests accompany the viewer. [Test report](TEST_REPORT.md)

**Interview demonstration after device acceptance.** Show a biology card, select a specimen, rotate and zoom, obscure the target, continue in 3D and open the passport. Use a second card to demonstrate that a gesture affects one model. Discuss size calibration, loss hysteresis and the separation between physical tracking, virtual framing and learning data.

**Evidence to collect.** Record a real scan and a reacquisition sequence, device model, OS, build configuration, frame-time distribution, memory during model switching and visitor observations. The project does not yet establish visitor outcomes or measured mobile performance. The planned guide integration will need retrieval evaluation in addition to the AR tests.

