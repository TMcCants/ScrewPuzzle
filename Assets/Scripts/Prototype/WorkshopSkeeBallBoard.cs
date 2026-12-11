using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public partial class Radio3DPrototypeBootstrap
    {
        protected void BuildSkeeBall(out Transform toy, out List<Radio3DScrew> screws, out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Vintage-Arcade-Background", "Vintage Arcade Background");
            toy = new GameObject("Rotating Skee-Ball Machine").transform;
            var recipe = new WorkshopSkeeBallRecipe();
            plates = new Radio3DPlate[recipe.Names.Length];
            for (int f = 0; f < plates.Length; f++)
            {
                plates[f] = new GameObject(recipe.Names[f] + " Assembly").AddComponent<Radio3DPlate>();
                plates[f].transform.SetParent(toy, false);
            }
            var oak = ArcadeFinish(new Color(.68f, .35f, .12f), .02f, .38f);
            var maple = ArcadeFinish(new Color(.91f, .68f, .34f), .01f, .45f);
            var red = ArcadeFinish(new Color(.64f, .055f, .075f), .17f, .52f);
            var cream = ArcadeFinish(new Color(1f, .95f, .81f), .08f, .52f);
            var teal = ArcadeFinish(new Color(.025f, .39f, .40f), .2f, .5f);
            var chrome = ArcadeFinish(new Color(.69f, .79f, .80f), .7f, .7f);
            var dark = Material(new Color(.035f, .055f, .055f));
            var circuit = Material(new Color(.06f, .28f, .20f));
            Transform apron = plates[0].transform, lane = plates[1].transform, face = plates[4].transform;
            RoundedBody("Cherry Front Apron", apron, new Vector3(0, -.52f, -3.70f), new Vector3(2.45f, .94f, .18f), .08f, red);
            RoundedBody("Front Chrome Lip", apron, new Vector3(0, -.05f, -3.73f), new Vector3(2.48f, .10f, .24f), .035f, chrome);
            RoundedBody("Coin Escutcheon", apron, new Vector3(.58f, -.50f, -3.81f), new Vector3(.29f, .36f, .035f), .025f, chrome);
            RoundedBody("Coin Slot", apron, new Vector3(.58f, -.47f, -3.835f), new Vector3(.15f, .035f, .02f), .008f, dark);
            SkeeText("ROLL", apron, new Vector3(-.32f, -.50f, -3.805f), .10f, cream.color);
            RoundedBody("Maple Rolling Lane", lane, new Vector3(0, -.13f, -1.1f), new Vector3(2.24f, .24f, 5.18f), .055f, maple);
            for (int i = 0; i < 5; i++)
                RoundedBody("Maple Grain", lane, new Vector3(-.72f + .36f * i, -.007f, -1.10f), new Vector3(.008f, .003f, 4.9f), .001f, oak);
            SkeeLaunchRamp(lane, maple);
            for (int side = 0; side < 2; side++)
            {
                var rail = plates[2 + side].transform; float x = side == 0 ? -1.13f : 1.13f;
                RoundedBody("Oak Lane Rail", rail, new Vector3(x, -.05f, -1.05f), new Vector3(.24f, .48f, 5.35f), .07f, oak);
                RoundedBody("Ivory Rail Inlay", rail, new Vector3(x, .19f, -1.05f), new Vector3(.16f, .05f, 5.27f), .02f, cream);
            }
            RoundedBody("Scoring Backboard", face, new Vector3(0, 1.57f, 2.98f), new Vector3(2.43f, 2.78f, .18f), .10f, teal);
            // Concentric physical cups, open in the middle, mounted to the scoring face.
            for (int i = 0; i < 4; i++) SkeeRing(face, new Vector3(0, 1.47f + .13f * i, 2.73f - .045f * i), 1.03f - .235f * i, .045f, i % 2 == 0 ? cream : red);
            foreach (float x in new[] { -.82f, .82f })
            { SkeeRing(face, new Vector3(x, 2.56f, 2.73f), .205f, .035f, cream); SkeeText("100", face, new Vector3(x, 2.56f, 2.70f), .052f, cream.color); }
            SkeeText("50", face, new Vector3(0, 1.86f, 2.52f), .075f, cream.color);
            SkeeText("40", face, new Vector3(0, 1.20f, 2.51f), .064f, cream.color);
            SkeeText("30", face, new Vector3(0, .89f, 2.64f), .064f, cream.color);
            SkeeText("20", face, new Vector3(0, .60f, 2.70f), .064f, cream.color);
            var hood = plates[5].transform;
            RoundedBody("Score Marquee", hood, new Vector3(0, 3.20f, 3.0f), new Vector3(2.62f, .42f, .48f), .09f, red);
            SkeeText("SKEE BALL", hood, new Vector3(0, 3.2f, 2.745f), .108f, cream.color);
            RoundedBody("Score Counter", hood, new Vector3(0, 2.94f, 2.76f), new Vector3(.87f, .20f, .06f), .02f, dark);
            SkeeText("00000", hood, new Vector3(0, 2.94f, 2.715f), .055f, new Color(1f, .72f, .23f));
            foreach (float x in new[] { -1.30f, 1.30f })
                RoundedBody("Target Side Cheek", hood, new Vector3(x < 0 ? -1.24f : 1.24f, 1.67f, 2.74f), new Vector3(.28f, 2.85f, .58f), .065f, red);
            var cover = plates[6].transform;
            RoundedBody("Ball Return Lid", cover, new Vector3(0, -.43f, -1.12f), new Vector3(1.82f, .15f, 4.4f), .05f, teal);
            var sensor = plates[7].transform;
            RoundedBody("Scoring Sensor Board", sensor, new Vector3(0, 1.58f, 3.19f), new Vector3(1.98f, 2.5f, .12f), .035f, circuit);
            for (int i = 0; i < 5; i++) RoundedBody("Scoring Contact", sensor, new Vector3(0, .62f + .43f * i, 3.11f), new Vector3(.43f, .17f, .04f), .02f, chrome);
            var mechanism = plates[8].transform;
            RoundedBody("Ball Return Chassis", mechanism, new Vector3(0, -.72f, -1.15f), new Vector3(1.60f, .18f, 4.2f), .04f, chrome);
            RoundedBody("Ball Return Front Crossmember", mechanism, new Vector3(0, -.72f, -3.26f), new Vector3(1.6f, .44f, .12f), .025f, chrome);
            foreach (float x in new[] { -.36f, .36f }) RoundedBody("Return Channel", mechanism, new Vector3(x, -.56f, -1.10f), new Vector3(.06f, .18f, 3.8f), .02f, dark);
            for (int i = 0; i < 3; i++) Shape("Wooden Ball", PrimitiveType.Sphere, mechanism, new Vector3(0, -.42f, -2.80f + .38f * i), Vector3.one * .30f, oak);
            RoundedBody("Rear Service Panel", plates[9].transform, new Vector3(0, 1.45f, 3.46f), new Vector3(2.42f, 3.2f, .18f), .07f, oak);
            var frame = plates[10].transform;
            RoundedBody("Underside Cabinet Floor", frame, new Vector3(0, -1.0f, -.1f), new Vector3(2.44f, .22f, 7.2f), .06f, oak);
            foreach (float x in new[] { -1.14f, 1.14f })
            {
                RoundedBody("Lower Cabinet Side", frame, new Vector3(x, -.62f, -.1f), new Vector3(.17f, .62f, 7.0f), .04f, red);
                RoundedBody("Scoring Cabinet Upright", frame, new Vector3(x, .95f, 3.25f), new Vector3(.17f, 3.8f, .19f), .035f, oak);
                foreach (float z in new[] { -2.8f, 2.6f })
                { RoundedBody("Tapered Cabinet Foot", frame, new Vector3(x, -1.37f, z), new Vector3(.21f, .58f, .30f), .04f, dark); }
            }
            RoundedBody("Power Supply Case", plates[11].transform, new Vector3(0, -.63f, 2.32f), new Vector3(1.38f, .46f, 1.1f), .045f, dark);
            for (int i = 0; i < 6; i++) RoundedBody("Power Vent", plates[11].transform, new Vector3(-.42f + .17f * i, -.391f, 2.4f), new Vector3(.045f, .015f, .40f), .005f, chrome);
            // Use actual rendered meshes for blocking, rather than primitive bounds around rounded parts.
            foreach (var collider in toy.GetComponentsInChildren<Collider>())
            {
                var filter = collider.GetComponent<MeshFilter>(); if (filter == null) continue;
                collider.enabled = false; collider.gameObject.AddComponent<MeshCollider>().sharedMesh = filter.sharedMesh;
            }
            screws = new List<Radio3DScrew>(); var colors = new Material[5];
            for (int c = 0; c < 5; c++) colors[c] = Material(TrayColor((ScrewColorId)c));
            var rimMesh = CreateSodaContrastRim(); modelMeshes.Add(rimMesh);
            for (int f = 0; f < plates.Length; f++)
            {
                var group = new Radio3DScrew[recipe.Counts[f]];
                for (int n = 0; n < group.Length; n++)
                {
                    Vector3 normal; var pos = SkeeSocket(f, n, out normal);
                    pos = SeatOnPart(toy, plates[f], pos, normal);
                    var color = (ScrewColorId)recipe.Colors[f][n];
                    var screw = Screw(recipe.Names[f] + " " + n, toy, pos, normal, colors[(int)color], dark);
                    var rim = new GameObject("Contrast Rim", typeof(MeshFilter), typeof(MeshRenderer)); rim.transform.SetParent(screw.transform, false); rim.transform.localPosition = -Vector3.up * .013f;
                    rim.GetComponent<MeshFilter>().sharedMesh = rimMesh; rim.GetComponent<MeshRenderer>().sharedMaterial = cream;
                    screw.Initialize(color); group[n] = screw; screws.Add(screw);
                }
                plates[f].Configure(group, f == 1 || f == 6 || f == 8 || f == 11 ? Vector3.up : f == 9 ? Vector3.forward : f == 10 ? Vector3.down : Vector3.back);
            }
            foreach (var part in plates) part.RefreshObstructions();
            toy.localScale = Vector3.one * .73f;
            toy.localRotation = Quaternion.Euler(-33, -24, 0);
        }
        private static Vector3 SkeeSocket(int f, int n, out Vector3 normal)
        {
            normal = Vector3.back;
            if (f == 0) return new Vector3(new[] { -.93f, -.55f, .95f }[n % 3], new[] { -.20f, -.55f, -.90f }[n / 3] + (n % 2 == 0 ? .015f : -.01f), -3.8f);
            if (f == 1) { normal = Vector3.up; return new Vector3(n % 2 == 0 ? -1.055f : 1.055f, 0, -3.34f + n / 2 * .52f + (n % 2 == 0 ? .03f : -.04f)); }
            if (f == 2 || f == 3) { normal = n < 9 ? (f == 2 ? Vector3.left : Vector3.right) : Vector3.up; return new Vector3(f == 2 ? -1.13f : 1.13f, n < 9 ? -.04f + (n % 2 == 0 ? .02f : -.02f) : .23f, n < 9 ? -3.4f + n * .58f : -2.8f + (n - 9) * 1.7f); }
            if (f == 4) return new Vector3(n < 12 ? (n % 2 == 0 ? -1.13f : 1.13f) : new[] { -.65f, .04f, .66f }[n - 12], n < 12 ? .40f + n / 2 * .46f : .25f, 2.87f);
            if (f == 5) { if (n < 3) return new Vector3(new[] { -1.10f, 0f, 1.10f }[n], 3.31f, 2.72f); normal = n < 6 ? Vector3.left : Vector3.right; return new Vector3(n < 6 ? -1.39f : 1.39f, .54f + n % 3 * 1.1f, 3.03f); }
            if (f == 6) { normal = Vector3.up; return new Vector3(n % 2 == 0 ? -.74f : .74f, -.35f, -3.05f + n / 2 * .72f + (n % 2 == 0 ? .02f : -.03f)); }
            if (f == 7) return new Vector3(new[] { -.82f, .03f, .83f }[n % 3], .55f + n / 3 * 1.03f + (n % 3 == 1 ? .025f : 0), 3.10f);
            if (f == 8) { if(n < 3) return new Vector3(new[]{-.60f,.02f,.61f}[n], -.74f, -3.32f); normal = Vector3.up; return new Vector3(n % 2 == 0 ? -.63f : .63f, -.60f, -2.9f + n * .44f); }
            if (f == 9) { normal = Vector3.forward; return new Vector3(new[] { -.94f, .02f, .95f }[n % 3], new[] { .18f, 1.44f, 2.79f }[n / 3] + (n % 3 == 1 ? .025f : 0), 3.56f); }
            if (f == 10) { normal = n < 8 ? Vector3.down : n < 10 ? Vector3.left : Vector3.right; return new Vector3(n < 8 ? (n % 2 == 0 ? -.89f : .89f) : n < 10 ? -1.23f : 1.23f, n < 8 ? -1.12f : -.64f, n < 8 ? -3.10f + n / 2 * 1.95f : n % 2 == 0 ? -1.9f : 1.1f); }
            normal = Vector3.up; return new Vector3(new[] { -.53f, .02f, .54f }[n % 3], -.38f, n < 3 ? 1.91f : 2.74f);
        }
        private void SkeeText(string value, Transform parent, Vector3 position, float size, Color color)
        { ArcadeText(value, parent, position, Quaternion.identity, size, color); }
        private void SkeeLaunchRamp(Transform parent, Material material)
        {
            const int segments = 32; var vertices = new List<Vector3>(); var triangles = new List<int>();
            for (int i = 0; i <= segments; i++)
            {
                float t = i / (float)segments, y = .015f + .52f * t * t, z = 1.14f + .80f * t;
                vertices.AddRange(new[] { new Vector3(-1, y, z), new Vector3(1, y, z), new Vector3(-1, -.14f, z), new Vector3(1, -.14f, z) });
                if (i == segments) continue; int k = i * 4;
                triangles.AddRange(new[] { k, k + 4, k + 1, k + 1, k + 4, k + 5, k + 2, k + 3, k + 6, k + 3, k + 7, k + 6,
                    k, k + 2, k + 4, k + 2, k + 6, k + 4, k + 1, k + 5, k + 3, k + 3, k + 5, k + 7 });
            }
            triangles.AddRange(new[] { 0, 1, 2, 1, 3, 2, segments * 4, segments * 4 + 2, segments * 4 + 1, segments * 4 + 1, segments * 4 + 2, segments * 4 + 3 });
            var mesh = new Mesh { name = "Continuous Curved Skee-Ball Ramp" }; mesh.SetVertices(vertices); mesh.SetTriangles(triangles, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds(); modelMeshes.Add(mesh);
            var ramp = new GameObject("Curved Launch Ramp", typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider)); ramp.transform.SetParent(parent, false);
            ramp.GetComponent<MeshFilter>().sharedMesh = mesh; ramp.GetComponent<MeshRenderer>().sharedMaterial = material; ramp.GetComponent<MeshCollider>().sharedMesh = mesh;
        }
        private void SkeeRing(Transform parent, Vector3 center, float radius, float tube, Material material)
        {
            const int segments = 80, sides = 8; var vertices = new List<Vector3>(); var triangles = new List<int>();
            for (int i = 0; i <= segments; i++) for (int j = 0; j <= sides; j++)
            {
                float a = i * Mathf.PI * 2 / segments, b = j * Mathf.PI * 2 / sides;
                vertices.Add(new Vector3(Mathf.Cos(a) * (radius + tube * Mathf.Cos(b)), Mathf.Sin(a) * (radius + tube * Mathf.Cos(b)), tube * Mathf.Sin(b)));
                if (i == segments || j == sides) continue; int k = i * (sides + 1) + j;
                triangles.AddRange(new[] { k, k + sides + 1, k + 1, k + 1, k + sides + 1, k + sides + 2 });
            }
            var mesh = new Mesh { name = "Open Scoring Ring" }; mesh.SetVertices(vertices); mesh.SetTriangles(triangles, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds(); modelMeshes.Add(mesh);
            var obj = new GameObject("Scoring Ring", typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider)); obj.transform.SetParent(parent, false); obj.transform.localPosition = center;
            obj.GetComponent<MeshFilter>().sharedMesh = mesh; obj.GetComponent<MeshRenderer>().sharedMaterial = material; obj.GetComponent<MeshCollider>().sharedMesh = mesh;
        }
    }
}
