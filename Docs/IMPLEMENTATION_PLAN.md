# Implementation plan

| Phase | Dependency | Delivery and acceptance gate |
| --- | --- | --- |
| 0 · Baseline | Existing project and package cache | Inventory scene GUIDs, target pairs, model availability, SDK, license and Android tools. Preserve the original scene and APK. |
| 1 · AR | Valid local Vuforia configuration | Match four biology markers, spawn on detection, ground the model, isolate input from the tracked pose and other models. Test loss, reacquisition, bounds and reset on a phone. |
| 2 · Visitor workflow | Core viewer | Home, scanner, information, collection and independent inspection. Verify camera denial still allows collection browsing and that switching modes releases the camera. |
| 3 · Education | Reviewed exhibit content and geometry | Review anatomical orientation and hotspots with a curator. Add matched layers, recordings and clips only after they can be reviewed against the specimen. |
| 4 · Guide and progress | Stable tracking and reviewed corpus | Persist discoveries, verify quizzes and source-aware offline answers. Add a replaceable backend after the physical AR acceptance gate. |
| 5 · Release | Editor entitlement and representative Android device | Build a separate MuseAR APK. Record device, light, distance, frame times and memory. Review distribution rights and store identifier before release. |

A target width of six in the existing database is unusual for a printed exhibit card. Normalize visual size relative to registered width and calibrate physical scale with measured prints before replacing a database. Inspect graphics API compatibility on the target device. Reintroduce legacy exhibits by adding curated catalog entries. Keep the original sample available for comparison.

