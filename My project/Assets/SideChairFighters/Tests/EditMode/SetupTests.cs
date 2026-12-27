using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;

namespace SCF.Tests
{
    public sealed class SetupTests
    {
        [Test]
        public void SetupTwicePreservesBoundAssetsAndScene()
        {
            DemoSetup.Run();
            var before=File.ReadAllBytes(DemoSetup.ScenePath);
            var data=File.ReadAllBytes(DemoSetup.CatalogPath);
            DemoSetup.Run();
            CollectionAssert.AreEqual(before,File.ReadAllBytes(DemoSetup.ScenePath));
            CollectionAssert.AreEqual(data,File.ReadAllBytes(DemoSetup.CatalogPath));
            Assert.AreEqual(1,EditorBuildSettings.scenes.Count(s=>s.path==DemoSetup.ScenePath));
        }
    }
}
