using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Fungiiiii.Runtime.Player;
using Fungiiiii.Runtime.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using static Fungiiiii.Tests.PlayMode.PlaytestLoopGame;

namespace Fungiiiii.Tests.PlayMode
{
    /// <summary>Mushrooms walk around tree trunks and rocks instead of through them.</summary>
    public sealed class WalkObstaclesPlayModeTests
    {
        private const float Radius = 0.2f;
        private const float Lift = 0.3f;
        private const float TrunkRadius = 0.3f;

        /// <summary>The bench stands high above any level a previous test left loaded.</summary>
        private static readonly Vector3 O = new Vector3(0f, 500f, 0f);

        private readonly List<GameObject> made = new List<GameObject>();

        [TearDown]
        public void CleanUp()
        {
            foreach (var each in made)
            {
                Object.Destroy(each);
            }

            made.Clear();
        }

        [Test]
        public void AStepAtATrunk_StopsAtItsSurface()
        {
            var walker = Bench(O + new Vector3(0f, 0f, 2f));

            var end = WalkObstacles.Limit(O, O + new Vector3(0f, 0f, 4f), Radius, Lift, walker, out var blocked) - O;

            Assert.That(blocked, Is.True, "Nothing stood in the way.");
            Assert.That(end.z, Is.InRange(2f - TrunkRadius - Radius - 0.1f, 2f - TrunkRadius - Radius), "The step did not stop at the trunk.");
            Assert.That(end.x, Is.EqualTo(0f).Within(0.01f));
        }

        [Test]
        public void AStepGrazingATrunk_SlidesAlongIt()
        {
            var walker = Bench(O + new Vector3(0f, 0f, 2f));
            var start = O + new Vector3(0.3f, 0f, 1.2f);

            var end = WalkObstacles.Limit(start, start + new Vector3(0f, 0f, 1.6f), Radius, Lift, walker, out var blocked);

            Assert.That(blocked, Is.True);
            Assert.That(Flat(end, O + new Vector3(0f, 0f, 2f)), Is.GreaterThan(TrunkRadius + Radius - 0.05f), "The walker went into the trunk.");
            Assert.That(Flat(end, start), Is.GreaterThan(0.5f), "The walker stopped instead of sliding along the trunk.");
            Assert.That(end.x, Is.GreaterThan(start.x), "It did not slide round the trunk's side.");
        }

        [Test]
        public void TheGround_ItsOwnBody_AndOtherWalkers_DoNotBlock()
        {
            var walker = Bench(O + new Vector3(5f, 0f, 0f));
            var other = new GameObject("Other Walker", typeof(SphereCollider), typeof(TestWalker));
            made.Add(other);
            other.transform.position = O + new Vector3(0f, Lift, 1f);
            Physics.SyncTransforms();

            var end = WalkObstacles.Limit(O, O + new Vector3(0f, 0f, 1.5f), Radius, Lift, walker, out var blocked);

            Assert.That(blocked, Is.False, "The ground, its own body or another walker blocked the step.");
            Assert.That(Flat(end, O + new Vector3(0f, 0f, 1.5f)), Is.LessThan(0.001f));
        }

        [UnityTest]
        public IEnumerator AWildMushroom_FleeingAtATreeTrunk_DoesNotGoThroughIt()
        {
            yield return Load();
            var game = Bootstrap;
            var terrain = Terrain.activeTerrain;
            var data = terrain.terrainData;
            var prototype = System.Array.FindIndex(data.treePrototypes, each => each.prefab.name == "PF_Tree");
            Assume.That(prototype, Is.GreaterThanOrEqualTo(0), "PF_Tree is not a tree of the terrain.");
            var tree = data.treeInstances.First(each =>
                each.prototypeIndex == prototype && data.GetSteepness(each.position.x, each.position.z) < 3f);
            var trunk = Vector3.Scale(tree.position, data.size) + terrain.GetPosition();
            var trunkRadius = data.treePrototypes[prototype].prefab.GetComponent<CapsuleCollider>().radius * tree.widthScale;

            // The player far away; a net lands on the far side, so that it flees straight at the trunk.
            MovePlayer(trunk + new Vector3(30f, 0f, 0f));
            var mushroom = game.Mushrooms.First(each => each.IsFree);
            mushroom.transform.position = trunk + new Vector3(-1.5f, 0f, 0f);
            mushroom.Scare(trunk + new Vector3(-2.5f, 0f, 0f));

            var closest = float.MaxValue;
            var elapsed = 0f;
            while (elapsed < 2f)
            {
                elapsed += Time.deltaTime;
                yield return null;
                closest = Mathf.Min(closest, Flat(mushroom.transform.position, trunk));
            }

            Assert.That(closest, Is.GreaterThan(trunkRadius), $"The mushroom went through the trunk: {closest:0.00} m from its axis.");
        }

        /// <summary>Flat ground and a trunk at <paramref name="trunk"/>; returns the walker, with its own body.</summary>
        private Transform Bench(Vector3 trunk)
        {
            var ground = new GameObject("Ground", typeof(BoxCollider));
            made.Add(ground);
            ground.GetComponent<BoxCollider>().size = new Vector3(20f, 1f, 20f);
            ground.transform.position = O + new Vector3(0f, -0.5f, 0f);

            var stem = new GameObject("Trunk", typeof(CapsuleCollider));
            made.Add(stem);
            var capsule = stem.GetComponent<CapsuleCollider>();
            capsule.radius = TrunkRadius;
            capsule.height = 3f;
            stem.transform.position = trunk + Vector3.up * 1.5f;

            var walker = new GameObject("Walker", typeof(SphereCollider));
            made.Add(walker);
            walker.GetComponent<SphereCollider>().radius = Radius;
            walker.transform.position = O + Vector3.up * Lift;

            Physics.SyncTransforms();
            return walker.transform;
        }

        private static void MovePlayer(Vector3 position)
        {
            var player = Object.FindFirstObjectByType<PlayerMotor>();
            var controller = player.GetComponent<CharacterController>();
            position.y = Terrain.activeTerrain.SampleHeight(position) + Terrain.activeTerrain.GetPosition().y + 1.1f;
            controller.enabled = false;
            player.transform.position = position;
            controller.enabled = true;
        }

        private static float Flat(Vector3 a, Vector3 b)
        {
            return new Vector2(a.x - b.x, a.z - b.z).magnitude;
        }
    }

    /// <summary>Another creature on the bench.</summary>
    internal sealed class TestWalker : MonoBehaviour, IWalker
    {
    }
}
