using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace SCF.Tests
{
    public sealed class FighterModelTests
    {
        static GameObject Model(string name)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SideChairFighters/Prefabs/"+name+".prefab");
            Assert.That(prefab,Is.Not.Null);
            FighterRig.ValidateModel(prefab);
            return prefab;
        }

        [TestCase("Bruno","Plaster",2)]
        [TestCase("Flo","Sprout",2)]
        [TestCase("Toni","Headband",1)]
        public void BothCornersShareArtAndHaveDistinctTape(string name, string detail, int count)
        {
            var red = Model(name+"Red");
            var blue = Model(name+"Blue");
            foreach (var model in new[]{red,blue})
            {
                var parts = model.GetComponentsInChildren<MeshFilter>(true);
                Assert.That(parts.Count(p => p.name==detail), Is.EqualTo(count));
                Assert.That(parts.Count(p => p.name=="Eye"), Is.EqualTo(2));
                Assert.That(parts.Count(p => p.name=="Band"), Is.EqualTo(6));
                Assert.That(model.GetComponentsInChildren<FistPose>(true).Length, Is.EqualTo(2));
                foreach (var part in parts)
                {
                    Assert.That(AssetDatabase.Contains(part.sharedMesh), Is.True, part.name);
                    Assert.That(AssetDatabase.Contains(part.GetComponent<Renderer>().sharedMaterial), Is.True, part.name);
                }
            }
            var a = red.GetComponent<SkinnedMeshRenderer>();
            var b = blue.GetComponent<SkinnedMeshRenderer>();
            Assert.That(a.sharedMesh, Is.EqualTo(b.sharedMesh));
            Assert.That(a.sharedMaterial, Is.EqualTo(b.sharedMaterial));
            var tape = "ForeRight/Corner tape";
            Assert.That(red.transform.Find(tape).GetComponent<Renderer>().sharedMaterial.color,
                Is.Not.EqualTo(blue.transform.Find(tape).GetComponent<Renderer>().sharedMaterial.color));
        }

        [TestCase("BrunoRed")]
        [TestCase("FloBlue")]
        [TestCase("ToniRed")]
        public void TorsoFollowsHeadWithoutMovingHips(string name)
        {
            var actor = Object.Instantiate(Model(name));
            var baked = new Mesh();
            try
            {
                var body = actor.GetComponent<SkinnedMeshRenderer>();
                Assert.That(body.bones.Select(t => t.name), Is.EqualTo(new[]{"Pelvis","Torso","Head"}));
                body.BakeMesh(baked);
                var rest = baked.vertices;
                var top = rest.OrderByDescending(p=>p.y).First();
                int index = System.Array.IndexOf(rest,top);
                actor.transform.Find("Head").position += Vector3.forward*.14f;
                body.BakeMesh(baked);
                var moved = baked.vertices;
                Assert.That(moved[index].z-top.z, Is.EqualTo(.14f).Within(.001f));
                Assert.That(Vector3.Distance(rest[0],moved[0]), Is.LessThan(.001f));
                Assert.That(moved.Where((p,i) => p.z-rest[i].z>.02f && p.z-rest[i].z<.12f).Any(), Is.True);
                var hand = actor.transform.Find("HandRight");
                var finger = hand.Find("Hand/Finger");
                Quaternion rotation = finger.localRotation;
                hand.position += Vector3.right*.38f;
                hand.GetComponentInChildren<FistPose>().ApplyPose();
                Assert.That(Quaternion.Angle(rotation,finger.localRotation), Is.GreaterThan(10));
            }
            finally
            {
                Object.DestroyImmediate(baked);
                Object.DestroyImmediate(actor);
            }
        }
    }
}
