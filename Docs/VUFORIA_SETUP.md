# Vuforia setup

1. Fetch the pinned Vuforia Engine tarball using Git LFS. The manifest refers to `Packages/com.ptc.vuforia.engine-10.22.5.tgz`.
2. On a fresh clone, copy the root configuration example to `Assets/Resources/VuforiaConfiguration.asset` before opening Unity. Preserve its existing tracked .meta. Use an app license issued for your Vuforia application and set it in Vuforia Engine Configuration. The local configured asset and generated license script are ignored by Git.
3. Keep the database XML and DAT together in `Assets/StreamingAssets/Vuforia`. The four active bindings use `Vuforia/AR_Biology.xml` and the names `digestive`, `ribcage`, `skeleton` and `skull`.
4. Print the corresponding artwork from `Assets/Editor/Vuforia/ImageTargetTextures/AR_Biology` or display it on another screen for initial recognition. Preserve the aspect ratio. These previews support an initial test. The registered width is 6 for these inherited targets. Measure the final physical card and align the production database width to the actual print size.
5. Run **Tools > MuseAR > Validate Project**, build the development player and test one card, then two. The maximum simultaneous image target setting is two in the example and this workspace. Reduce it to one when measuring the performance tradeoff.

## Register another marker

In the Vuforia Developer Portal, open Target Manager, generate a **Device** database and add a **Single Image** target. Supply the real artwork, unique target name and measured physical width. Check the target rating, download the database as a Unity package and import the matched files. In the exhibit Inspector, enter the path relative to StreamingAssets and the exact target name. Run validation and test the same physical artwork. Preserve the previous database while validating a replacement. [Vuforia Target Manager](https://developer.vuforia.com/library/vuforia-engine/getting-started/engine-developer-portal/vuforia-target-manager/) · [Device database workflow](https://developer.vuforia.com/library/vuforia-engine/images-and-objects/image-targets/device-databases/device-databases/)

Review the Vuforia account's license terms for the intended release and SDK distribution. The code repository does not establish entitlement to a production deployment.

