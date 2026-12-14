using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MuseAR
{
    public sealed class MuseumApp : MonoBehaviour
    {
        enum Page { Welcome, Home, Collection, Scanner, Inspect, Info, Quiz, Passport, Settings, Help }
        MuseumLayout ui;
        MuseumScanner scanner;
        VisitorGestures gestures;
        Camera studio;
        AudioSource speaker;
        ExhibitData[] catalog;
        ExhibitData current;
        ExhibitData infoExhibit;
        ExhibitView studioModel;
        Page page, infoOrigin, inspectOrigin, helpOrigin;
        string message, query = "", category = "All";
        bool resetRequested;
        TextMeshProUGUI scanMessage;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
        TextMeshProUGUI diagnostics;
        float sampleTime;
        int sampleFrames;
#endif
        readonly List<GameObject> cards = new List<GameObject>();
        readonly List<ExhibitData> cardEntries = new List<ExhibitData>();
        bool Seen(ExhibitData item) => PlayerPrefs.GetInt("MuseAR.seen." + item.exhibitId) == 1;
        int SeenCount => catalog.Count(item => item.HasMarker && Seen(item));
        int Available => catalog.Count(item => item.HasMarker);

        IEnumerator Start()
        {
            Application.targetFrameRate = 30;
            catalog = Resources.LoadAll<ExhibitData>("MuseumCatalog").OrderBy(item => item.displayName).ToArray();
            studio = new GameObject("Inspection camera").AddComponent<Camera>();
            studio.transform.SetParent(transform, false);
            studio.transform.position = new Vector3(0,.5f,-3);
            studio.orthographic = true;
            studio.clearFlags = CameraClearFlags.SolidColor;
            studio.backgroundColor = MuseumLayout.Forest;
            studio.gameObject.AddComponent<AudioListener>();
            speaker = gameObject.AddComponent<AudioSource>();
            speaker.playOnAwake = false;
            speaker.volume = PlayerPrefs.GetFloat("MuseAR.volume", 1);
            var sun = new GameObject("Gallery light").AddComponent<Light>();
            sun.transform.SetParent(transform, false);
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(38,-34,0);
            sun.intensity = 1.05f;
            RenderSettings.ambientLight = new Color(.64f,.64f,.60f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            if (!EventSystem.current)
            {
                var events = new GameObject("Visitor input", typeof(EventSystem), typeof(StandaloneInputModule));
                events.transform.SetParent(transform, false);
            }
            gestures = gameObject.AddComponent<VisitorGestures>();
            scanner = gameObject.AddComponent<MuseumScanner>();
            scanner.Message += value => { message = value; if (page == Page.Scanner && scanMessage) scanMessage.text = value; };
            scanner.VisibilityChanged += Visibility;
            scanner.CameraOpened += camera => {
                studio.enabled = false;
                if (page == Page.Scanner) gestures.ViewingCamera = camera;
            };
            gestures.Picked += view => { current = view.Data; DrawViewer(); };
            ui = gameObject.AddComponent<MuseumLayout>();
            ui.TextScale = PlayerPrefs.GetInt("MuseAR.large") == 1 ? 1.2f : 1f;
            ui.Initialize(Resources.Load<GameObject>("MuseumUI/Action"));
            ui.Open();
            ui.Label(ui.Body, "MuseAR", 44, true);
            ui.Label(ui.Body, "Beyond the Glass – Explore, Interact and Discover.");
            var loading = ui.Label(ui.Body, "Opening the collection…", 14);
            for (float t = 0; t < .55f; t += Time.unscaledDeltaTime)
            {
                loading.alpha = 1 - t / .55f;
                yield return null;
            }
            Home();
        }

        void Update()
        {
            if (!ui) return;
            if (Input.GetKeyDown(KeyCode.Escape)) Back();
            if (studio && studioModel) studio.orthographicSize = Mathf.Max(1.05f, .70f / studio.aspect);
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            if (diagnostics && diagnostics.isActiveAndEnabled)
            {
                sampleTime += Time.unscaledDeltaTime;
                sampleFrames++;
                if (sampleTime >= 1f)
                {
                    float memory = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576f;
                    int visible = studioModel ? 1 : scanner.ActiveCount;
                    diagnostics.text = $"{sampleFrames / sampleTime:F0} fps  •  {1000 * sampleTime / sampleFrames:F1} ms  •  {memory:F0} MiB  •  {visible} visible";
                    sampleTime = 0;
                    sampleFrames = 0;
                }
            }
#endif
        }

        void LeaveViewer()
        {
            bool releaseModels = scanner.Active || studioModel;
            gestures.Cancel();
            gestures.Locked = false;
            gestures.ViewingCamera = null;
            scanner.Close();
            if (studioModel) { studioModel.Release(); studioModel = null; }
            speaker.Stop();
            studio.enabled = true;
            if (releaseModels) StartCoroutine(ReleaseUnusedModels());
        }

        IEnumerator ReleaseUnusedModels()
        {
            yield return null;
            yield return Resources.UnloadUnusedAssets();
        }

        void Home()
        {
            LeaveViewer();
            resetRequested = false;
            page = Page.Home;
            ui.Open();
            ui.Label(ui.Body, "MuseAR", 42, true);
            ui.Label(ui.Body, "Beyond the Glass", 23, true);
            ui.Label(ui.Body, "Scan a specimen card to see its structure from every angle.");
            ui.Button(ui.Body, "Scan exhibit", Scan, true);
            var row = ui.Row(ui.Body);
            ui.Button(row, "Explore collection", Collection);
            ui.Button(row, "Museum passport", Passport);
            var featured = catalog.FirstOrDefault(item => item.exhibitId == "skull") ?? catalog.FirstOrDefault(item => item.HasModel);
            if (featured)
            {
                ui.Label(ui.Body, "Featured exhibit", 15);
                ui.Picture(ui.Body, featured.thumbnail, 146);
                ui.Button(ui.Body, featured.displayName, () => { current = featured; ShowInfo(Page.Home); });
            }
            ui.Button(ui.Body, "Settings & visitor guide", Settings);
        }

        void Collection()
        {
            LeaveViewer();
            page = Page.Collection;
            ui.Open();
            ui.Button(ui.Body, "Back to museum", Home);
            ui.Label(ui.Body, "Explore the collection", 31, true);
            ui.Label(ui.Body, "Search by name or category", 15);
            ui.Search(ui.Body, query, text => { query = text; Filter(); });
            var row = ui.Row(ui.Body);
            foreach (var group in new[] { "All" }.Concat(catalog.Select(e => e.category).Distinct()))
            {
                string choice = group;
                ui.Button(row, group, () => { category = choice; Collection(); }, category == group);
            }
            cards.Clear();
            cardEntries.Clear();
            foreach (var exhibit in catalog)
            {
                var card = ui.Row(ui.Body);
                ui.Button(card, exhibit.displayName + (Seen(exhibit) ? "  •  Discovered" : ""), () => { current = exhibit; ShowInfo(Page.Collection); });
                cards.Add(card.gameObject);
                cardEntries.Add(exhibit);
            }
            Filter();
        }

        void Filter()
        {
            for (int i = 0; i < cards.Count; i++)
            {
                var item = cardEntries[i];
                string searchable = item.displayName + " " + item.category + " " + item.scientificName;
                cards[i].SetActive((category == "All" || item.category == category) &&
                    searchable.IndexOf(query.Trim(), StringComparison.OrdinalIgnoreCase) >= 0);
            }
        }

        void Scan()
        {
            LeaveViewer();
            page = Page.Scanner;
            current = null;
            message = "Starting scanner…";
            DrawViewer();
            scanner.Open(catalog);
            gestures.ViewingCamera = scanner.Camera;
        }

        void Visibility(ExhibitView view, bool found)
        {
            if (found)
            {
                if (!Seen(view.Data))
                {
                    PlayerPrefs.SetInt("MuseAR.seen." + view.Data.exhibitId, 1);
                    PlayerPrefs.Save();
                }
                if (!gestures.Selected && (!gestures.Locked || current == view.Data))
                {
                    current = view.Data;
                    gestures.Selected = view;
                }
            }
            else if (gestures.Selected == view)
            {
                gestures.Selected = gestures.Locked ? null : scanner.FirstVisible();
                if (gestures.Selected) current = gestures.Selected.Data;
            }
            if (page == Page.Scanner) gestures.ViewingCamera = scanner.Camera;
            message = gestures.Selected ? "Tracking • " + gestures.Selected.Data.displayName :
                "Tracking lost. Show the card again or continue in 3D.";
            if (page == Page.Scanner) DrawViewer();
        }

        void Inspect(Page origin)
        {
            LeaveViewer();
            inspectOrigin = origin;
            page = Page.Inspect;
            studioModel = ExhibitView.Create(current, transform, 1f);
            if (studioModel)
            {
                studio.transform.position = studioModel.transform.position + Vector3.back * 3;
                gestures.Selected = studioModel;
                gestures.ViewingCamera = studio;
            }
            message = studioModel ? "Drag to rotate • Pinch to zoom • Two fingers to pan" : "Model unavailable for this exhibit.";
            DrawViewer();
        }

        void DrawViewer()
        {
            bool ar = page == Page.Scanner;
            ui.Open(true);
            ui.Label(ui.Header, current ? current.displayName : "Scan an exhibit", 24, true);
            if (current && !string.IsNullOrEmpty(current.scientificName)) ui.Label(ui.Header, current.scientificName, 14);
            scanMessage = ui.Label(ui.Header, message, 14);
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            diagnostics = ui.Label(ui.Header, "Measuring frame time…", 12);
#endif
            if (gestures.Selected)
            {
                var adjust = ui.Row(ui.Footer);
                ui.Button(adjust, "Rotate", () => gestures.Selected?.Rotate(new Vector2(30,0)));
                ui.Button(adjust, "Zoom −", () => gestures.Selected?.Zoom(.8f));
                ui.Button(adjust, "Zoom +", () => gestures.Selected?.Zoom(1.25f));
                ui.Button(adjust, "Reset", () => gestures.Selected?.ResetPose());
            }
            if (current)
            {
                var actions = ui.Row(ui.Footer);
                ui.Button(actions, "Info", () => ShowInfo(page));
                if (ar)
                {
                    ui.Button(actions, gestures.Locked ? "Unlock" : "Lock", () => {
                        gestures.Locked = !gestures.Locked;
                        if (!gestures.Locked && !gestures.Selected)
                        {
                            gestures.Selected = scanner.FirstVisible();
                            if (gestures.Selected) current = gestures.Selected.Data;
                        }
                        DrawViewer();
                    });
                    ui.Button(actions, "Inspect in 3D", () => Inspect(Page.Scanner), true);
                }
            }
            var nav = ui.Row(ui.Footer);
            ui.Button(nav, ar || inspectOrigin == Page.Home ? "Home" : inspectOrigin == Page.Scanner ? "Return to AR" : "Collection", Back);
            ui.Button(nav, "Help", () => Help(page));
            if (gestures.Selected) ui.Button(nav, "Save photo", () => StartCoroutine(Photo()));
            if (ar && !current) ui.Button(nav, "Collection", Collection);
        }

        IEnumerator Photo()
        {
            var canvas = GetComponentInChildren<Canvas>();
            canvas.enabled = false;
            yield return new WaitForEndOfFrame();
            string name = "MuseAR-" + DateTime.Now.ToString("yyyyMMdd-HHmmssfff") + ".png";
            Texture2D capture = null;
            try
            {
                capture = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(Application.persistentDataPath, name), capture.EncodeToPNG());
                if (scanMessage) scanMessage.text = "Saved to app storage • " + name;
            }
            catch (Exception)
            {
                if (scanMessage) scanMessage.text = "Could not save this photo. Check available storage.";
            }
            finally
            {
                if (capture) Destroy(capture);
                canvas.enabled = true;
            }
        }

        void ShowInfo(Page origin)
        {
            infoOrigin = origin;
            if (page != Page.Quiz) infoExhibit = current;
            page = Page.Info;
            gestures.ViewingCamera = null;
            ui.Open();
            ui.Button(ui.Body, "Back", ReturnFromInfo);
            var exhibit = infoExhibit;
            ui.Label(ui.Body, exhibit.category, 15);
            ui.Label(ui.Body, exhibit.displayName, 31, true);
            if (!string.IsNullOrEmpty(exhibit.scientificName)) ui.Label(ui.Body, exhibit.scientificName);
            ui.Picture(ui.Body, exhibit.thumbnail, 142);
            ui.Label(ui.Body, exhibit.description);
            if (exhibit.HasModel) ui.Button(ui.Body, "Inspect in 3D", () => {
                current = exhibit;
                Inspect(origin == Page.Inspect ? inspectOrigin : origin);
            }, true);
            if (!string.IsNullOrEmpty(exhibit.sourceUrl))
                ui.Button(ui.Body, exhibit.sourceTitle, () => Application.OpenURL(exhibit.sourceUrl));
            if (exhibit.narration)
            {
                var row = ui.Row(ui.Body);
                ui.Button(row, "Play / resume", () => {
                    if (speaker.clip != exhibit.narration || speaker.time == 0f) { speaker.clip = exhibit.narration; speaker.Play(); }
                    else speaker.UnPause();
                });
                ui.Button(row, "Pause", speaker.Pause);
                ui.Button(row, "Stop", speaker.Stop);
            }
            if (exhibit.question != null && !string.IsNullOrWhiteSpace(exhibit.question.prompt)) ui.Button(ui.Body, "Try the exhibit quiz", () => Quiz(-1));
        }

        void Quiz(int choice)
        {
            page = Page.Quiz;
            var q = infoExhibit.question;
            ui.Open();
            ui.Button(ui.Body, "Back to exhibit", () => ShowInfo(infoOrigin));
            ui.Label(ui.Body, infoExhibit.displayName, 16);
            ui.Label(ui.Body, q.prompt, 25, true);
            if (choice < 0)
            {
                for (int i = 0; i < q.choices.Length; i++)
                {
                    int picked = i;
                    ui.Button(ui.Body, q.choices[i], () => Quiz(picked));
                }
                return;
            }
            bool correct = choice == q.answerIndex;
            ui.Label(ui.Body, correct ? "Correct • 1 / 1" : "Score • 0 / 1", 22, true);
            ui.Label(ui.Body, q.explanation);
            if (correct) { PlayerPrefs.SetInt("MuseAR.quiz." + infoExhibit.exhibitId, 1); PlayerPrefs.Save(); }
            ui.Button(ui.Body, "Try again", () => Quiz(-1));
        }

        void Passport()
        {
            page = Page.Passport;
            ui.Open();
            ui.Button(ui.Body, "Back to museum", Home);
            ui.Label(ui.Body, "Museum passport", 32, true);
            ui.Label(ui.Body, SeenCount + " of " + Available + " discovered  •  " + (Available == 0 ? 0 : 100 * SeenCount / Available) + "%");
            if (SeenCount > 0) ui.Label(ui.Body, SeenCount == Available ? "Badge • Museum Master" : "Badge • First Discovery", 19, true);
            foreach (var entry in catalog.Where(e => e.HasMarker))
                ui.Label(ui.Body, entry.displayName + (Seen(entry) ? "  •  Discovered" : "  •  Awaiting scan") +
                    (PlayerPrefs.GetInt("MuseAR.quiz." + entry.exhibitId) == 1 ? "  •  Quiz completed" : ""));
        }

        void Settings()
        {
            page = Page.Settings;
            ui.Open();
            ui.Button(ui.Body, "Back to museum", Home);
            ui.Label(ui.Body, "Visitor settings", 31, true);
            ui.Button(ui.Body, "Text size • " + (ui.TextScale > 1 ? "Large" : "Standard"), () => {
                ui.TextScale = ui.TextScale > 1 ? 1 : 1.2f;
                PlayerPrefs.SetInt("MuseAR.large", ui.TextScale > 1 ? 1 : 0); PlayerPrefs.Save(); Settings();
            });
            ui.Button(ui.Body, "Guide audio • " + Mathf.RoundToInt(speaker.volume * 100) + "%", () => {
                speaker.volume = speaker.volume >= 1 ? 0 : speaker.volume + .25f;
                PlayerPrefs.SetFloat("MuseAR.volume", speaker.volume); PlayerPrefs.Save(); Settings();
            });
            ui.Button(ui.Body, resetRequested ? "Confirm clearing passport and quiz scores" : "Reset visitor progress", () => {
                if (resetRequested) foreach (var item in catalog)
                {
                    PlayerPrefs.DeleteKey("MuseAR.seen." + item.exhibitId);
                    PlayerPrefs.DeleteKey("MuseAR.quiz." + item.exhibitId);
                }
                resetRequested = !resetRequested; PlayerPrefs.Save(); Settings();
            });
            ui.Button(ui.Body, "How to explore", () => Help(Page.Settings));
            ui.Label(ui.Body, "Privacy", 20, true);
            ui.Label(ui.Body, "Camera frames support on-device image recognition. Museum passport and quiz progress are stored on this device. Source links open in your browser.");
            ui.Label(ui.Body, "MuseAR " + Application.version + " • English");
            ui.Label(ui.Body, "Anatomy models and marker artwork from the original Swayam Bio project. Educational sources are listed on each exhibit.");
        }

        void Help(Page origin)
        {
            helpOrigin = origin;
            page = Page.Help;
            gestures.ViewingCamera = null;
            ui.Open();
            ui.Button(ui.Body, "Back", Back);
            ui.Label(ui.Body, "How to explore", 30, true);
            ui.Label(ui.Body, "Keep the entire biology card in the camera view. Use even lighting. Tap a visible specimen to select it. Lock selection while two cards are in view.");
            ui.Label(ui.Body, "Begin a drag on the model to rotate it. Pinch with two fingers to zoom. Move both fingers together to pan. Reset restores the opening pose.");
            ui.Label(ui.Body, "Choose Inspect in 3D to put the card down. In the editor, drag with the mouse, use the scroll wheel to zoom and Shift-drag to pan.");
        }

        void ReturnFromInfo()
        {
            speaker.Stop();
            if (infoOrigin == Page.Scanner || infoOrigin == Page.Inspect) ResumeViewer(infoOrigin);
            else if (infoOrigin == Page.Home) Home();
            else Collection();
        }

        void ResumeViewer(Page destination)
        {
            page = destination;
            gestures.ViewingCamera = destination == Page.Scanner ? scanner.Camera : studio;
            if (destination == Page.Scanner && gestures.Selected) current = gestures.Selected.Data;
            DrawViewer();
        }

        void Back()
        {
            switch (page)
            {
                case Page.Info: ReturnFromInfo(); break;
                case Page.Quiz: ShowInfo(infoOrigin); break;
                case Page.Help:
                    if (helpOrigin == Page.Settings) Settings(); else ResumeViewer(helpOrigin);
                    break;
                case Page.Inspect:
                    if (inspectOrigin == Page.Scanner) Scan();
                    else if (inspectOrigin == Page.Home) Home();
                    else Collection();
                    break;
                case Page.Settings: resetRequested = false; Home(); break;
                case Page.Home: case Page.Welcome: break;
                default: Home(); break;
            }
        }
    }
}

