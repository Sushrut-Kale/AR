using MuseAR.Editor;
using NUnit.Framework;
using UnityEngine;

namespace MuseAR.Tests
{
    public sealed class CatalogTests
    {
        [Test]
        public void MuseumAssetsResolve() => Assert.DoesNotThrow(MuseumProject.Validate);

        [TestCase("tiger")]
        [TestCase("elephant")]
        [TestCase("lion")]
        public void WildlifePreviewHasNoUnverifiedMarker(string id)
        {
            var exhibit = Resources.Load<ExhibitData>("MuseumCatalog/" + id);
            Assert.IsTrue(exhibit);
            Assert.IsFalse(exhibit.HasMarker);
            Assert.IsFalse(exhibit.HasModel);
        }
    }
}

