using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

namespace SCF.Tests
{
    public sealed class RingSceneTests
    {
        Scene scene;
        DemoGame game;
        [UnitySetUp]
        public IEnumerator OpenRing()
        {
            yield return SceneManager.LoadSceneAsync("Ring",LoadSceneMode.Additive);
            scene=SceneManager.GetSceneByName("Ring");
            game=scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<DemoGame>()).Single();
            Assert.That(game.Match.Phase,Is.EqualTo(Stage.Home));
        }

        [UnityTearDown]
        public IEnumerator CloseRing()
        {
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        [UnityTest]
        public IEnumerator TrainingUsesBothLocalControllersAndBothLanguages()
        {
            var match=game.Match;
            match.OpenTraining();
            Assert.IsTrue(game.Developer && match.Training && match.Authority);
            match.CycleTrainingFighter(1);
            Assert.AreEqual(2,match.Profiles[1]);
            match.ToggleReady();
            Assert.That(match.Phase,Is.EqualTo(Stage.Countdown));
            float deadline=Time.realtimeSinceStartup+8;
            while (match.Phase==Stage.Countdown && Time.realtimeSinceStartup<deadline) yield return null;
            Assert.That(match.Phase,Is.EqualTo(Stage.Fighting));
            game.Parse("Geh nach links");
            Assert.AreEqual("step.left",match.World.Fighter(0).ActionId);
            match.SwapSide();
            game.Parse("Move forward right");
            Assert.AreEqual("step.in_right",match.World.Fighter(1).ActionId);
            yield return new WaitForSeconds(.72f);
            Assert.AreEqual(2,match.Attempts);
            Assert.Greater(match.World.Center(0).z,.2f);
            Assert.AreEqual(0,match.BytesSent);
            match.Leave();
            Assert.IsNull(match.World);
            Assert.IsFalse(match.Training);
            Assert.That(match.Phase,Is.EqualTo(Stage.Home));
        }

        [UnityTest]
        public IEnumerator KeyboardChordControlsOneFighterAndDebugCanBeHidden()
        {
            var match=game.Match;
            match.OpenTraining();
            match.ToggleReady();
            yield return new WaitForSeconds(2.2f);
            Assert.That(match.Phase,Is.EqualTo(Stage.Fighting));
#if UNITY_EDITOR
            // Batch mode has no focused Game view. Restore the user's routing after the test.
            var focus=InputSystem.settings.editorInputBehaviorInPlayMode;
            var background=InputSystem.settings.backgroundBehavior;
            InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
#endif
            var keyboard=InputSystem.AddDevice<Keyboard>();
            try
            {
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.W,Key.D,Key.F2,Key.F3));
                yield return null;
                Assert.IsTrue(keyboard.wKey.isPressed && keyboard.dKey.isPressed,"No input reached the Game view");
                Assert.AreEqual("step.in_right",match.World.Fighter(0).ActionId);
                Assert.IsTrue(game.ShowStats && game.ShowShapes);
                InputSystem.QueueStateEvent(keyboard,new KeyboardState());
                yield return null;
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Tab,Key.F1,Key.F2,Key.F3));
                yield return null;
                Assert.AreEqual(1,match.Side);
                Assert.IsFalse(game.ShowControls || game.ShowStats || game.ShowShapes);
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Q));
                yield return null;
                Assert.AreEqual("move.circle",match.World.Fighter(1).ActionId);
                Assert.AreEqual(2,match.Attempts);
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
#if UNITY_EDITOR
                InputSystem.settings.backgroundBehavior=background;
                InputSystem.settings.editorInputBehaviorInPlayMode=focus;
#endif
                match.Leave();
            }
        }

        [UnityTest]
        public IEnumerator CameraSeparatesSustainedOverlapWithoutOrbiting()
        {
            game.enabled=false;
            var arena=game.arena;
            using var world=new FightWorld(game.catalog,false,0,1);
            world.Preview(0);
            var heading=Quaternion.Euler(0,arena.yaw,0)*Vector3.forward;
            for (int i=0;i<2;i++)
            {
                var shift=(i==0 ? -1 : 1)*heading*.7f-world.Bones(i)[0].position;
                shift.y=0;
                foreach (var bone in world.Bones(i)) bone.position+=shift;
            }
            var stop=Time.unscaledTime+2;
            while (Time.unscaledTime<stop)
            {
                arena.Frame(world,false,false,false);
                yield return null;
            }
            float offset=Mathf.Abs(Mathf.DeltaAngle(arena.yaw,arena.view.transform.eulerAngles.y));
            Assert.That(offset,Is.InRange(arena.occlusionAngle*.8f,arena.occlusionAngle+.01f));
        }

        [Test]
        public void StoredRingHasOnlyFourWallsAndOneFloor()
        {
            var shapes=game.arena.GetComponentsInChildren<Collider>();
            Assert.AreEqual(5,shapes.Length);
            Physics.SyncTransforms();
            foreach (var direction in new[]{Vector3.left,Vector3.right,Vector3.forward,Vector3.back,Vector3.down})
            {
                Assert.IsTrue(Physics.Raycast(Vector3.up,direction,out var hit,5));
                Assert.That(hit.distance,Is.EqualTo(direction==Vector3.down ? 1 : 4).Within(.002f));
            }
            Assert.That(game.arena.paddingAndRopes.Length,Is.EqualTo(44));
            Assert.IsFalse(game.arena.view.orthographic);
        }

        [TestCase(16f/9)]
        [TestCase(4f/3)]
        [TestCase(1f)]
        public void CameraKeepsOppositeCornersWithoutMovingAnyBones(float aspect)
        {
            var arena=game.arena;
            var camera=arena.view;
            camera.aspect=aspect;
            using var world=new FightWorld(game.catalog,false,0,1);
            foreach (int sign in new[]{1,-1})
            {
                world.Preview(0);
                for (int i=0;i<2;i++)
                {
                    Vector3 delta=new Vector3(3.47f,0,sign*3.47f)*(i==0 ? -1 : 1)-world.Center(i);
                    delta.y=0;
                    foreach (var bone in world.Bones(i)) bone.position+=delta;
                }
                var points=world.Bones(0).Concat(world.Bones(1)).Select(t=>t.position).ToArray();
                arena.Frame(world,false,false,false);
                var actual=world.Bones(0).Concat(world.Bones(1)).Select(t=>t.position).ToArray();
                CollectionAssert.AreEqual(points,actual);
                foreach (var point in points)
                {
                    var screen=camera.WorldToViewportPoint(point);
                    Assert.Greater(screen.z,0);
                    Assert.That(screen.x,Is.InRange(.03f,.97f));
                    Assert.That(screen.y,Is.InRange(.03f,.97f));
                }
            }
        }
    }
}
