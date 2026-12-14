using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace MuseAR.Tests
{
    public sealed class GalleryTests
    {
        [UnityTest]
        public IEnumerator ManipulationPreservesAnchorAndSiblingAndResetsPose()
        {
            var data = Resources.Load<ExhibitData>("MuseumCatalog/skull");
            Assert.That(data, Is.Not.Null);
            var anchor = new GameObject("Observer test fixture");
            anchor.transform.SetPositionAndRotation(new Vector3(3,4,5), Quaternion.Euler(32,12,5));
            try
            {
                var first = ExhibitView.Create(data, anchor.transform, 1f);
                var second = ExhibitView.Create(data, anchor.transform, 1f);
                Assert.That(first && second);
                var initial = first.transform.localPosition;
                var camera = anchor.AddComponent<Camera>();
                first.Rotate(new Vector2(90,30));
                first.Pan(Vector2.one, camera);
                first.Zoom(100);
                Assert.AreEqual(data.maxZoom, first.transform.localScale.x);
                Assert.AreEqual(Vector3.one, second.transform.localScale);
                Assert.AreEqual(Quaternion.identity, second.transform.localRotation);
                Assert.AreEqual(new Vector3(3,4,5), anchor.transform.position);
                Assert.That(Quaternion.Angle(anchor.transform.rotation, Quaternion.Euler(32,12,5)), Is.LessThan(.01f));
                first.Zoom(.0001f);
                Assert.AreEqual(data.minZoom, first.transform.localScale.x);
                first.ResetPose();
                Assert.AreEqual(initial, first.transform.localPosition);
                Assert.AreEqual(Quaternion.identity, first.transform.localRotation);
                Assert.AreEqual(Vector3.one, first.transform.localScale);
                first.SetVisible(false);
                Assert.That(second.isActiveAndEnabled);
                Assert.That(!first.isActiveAndEnabled);
            }
            finally { Object.Destroy(anchor); }
            yield return null;
        }

        [UnityTest]
        public IEnumerator HomeToInspectionWithoutCamera()
        {
            yield return SceneManager.LoadSceneAsync("Museum");
            yield return new WaitForSecondsRealtime(1);
            Click("Explore collection");
            var skull = Object.FindObjectsOfType<Button>().Single(b => b.name.StartsWith("The human skull"));
            skull.onClick.Invoke();
            Click("Inspect in 3D");
            Assert.IsTrue(Object.FindObjectOfType<ExhibitView>());
            Assert.IsFalse(Object.FindObjectOfType<MuseumScanner>().Active);
            Click("Collection");
            yield return null;
            Assert.IsFalse(Object.FindObjectOfType<ExhibitView>());
            Assert.AreEqual(1, Object.FindObjectsOfType<MuseumApp>().Length);
        }

        static void Click(string caption) =>
            Object.FindObjectsOfType<Button>().Single(b => b.name == caption).onClick.Invoke();
    }
}

