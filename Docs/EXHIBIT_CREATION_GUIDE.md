# Add an exhibit

1. Import a licensed model with Unity and keep its .meta. Put the model or wrapper prefab under a Resources folder. Use a unique resource path. Preserve original third-party files and keep new museum content under Assets/MuseAR.
2. Choose **Tools > MuseAR > Create Exhibit**. This creates a new ScriptableObject in the catalog. Rename it, set a unique exhibitId, a display name and a category. Choose the ID before releasing the exhibit because passport records use it.
3. Enter modelResource relative to Resources without the extension. Set initial rotation for the imported model, initial offset for framing, target coverage and zoom limits. Normalization centers the model and aligns its base from renderer bounds.
4. Assign a thumbnail texture, write a reviewed description and record its source title and HTTPS URL. Add narration when a recording is available. Configure the question, choices, zero-based correct answer and feedback. Wildlife entries under preparation can remain text-only.
5. Set the registered database path and exact target name for scannable exhibits. For gallery-only models leave both fields empty. Open the Inspector and run **Tools > MuseAR > Validate Project**.
6. Browse the entry through Home, test reset and inspect all angles. Scan the physical card and compare position, scale, orientation and model identity. Verify there are no mismatched species or anatomy layers.

The current data schema covers the active anatomy workflow. A curator-reviewed taxonomy, locale tables, registered anatomical layers and rig-specific clips belong to the next content expansion.

