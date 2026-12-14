using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Vuforia;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

namespace MuseAR
{
    public sealed class MuseumScanner : MonoBehaviour
    {
        sealed class Entry
        {
            public ExhibitData data;
            public ExhibitView view;
            public Coroutine loss;
            public bool visible;
        }

        public event Action<ExhibitView, bool> VisibilityChanged;
        public event Action<string> Message;
        public event Action<Camera> CameraOpened;
        public Camera Camera { get; private set; }
        public bool Active { get; private set; }
        public int ActiveCount { get; private set; }
        readonly Dictionary<ObserverBehaviour, Entry> entries = new Dictionary<ObserverBehaviour, Entry>();
        ExhibitData[] catalog;
        VuforiaBehaviour engine;
        bool ready;
        int session;

        public void Open(ExhibitData[] exhibits)
        {
            if (Active) return;
            Active = true;
            catalog = exhibits;
            int current = ++session;
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
            {
                var callbacks = new PermissionCallbacks();
                callbacks.PermissionGranted += _ => { if (Active && current == session) StartCamera(); };
                callbacks.PermissionDenied += _ => Denied(current);
                callbacks.PermissionDeniedAndDontAskAgain += _ => Denied(current);
                Message?.Invoke("Allow camera access to scan an exhibit.");
                Permission.RequestUserPermission(Permission.Camera, callbacks);
                return;
            }
#endif
            StartCamera();
        }

        void Denied(int request)
        {
            if (Active && request == session)
                Message?.Invoke("Camera access is off. Enable it in Android settings or explore the collection in 3D.");
        }

        void StartCamera()
        {
            var config = VuforiaConfiguration.Instance;
            if (!config || string.IsNullOrWhiteSpace(config.Vuforia.LicenseKey))
            {
                Message?.Invoke("Scanner setup needs a Vuforia app license. The collection is available offline.");
                return;
            }
            if (!engine)
            {
                var root = new GameObject("ARCamera");
                root.SetActive(false);
                root.tag = "MainCamera";
                root.transform.SetParent(transform, false);
                Camera = root.AddComponent<Camera>();
                Camera.nearClipPlane = .01f;
                Camera.farClipPlane = 2000;
                Camera.clearFlags = CameraClearFlags.SolidColor;
                Camera.backgroundColor = Color.black;
                Camera.depth = 1;
                engine = root.AddComponent<VuforiaBehaviour>();
            }
            var app = VuforiaApplication.Instance;
            app.OnVuforiaInitialized += Initialized;
            app.OnVuforiaStarted += RegisterTargets;
            app.OnVuforiaError += EngineError;
            Message?.Invoke("Starting the camera…");
            engine.gameObject.SetActive(true);
            CameraOpened?.Invoke(Camera);
            if (!app.IsInitialized) app.Initialize();
            if (app.IsRunning) RegisterTargets();
            StartCoroutine(StartupTimeout(session));
        }

        IEnumerator StartupTimeout(int token)
        {
            yield return new WaitForSecondsRealtime(15f);
            if (Active && token == session && !ready)
                Message?.Invoke("Camera unavailable. Check device support and camera permission, or open the collection.");
        }

        void Initialized(VuforiaInitError result)
        {
            if (result == VuforiaInitError.NONE) return;
            ready = true;
            Message?.Invoke("Scanner could not start (" + result + "). You can still inspect the collection.");
        }

        void EngineError(VuforiaEngineError result)
        {
            foreach (var entry in entries.Values)
            {
                if (entry.visible && entry.loss == null) entry.loss = StartCoroutine(Lose(entry));
            }
            Message?.Invoke("Camera interrupted (" + result + "). Return home to retry, or inspect the collection in 3D.");
        }

        void RegisterTargets()
        {
            if (!Active || ready || engine.ObserverFactory == null) return;
            ready = true;
            foreach (var exhibit in catalog)
            {
                if (!exhibit.HasMarker) continue;
                var observer = engine.ObserverFactory.CreateImageTarget(exhibit.databasePath, exhibit.targetName);
                if (!observer) { Debug.LogWarning("Missing image target for " + exhibit.exhibitId); continue; }
                entries.Add(observer, new Entry { data = exhibit });
                observer.OnTargetStatusChanged += StatusChanged;
                StatusChanged(observer, observer.TargetStatus);
            }
            if (ActiveCount == 0)
                Message?.Invoke(entries.Count > 0 ? "Point the camera at a biology exhibit card." : "No exhibit markers could be loaded. Open the collection.");
        }

        void StatusChanged(ObserverBehaviour observer, TargetStatus state)
        {
            if (!Active || !entries.TryGetValue(observer, out var entry)) return;
            if (state.Status == Status.TRACKED)
            {
                if (entry.loss != null) { StopCoroutine(entry.loss); entry.loss = null; }
                if (entry.visible) return;
                if (!entry.view)
                {
                    float width = ((ImageTargetBehaviour)observer).GetSize().x * entry.data.targetCoverage;
                    entry.view = ExhibitView.Create(entry.data, observer.transform, width);
                    if (!entry.view) { Message?.Invoke("Model unavailable for " + entry.data.displayName); return; }
                }
                entry.view.SetVisible(true);
                entry.visible = true;
                ActiveCount++;
                VisibilityChanged?.Invoke(entry.view, true);
            }
            else if (entry.visible && entry.loss == null) entry.loss = StartCoroutine(Lose(entry));
        }

        IEnumerator Lose(Entry entry)
        {
            yield return new WaitForSecondsRealtime(.35f);
            entry.visible = false;
            ActiveCount--;
            entry.view.SetVisible(false);
            VisibilityChanged?.Invoke(entry.view, false);
            // Keep the visitor's pose during brief occlusions, then release the instance.
            yield return new WaitForSecondsRealtime(8f);
            entry.view.Release();
            entry.view = null;
            entry.loss = null;
        }

        public ExhibitView FirstVisible()
        {
            foreach (var entry in entries.Values) if (entry.visible) return entry.view;
            return null;
        }

        public void Close()
        {
            if (!Active) return;
            Active = false;
            session++;
            StopAllCoroutines();
            var app = VuforiaApplication.Instance;
            app.OnVuforiaInitialized -= Initialized;
            app.OnVuforiaStarted -= RegisterTargets;
            app.OnVuforiaError -= EngineError;
            foreach (var pair in entries)
            {
                if (!pair.Key) continue;
                pair.Key.OnTargetStatusChanged -= StatusChanged;
                pair.Key.gameObject.SetActive(false);
                Destroy(pair.Key.gameObject);
            }
            entries.Clear();
            if (engine) engine.gameObject.SetActive(false);
            ready = false;
            ActiveCount = 0;
        }

        void OnDestroy() => Close();
    }
}

