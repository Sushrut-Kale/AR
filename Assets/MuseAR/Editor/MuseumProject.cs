using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Vuforia;

namespace MuseAR.Editor
{
    public sealed class MuseumProject : IPreprocessBuildWithReport
    {
        public const string ScenePath = "Assets/MuseAR/Scenes/Museum.unity";
        const string Catalog = "Assets/MuseAR/Data/Resources/MuseumCatalog";
        public int callbackOrder => 0;

        [MenuItem("Tools/MuseAR/Open museum")]
        static void Open()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("Tools/MuseAR/Setup Project")]
        public static void Setup()
        {
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                var root = new GameObject("MuseAR");
                UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(root, scene);
                root.AddComponent<MuseumApp>();
                EditorSceneManager.SaveScene(scene, ScenePath);
                EditorSceneManager.CloseScene(scene, true);
            }
            var otherScenes = EditorBuildSettings.scenes.Where(item => item.path != ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) }.Concat(otherScenes).ToArray();
            Validate();
        }

        [MenuItem("Tools/MuseAR/Create Exhibit")]
        static void CreateExhibit()
        {
            var exhibit = ScriptableObject.CreateInstance<ExhibitData>();
            var path = AssetDatabase.GenerateUniqueAssetPath(Catalog + "/New exhibit.asset");
            AssetDatabase.CreateAsset(exhibit, path);
            Selection.activeObject = exhibit;
            EditorGUIUtility.PingObject(exhibit);
        }

        [MenuItem("Tools/MuseAR/Validate Project")]
        public static void Validate()
        {
            var errors = new List<string>();
            var ids = new HashSet<string>(StringComparer.Ordinal);
            var targets = new HashSet<string>(StringComparer.Ordinal);
            var entries = Resources.LoadAll<ExhibitData>("MuseumCatalog");
            if (entries.Length == 0) errors.Add("MuseumCatalog is empty.");
            foreach (var exhibit in entries)
            {
                if (string.IsNullOrWhiteSpace(exhibit.exhibitId) || !ids.Add(exhibit.exhibitId))
                    errors.Add(exhibit.name + " needs a unique exhibit ID.");
                if (string.IsNullOrWhiteSpace(exhibit.displayName)) errors.Add(exhibit.name + " needs a display name.");
                if (exhibit.HasModel && !Resources.Load<GameObject>(exhibit.modelResource))
                    errors.Add(exhibit.name + " has an unresolved model resource.");
                if (!string.IsNullOrEmpty(exhibit.targetName) || !string.IsNullOrEmpty(exhibit.databasePath))
                {
                    if (!exhibit.HasMarker) { errors.Add(exhibit.name + " has an incomplete marker binding."); continue; }
                    string xml = Path.Combine(Application.streamingAssetsPath, exhibit.databasePath);
                    if (!File.Exists(xml) || !File.Exists(Path.ChangeExtension(xml, ".dat")))
                        errors.Add(exhibit.name + " needs a database XML/DAT pair.");
                    else if (!XDocument.Load(xml).Descendants("ImageTarget").Any(x => (string)x.Attribute("name") == exhibit.targetName))
                        errors.Add(exhibit.name + " has no matching image target.");
                    if (!targets.Add(exhibit.databasePath + "/" + exhibit.targetName)) errors.Add("Duplicate target for " + exhibit.name);
                }
                var q = exhibit.question;
                if (q != null && !string.IsNullOrEmpty(q.prompt) && (q.choices == null || q.choices.Length < 2 ||
                    q.answerIndex < 0 || q.answerIndex >= q.choices.Length)) errors.Add("Invalid quiz for " + exhibit.name);
            }
            var first = EditorBuildSettings.scenes.FirstOrDefault(item => item.enabled);
            if (first == null || first.path != ScenePath || !AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath)) errors.Add("Run Setup Project to register the startup scene.");
            var button = Resources.Load<GameObject>("MuseumUI/Action");
            if (!button || !button.GetComponent<Button>() || !button.GetComponent<LayoutElement>()) errors.Add("Action UI prefab is missing required components.");
            if (!Resources.Load<TMPro.TMP_Settings>("TMP Settings")) errors.Add("TMP essential resources missing.");
            if (errors.Count > 0) throw new BuildFailedException(string.Join("\n", errors));
            Debug.Log($"MuseAR configuration valid: {ids.Count} catalog entries and {targets.Count} registered markers.");
        }

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform == BuildTarget.Android) Validate();
        }

        [MenuItem("Tools/MuseAR/Build Development APK")]
        public static void BuildAndroid()
        {
            Validate();
            if (string.IsNullOrWhiteSpace(VuforiaConfiguration.Instance.Vuforia.LicenseKey))
                throw new BuildFailedException("Set the local Vuforia app license before building the scanner.");
            Directory.CreateDirectory("Builds");
            var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = EditorBuildSettings.scenes.Where(item => item.enabled).Select(item => item.path).ToArray(),
                target = BuildTarget.Android,
                locationPathName = "Builds/MuseAR-development.apk",
                options = BuildOptions.Development
            });
            if (result.summary.result != BuildResult.Succeeded) throw new BuildFailedException("Android build result: " + result.summary.result);
            Debug.Log("Built " + result.summary.outputPath);
        }
    }
}

