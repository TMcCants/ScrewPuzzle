using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public partial class Radio3DPrototypeBootstrap
    {
        protected void BuildBasketball(out Transform toy, out List<Radio3DScrew> screws, out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Vintage-Arcade-Background", "Vintage Arcade Background");
            toy = new GameObject("Rotating Tabletop Basketball").transform;
            var r = new WorkshopBasketballRecipe(); plates = new Radio3DPlate[r.Names.Length];
            for (int f = 0; f < plates.Length; f++) { plates[f] = new GameObject(r.Names[f] + " Assembly").AddComponent<Radio3DPlate>(); plates[f].transform.SetParent(toy, false); }
            var blue = ArcadeFinish(new Color(.055f, .19f, .58f), .17f, .52f);
            var wood = ArcadeFinish(new Color(.78f, .47f, .19f), .02f, .45f);
            var walnut = ArcadeFinish(new Color(.26f, .12f, .055f), .02f, .35f);
            var ivory = Material(new Color(1f, .96f, .85f)); var orange = ArcadeFinish(new Color(.96f, .29f, .045f), .1f, .43f);
            var dark = Material(new Color(.025f, .035f, .065f)); var chrome = ArcadeFinish(new Color(.73f, .82f, .88f), .7f, .7f);
            var glass = Material(new Color(.72f, .91f, 1)); glass.shader = Resources.Load<Shader>("Art/Workshop/ClawGlass");
            var launcher = plates[0].transform;
            RoundedBody("Blue Launcher Apron", launcher, new Vector3(0, -.47f, -3.42f), new Vector3(3.24f, .98f, .23f), .065f, blue);
            RoundedBody("Launcher Upper Lip", launcher, new Vector3(0, .055f, -3.41f), new Vector3(3.29f, .11f, .40f), .035f, chrome);
            Shape("Plunger Stem", PrimitiveType.Cylinder, launcher, new Vector3(0, -.35f, -3.69f), new Vector3(.13f, .18f, .13f), chrome).localRotation = Quaternion.Euler(90, 0, 0);
            Shape("Plunger Grip", PrimitiveType.Sphere, launcher, new Vector3(0, -.35f, -3.91f), new Vector3(.43f, .26f, .20f), orange);
            ArcadeText("HOOPS", launcher, new Vector3(0, -.79f, -3.55f), Quaternion.identity, .07f, ivory.color);
            for (int side = 0; side < 2; side++)
            {
                var owner = plates[side + 1].transform; float x = side == 0 ? -1.43f : 1.43f;
                RoundedBody("Walnut Court Side Rail", owner, new Vector3(x, .12f, -.10f), new Vector3(.24f, .48f, 6.40f), .05f, walnut);
                RoundedBody("Chrome Rebound Edge", owner, new Vector3(x, .38f, -.10f), new Vector3(.25f, .06f, 6.42f), .02f, chrome);
                // Low transparent guards are actual sides of the ball court, not extra cages.
                RoundedBody("Clear Court Guard", owner, new Vector3(x, .80f, .80f), new Vector3(.025f, .78f, 4.55f), .007f, glass);
                RoundedBody("Upper Guard Trim", owner, new Vector3(x, 1.21f, .80f), new Vector3(.18f, .09f, 4.58f), .018f, blue);
                foreach (float z in new[] { -1.45f, 3.03f }) RoundedBody("Guard End Support", owner, new Vector3(x, .80f, z), new Vector3(.09f, .86f, .09f), .02f, chrome);
            }
            var court = plates[3].transform;
            RoundedBody("Hardwood Court Deck", court, new Vector3(0, -.04f, -.10f), new Vector3(2.92f, .20f, 6.35f), .055f, wood);
            for (int i = 0; i < 7; i++) HockeyPaint(court, "Wood Plank Seam", new Vector3(-1.17f + i * .39f, .063f, -.1f), new Vector3(.009f, .002f, 6.1f), walnut);
            HockeyCircle(court, new Vector3(0, .068f, -.60f), .65f, .022f, ivory);
            HockeyPaint(court, "Midcourt Line", new Vector3(0, .067f, -.60f), new Vector3(2.58f, .003f, .028f), ivory);
            foreach (float x in new[] { -.66f, .66f }) HockeyPaint(court, "Free Throw Lane", new Vector3(x, .067f, 1.64f), new Vector3(.026f, .003f, 2.02f), ivory);
            HockeyPaint(court, "Free Throw Line", new Vector3(0, .067f, .63f), new Vector3(1.35f, .003f, .028f), ivory);
            HockeyCircle(court, new Vector3(0, .069f, .64f), .65f, .022f, ivory);
            var board = plates[4].transform;
            RoundedBody("Ivory Backboard", board, new Vector3(0, 1.55f, 3.02f), new Vector3(2.72f, 2.10f, .17f), .075f, ivory);
            foreach (float x in new[] { -.55f, .55f }) RoundedBody("Backboard Target Side", board, new Vector3(x, 1.35f, 2.925f), new Vector3(.035f, .63f, .014f), .005f, blue);
            foreach (float y in new[] { 1.04f, 1.66f }) RoundedBody("Backboard Target Edge", board, new Vector3(0, y, 2.925f), new Vector3(1.12f, .035f, .014f), .005f, blue);
            var hoop = plates[5].transform;
            RoundedBody("Hoop Mounting Plate", hoop, new Vector3(0, .93f, 2.79f), new Vector3(1.02f, .49f, .14f), .035f, orange);
            RoundedBody("Hoop Support Arm", hoop, new Vector3(0, .93f, 2.45f), new Vector3(.15f, .12f, .62f), .025f, chrome);
            BasketballRing(hoop, new Vector3(0, .94f, 2.08f), .49f, .045f, orange);
            for (int i = 0; i < 12; i++)
            {
                float a = i * Mathf.PI / 6, b = (i + 1) * Mathf.PI / 6;
                var top = new Vector3(Mathf.Sin(a) * .47f, .91f, 2.08f + Mathf.Cos(a) * .47f);
                var bottom = new Vector3(Mathf.Sin(b) * .28f, .34f, 2.08f + Mathf.Cos(b) * .28f);
                BasketballRod(hoop, "White Net Cord", top, bottom, .018f, ivory);
                BasketballRod(hoop, "Crossed Net Cord", new Vector3(Mathf.Sin(b) * .47f, .91f, 2.08f + Mathf.Cos(b) * .47f), new Vector3(Mathf.Sin(a) * .28f, .34f, 2.08f + Mathf.Cos(a) * .28f), .018f, ivory);
            }
            var returns = plates[6].transform;
            RoundedBody("Ball Return Chassis", returns, new Vector3(0, -.47f, -.18f), new Vector3(2.32f, .18f, 5.85f), .045f, chrome);
            RoundedBody("Return Front Crosspiece", returns, new Vector3(0, -.45f, -3.10f), new Vector3(2.30f, .60f, .12f), .03f, blue);
            foreach (float x in new[] { -.42f, .42f }) RoundedBody("Ball Return Channel", returns, new Vector3(x, -.29f, -.17f), new Vector3(.08f, .19f, 5.45f), .025f, dark);
            for (int i = 0; i < 3; i++) BasketballBall(court, new Vector3(-.49f + i * .49f, .28f, -2.39f), .21f, orange, dark);
            var sensor = plates[7].transform;
            RoundedBody("Scoring Sensor Board", sensor, new Vector3(0, 1.49f, 3.23f), new Vector3(2.25f, 1.74f, .13f), .03f, Material(new Color(.055f, .31f, .20f)));
            RoundedBody("Scoring Chip", sensor, new Vector3(.48f, 1.5f, 3.145f), new Vector3(.55f, .34f, .04f), .025f, dark);
            var spring = plates[8].transform;
            RoundedBody("Spring Drive Bed", spring, new Vector3(0, -.72f, -1.5f), new Vector3(1.70f, .17f, 2.42f), .045f, chrome);
            RoundedBody("Launcher Push Rod", spring, new Vector3(0, -.56f, -1.52f), new Vector3(.10f, .10f, 2.20f), .025f, dark);
            for (int i = 0; i < 10; i++) BasketballRing(spring, new Vector3(0, -.56f, -2.3f + i * .16f), .14f, .022f, chrome, true);
            RoundedBody("Blue Rear Service Panel", plates[9].transform, new Vector3(0, 1.15f, 3.48f), new Vector3(2.86f, 2.90f, .17f), .065f, blue);
            var power = plates[10].transform;
            RoundedBody("Power Electronics Case", power, new Vector3(-.90f, -.67f, 1.38f), new Vector3(.72f, .35f, 1.38f), .03f, dark);
            var frame = plates[11].transform;
            RoundedBody("Cabinet Service Floor", frame, new Vector3(0, -1.02f, .04f), new Vector3(3.06f, .22f, 7.0f), .06f, blue);
            foreach (float x in new[] { -1.43f, 1.43f })
            {
                RoundedBody("Blue Cabinet Side", frame, new Vector3(x, -.57f, .02f), new Vector3(.21f, .80f, 6.9f), .045f, blue);
                RoundedBody("Backboard Upright", frame, new Vector3(x, .87f, 3.30f), new Vector3(.17f, 3.84f, .18f), .035f, walnut);
                foreach (float z in new[] { -2.65f, 2.70f }) RoundedBody("Rubber Table Foot", frame, new Vector3(x, -1.26f, z), new Vector3(.38f, .30f, .48f), .045f, dark);
            }
            var header = plates[12].transform;
            RoundedBody("Blue Score Header", header, new Vector3(0, 2.91f, 3.05f), new Vector3(3.05f, .53f, .74f), .075f, blue);
            RoundedBody("Score Display Window", header, new Vector3(0, 2.91f, 2.66f), new Vector3(1.37f, .30f, .035f), .025f, dark);
            ArcadeText("00 : 00", header, new Vector3(0, 2.91f, 2.63f), Quaternion.identity, .085f, new Color(1f, .65f, .2f));
            foreach (var collider in toy.GetComponentsInChildren<Collider>())
            { if (!collider.enabled) continue; var filter = collider.GetComponent<MeshFilter>(); if (filter == null) continue; collider.enabled = false; collider.gameObject.AddComponent<MeshCollider>().sharedMesh = filter.sharedMesh; }
            screws = new List<Radio3DScrew>(); var colors = new Material[5]; for (int c = 0; c < 5; c++) colors[c] = Material(TrayColor((ScrewColorId)c));
            var rimMesh = CreateSodaContrastRim(); modelMeshes.Add(rimMesh);
            for (int f = 0; f < plates.Length; f++)
            {
                var group = new Radio3DScrew[r.Counts[f]];
                for (int n = 0; n < group.Length; n++)
                {
                    Vector3 normal; var pos = BasketballSocket(f, n, out normal); pos = SeatOnPart(toy, plates[f], pos, normal);
                    var color = (ScrewColorId)r.Colors[f][n]; var screw = Screw(r.Names[f] + " " + n, toy, pos, normal, colors[(int)color], dark);
                    foreach (bool shadow in new[] { true, false })
                    { var rim = new GameObject(shadow ? "Contrast Shadow" : "Contrast Rim", typeof(MeshFilter), typeof(MeshRenderer)); rim.transform.SetParent(screw.transform, false); rim.transform.localPosition = -Vector3.up * (shadow ? .016f : .013f); rim.transform.localScale = Vector3.one * (shadow ? 1.17f : 1f); rim.GetComponent<MeshFilter>().sharedMesh = rimMesh; rim.GetComponent<MeshRenderer>().sharedMaterial = shadow ? dark : ivory; }
                    screw.Initialize(color); group[n] = screw; screws.Add(screw);
                }
                plates[f].Configure(group, f == 0 ? Vector3.back : f == 1 ? Vector3.left : f == 2 ? Vector3.right : f == 9 || f == 10 ? Vector3.forward : f == 11 ? Vector3.down : Vector3.up);
            }
            foreach (var part in plates) part.RefreshObstructions(); toy.localScale = Vector3.one * .76f; toy.localRotation = Quaternion.Euler(-28, -25, 0);
        }
        private static Vector3 BasketballSocket(int f, int n, out Vector3 normal)
        {
            normal = Vector3.up;
            if (f == 0) { normal = Vector3.back; return new Vector3(new[] { -1.29f, -.90f, 1.29f }[n % 3], new[] { -.15f, -.48f, -.81f }[n / 3] + (n % 3 == 1 ? .015f : 0), -3.55f); }
            if (f == 1 || f == 2) { normal = f == 1 ? Vector3.left : Vector3.right; if (n < 9) return new Vector3(f == 1 ? -1.43f : 1.43f, .14f + (n % 2 == 0 ? .02f : -.02f), -3.04f + n * .75f); normal = Vector3.up; return new Vector3(f == 1 ? -1.43f : 1.43f, .42f, -2.4f + (n - 9) * 2.4f); }
            if (f == 3) return new Vector3(n % 2 == 0 ? -1.37f : 1.37f, .07f, -2.98f + n / 2 * .70f + (n % 2 == 0 ? .02f : -.025f));
            if (f == 4) { normal = Vector3.back; return new Vector3(n < 8 ? (n % 2 == 0 ? -1.20f : 1.20f) : new[] { -.90f, -.30f, .32f, .91f }[n - 8], n < 8 ? new[] { .72f, 1.25f, 1.91f, 2.42f }[n / 2] : 2.43f, 2.92f); }
            if (f == 5) { normal = Vector3.back; return new Vector3(new[] { -.38f, .02f, .39f }[n], 1.08f, 2.71f); }
            if (f == 6) { if (n < 3) { normal = Vector3.back; return new Vector3(new[] { -.88f, .02f, .89f }[n], -.45f, -3.18f); } return new Vector3(n % 2 == 0 ? -.94f : .94f, -.37f, -2.7f + (n - 3) * .60f); }
            if (f == 7) { normal = Vector3.back; return new Vector3(new[] { -.95f, .02f, .96f }[n % 3], new[] { .78f, 1.53f, 2.19f }[n / 3], 3.15f); }
            if (f == 8) return new Vector3(n % 2 == 0 ? -.68f : .68f, -.62f, -2.49f + n / 2 * .39f + (n % 2 == 0 ? .015f : -.01f));
            if (f == 9) { normal = Vector3.forward; return new Vector3(new[] { -1.13f, .02f, 1.14f }[n % 3], new[] { -.02f, .76f, 1.56f, 2.39f }[n / 3] + (n % 3 == 1 ? .015f : 0), 3.58f); }
            if (f == 10) { normal = n < 3 ? Vector3.left : n < 6 ? Vector3.up : Vector3.down; return new Vector3(n < 3 ? -1.28f : -.90f, n < 3 ? -.67f : n < 6 ? -.48f : -.86f, new[] { .88f, 1.38f, 1.88f }[n % 3]); }
            if (f == 11) { normal = n < 15 ? Vector3.down : n < 18 ? Vector3.left : Vector3.right; return n < 15 ? new Vector3(new[] { -1.20f, -.59f, .02f, .61f, 1.20f }[n % 5], -1.14f, new[] { -2.99f, .02f, 2.99f }[n / 5]) : new Vector3(n < 18 ? -1.55f : 1.55f, -.56f, new[] { -2.21f, -.1f, 2.15f }[n % 3]); }
            if (n < 6) { normal = Vector3.back; return new Vector3(new[] { -1.28f, -.83f, .84f, 1.28f, -1.27f, 1.27f }[n], n < 4 ? 2.76f : 3.08f, 2.65f); }
            return new Vector3(new[] { -1.1f, .02f, 1.10f }[n - 6], 3.2f, 3.05f);
        }
        private void BasketballRing(Transform owner, Vector3 center, float radius, float tube, Material material, bool vertical = false)
        {
            const int segments = 64, sides = 8; var vertices = new List<Vector3>(); var triangles = new List<int>();
            for (int i = 0; i <= segments; i++) for (int j = 0; j <= sides; j++)
            { float a = i * Mathf.PI * 2 / segments, b = j * Mathf.PI * 2 / sides; var v = new Vector3(Mathf.Sin(a) * (radius + tube * Mathf.Cos(b)), tube * Mathf.Sin(b), Mathf.Cos(a) * (radius + tube * Mathf.Cos(b))); vertices.Add(vertical ? new Vector3(v.x, v.z, v.y) : v); if (i < segments && j < sides) { int k = i * (sides + 1) + j; triangles.AddRange(vertical ? new[] { k, k + 1, k + sides + 1, k + 1, k + sides + 2, k + sides + 1 } : new[] { k, k + sides + 1, k + 1, k + 1, k + sides + 1, k + sides + 2 }); } }
            var mesh = new Mesh { name = "Basketball Round Hardware" }; mesh.SetVertices(vertices); mesh.SetTriangles(triangles, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds(); modelMeshes.Add(mesh);
            var obj = new GameObject("Basketball Ring", typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider)); obj.transform.SetParent(owner, false); obj.transform.localPosition = center; obj.GetComponent<MeshFilter>().sharedMesh = mesh; obj.GetComponent<MeshRenderer>().sharedMaterial = material; obj.GetComponent<MeshCollider>().sharedMesh = mesh;
        }
        private void BasketballRod(Transform owner, string name, Vector3 a, Vector3 b, float width, Material material)
        { var rod = RoundedBody(name, owner, (a + b) * .5f, new Vector3(width, (b - a).magnitude, width), width * .30f, material); rod.localRotation = Quaternion.FromToRotation(Vector3.up, b - a); }
        private void BasketballBall(Transform owner, Vector3 center, float radius, Material orange, Material dark)
        {
            Shape("Textured Basketball", PrimitiveType.Sphere, owner, center, Vector3.one * radius * 2, orange);
            // Narrow dark seams identify the balls without adding screw-like details.
            BasketballRing(owner, center, radius + .001f, .008f, dark);
            BasketballRing(owner, center, radius + .001f, .008f, dark, true);
        }
    }
}
