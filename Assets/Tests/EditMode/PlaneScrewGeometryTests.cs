using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace ScrewPuzzle.Tests
{
    public class PlaneScrewGeometryTests
    {
        [Test]
        public void OversizedTapTarget_DoesNotBlockUntilVisibleHeadIsInTheWay()
        {
            var model = new GameObject("Tap target geometry model");
            try
            {
                var target = new GameObject("Target");
                target.transform.SetParent(model.transform, false);
                var screw = target.AddComponent<Radio3DScrew>();
                screw.Initialize(ScrewColorId.Red);
                var other = GameObject.CreatePrimitive(PrimitiveType.Cube);
                other.transform.SetParent(model.transform, false);
                other.transform.localPosition = new Vector3(.6f, 1, 0);
                other.GetComponent<BoxCollider>().size = Vector3.one * 2;
                var head = GameObject.CreatePrimitive(PrimitiveType.Cube);
                head.name = "Head Visual";
                head.transform.SetParent(other.transform, false);
                head.transform.localScale = Vector3.one * .2f;
                var otherScrew = other.AddComponent<Radio3DScrew>();
                otherScrew.Initialize(ScrewColorId.Blue);
                Assert.That(screw.IsAccessible, Is.True, "Only the finger-sized proxy overlaps the path.");
                other.transform.localPosition = Vector3.up;
                Assert.That(screw.IsAccessible, Is.False, "The visible head now physically overlaps the path.");
            }
            finally { Object.DestroyImmediate(model); }
        }

        [Test]
        public void Accessibility_FollowsGeometryInsteadOfAssignedAssembly()
        {
            var model = new GameObject("Accessibility model");
            try
            {
                var cover = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cover.transform.SetParent(model.transform, false);
                cover.transform.localPosition = new Vector3(2, 1, 0);
                var plate = cover.AddComponent<Radio3DPlate>();
                var target = new GameObject("Target screw");
                target.transform.SetParent(model.transform, false);
                var screw = target.AddComponent<Radio3DScrew>();
                screw.Initialize(ScrewColorId.Red, plate);
                Assert.That(screw.IsAccessible, Is.True, "An unrelated assembly cannot lock an exposed screw.");
                cover.transform.localPosition = Vector3.up;
                Assert.That(screw.IsAccessible, Is.False, "An object in the removal path blocks the screw.");
                cover.transform.localPosition = Vector3.zero;
                Assert.That(screw.IsAccessible, Is.False, "A head embedded in a cover is blocked too.");
                cover.transform.localPosition = Vector3.down;
                Assert.That(screw.IsAccessible, Is.True, "The mounting surface behind the head is not a blocker.");
                cover.GetComponent<Collider>().enabled = false;
                var other = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                other.name = "Blocking screw";
                other.transform.SetParent(model.transform, false);
                other.transform.localPosition = Vector3.up;
                var blockingScrew = other.AddComponent<Radio3DScrew>();
                blockingScrew.Initialize(ScrewColorId.Blue);
                Assert.That(screw.IsAccessible, Is.False, "Another screw can obstruct removal.");
                blockingScrew.Detach();
                Assert.That(screw.IsAccessible, Is.True, "Removing the obstruction immediately opens access.");
                Object.DestroyImmediate(other);
                cover.GetComponent<Collider>().enabled = true;
                cover.transform.localPosition = Vector3.up;
                screw.Initialize(ScrewColorId.Red);
                Assert.That(screw.IsAccessible, Is.False, "Physical covers block even without an assigned dependency.");
                model.transform.rotation = Quaternion.Euler(37, 83, 121);
                model.transform.localScale = Vector3.one * .7f;
                Assert.That(screw.IsAccessible, Is.False, "Blocking follows the toy when rotated and scaled.");
                cover.SetActive(false);
                Assert.That(screw.IsAccessible, Is.True);
            }
            finally { Object.DestroyImmediate(model); }
        }

        [Test]
        public void PhillipsOpening_HasALowerFloorThanTheHeadFace()
        {
            var mesh = (Mesh)typeof(Radio3DPrototypeBootstrap)
                .GetMethod("CreateRecessedHead", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, null);
            var probe = new GameObject("Recess depth probe");
            try
            {
                probe.transform.position = Vector3.one * 100;
                var collider = probe.AddComponent<MeshCollider>();
                collider.sharedMesh = mesh;
                Physics.SyncTransforms();
                Assert.That(collider.Raycast(new Ray(probe.transform.position + Vector3.up * 2, Vector3.down), out var floor, 3), Is.True);
                Assert.That(collider.Raycast(new Ray(probe.transform.position + new Vector3(.4f, 2, 0), Vector3.down), out var face, 3), Is.True);
                Assert.That(floor.distance, Is.EqualTo(1.85f).Within(.002f));
                Assert.That(face.distance, Is.EqualTo(1f).Within(.002f));
                Assert.That(floor.distance, Is.GreaterThan(face.distance + .8f));
            }
            finally
            {
                Object.DestroyImmediate(probe);
                Object.DestroyImmediate(mesh);
            }
        }
    }
}
