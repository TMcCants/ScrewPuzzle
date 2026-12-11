using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public partial class Radio3DPrototypeBootstrap
    {
        protected void BuildAirHockey(out Transform toy, out List<Radio3DScrew> screws, out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Vintage-Arcade-Background", "Vintage Arcade Background");
            toy = new GameObject("Rotating Air Hockey Table").transform;
            var recipe = new WorkshopAirHockeyRecipe(); plates = new Radio3DPlate[recipe.Names.Length];
            for (int f = 0; f < plates.Length; f++)
            { plates[f] = new GameObject(recipe.Names[f] + " Assembly").AddComponent<Radio3DPlate>(); plates[f].transform.SetParent(toy, false); }
            var navy = ArcadeFinish(new Color(.035f, .085f, .18f), .2f, .52f);
            var coral = ArcadeFinish(new Color(.93f, .24f, .095f), .1f, .5f);
            var ice = ArcadeFinish(new Color(.92f, .98f, 1f), .07f, .64f);
            var blue = Material(new Color(.025f, .42f, .78f)); var red = Material(new Color(.83f, .08f, .12f));
            var chrome = ArcadeFinish(new Color(.73f, .82f, .88f), .75f, .7f);
            var dark = Material(new Color(.025f, .035f, .055f)); var cream = Material(new Color(1f, .96f, .83f));
            for (int end = 0; end < 2; end++)
            {
                var owner = plates[end].transform; float z = end == 0 ? -3.55f : 3.55f;
                RoundedBody("Navy Goal Apron", owner, new Vector3(0, -.28f, z), new Vector3(3.8f, 1.1f, .20f), .07f, navy);
                foreach (float x in new[] { -1.32f, 1.32f }) RoundedBody("Goal Side Post", owner, new Vector3(x, .28f, z), new Vector3(1.05f, .48f, .22f), .045f, coral);
                RoundedBody("Goal Crossbar", owner, new Vector3(0, .58f, z), new Vector3(3.8f, .12f, .27f), .04f, chrome);
                RoundedBody("Goal Recess Floor", owner, new Vector3(0, .275f, z), new Vector3(1.55f, .025f, .30f), .008f, dark);
                float outside = end == 0 ? -.11f : .11f;
                ArcadeText(end == 0 ? "AIR HOCKEY" : "ARCADE", owner, new Vector3(0, -.24f, z + outside), end == 0 ? Quaternion.identity : Quaternion.Euler(0, 180, 0), .075f, ice.color);
            }
            var score = plates[1].transform;
            foreach (float x in new[] { -.51f, .51f }) RoundedBody("Score Display Support", score, new Vector3(x, .79f, 3.55f), new Vector3(.12f, .50f, .16f), .025f, chrome);
            RoundedBody("Electronic Score Display", score, new Vector3(0, 1.03f, 3.55f), new Vector3(1.43f, .39f, .35f), .075f, navy);
            RoundedBody("Score Display Glass", score, new Vector3(0, 1.03f, 3.36f), new Vector3(1.23f, .25f, .025f), .025f, dark);
            ArcadeText("0   :   0", score, new Vector3(0, 1.03f, 3.335f), Quaternion.identity, .095f, new Color(1f, .65f, .20f));
            for (int side = 0; side < 2; side++)
            {
                var rail = plates[2 + side].transform; float x = side == 0 ? -1.67f : 1.67f;
                RoundedBody("Coral Rebound Rail", rail, new Vector3(x, .34f, 0), new Vector3(.25f, .42f, 6.90f), .055f, coral);
                RoundedBody("Polished Rail Cap", rail, new Vector3(x, .56f, 0), new Vector3(.26f, .055f, 6.88f), .02f, chrome);
            }
            var surface = plates[4].transform;
            RoundedBody("White Air Hockey Field", surface, new Vector3(0, .22f, 0), new Vector3(3.3f, .16f, 6.8f), .055f, ice);
            HockeyPaint(surface, "Blue Center Line", new Vector3(0, .303f, 0), new Vector3(2.98f, .003f, .035f), blue);
            HockeyCircle(surface, Vector3.up * .306f, .65f, .025f, blue);
            foreach (float z in new[] { -2.56f, 2.56f })
            { HockeyPaint(surface, "Red Goal Line", new Vector3(0, .303f, z), new Vector3(2.98f, .003f, .025f), red); HockeyCircle(surface, new Vector3(0, .306f, z), .52f, .022f, red); }
            HockeyPerforations(surface, dark);
            foreach (float sign in new[] { -1f, 1f })
            {
                var material = sign < 0 ? red : blue; var p = new Vector3(sign * .57f, .36f, sign * 1.57f);
                Shape("Striker Foot", PrimitiveType.Cylinder, surface, p, new Vector3(.48f, .055f, .48f), material);
                Shape("Striker Handle", PrimitiveType.Cylinder, surface, p + Vector3.up * .13f, new Vector3(.18f, .13f, .18f), material);
                Shape("Striker Grip", PrimitiveType.Sphere, surface, p + Vector3.up * .24f, new Vector3(.23f, .12f, .23f), material);
            }
            Shape("Black Hockey Puck", PrimitiveType.Cylinder, surface, new Vector3(.37f, .35f, -.42f), new Vector3(.30f, .037f, .30f), dark);
            for (int end = 0; end < 2; end++)
            {
                var owner = plates[5 + end].transform; float sign = end == 0 ? -1f : 1f;
                RoundedBody("Puck Return Chassis", owner, new Vector3(0, -.35f, sign * 2.30f), new Vector3(2.15f, .17f, 1.90f), .04f, chrome);
                RoundedBody("Puck Return Front Cap", owner, new Vector3(0, -.45f, sign * 3.23f), new Vector3(2.15f, .66f, .12f), .035f, navy);
                foreach (float x in new[] { -.30f, .30f }) RoundedBody("Puck Return Channel", owner, new Vector3(x, -.20f, sign * 2.30f), new Vector3(.06f, .15f, 1.55f), .015f, dark);
                Shape("Return Roller", PrimitiveType.Cylinder, owner, new Vector3(0, -.21f, sign * 2.5f), new Vector3(.32f, .035f, .32f), coral);
            }
            var blower = plates[7].transform;
            RoundedBody("Blower Mounting Plate", blower, new Vector3(0, -.60f, 0), new Vector3(1.90f, .22f, 2.80f), .045f, chrome);
            Shape("Blower Housing", PrimitiveType.Cylinder, blower, new Vector3(0, -.45f, 0), new Vector3(1.04f, .13f, 1.04f), navy);
            Shape("Blower Hub", PrimitiveType.Cylinder, blower, new Vector3(0, -.29f, 0), new Vector3(.24f, .06f, .24f), chrome);
            for (int i = 0; i < 8; i++)
            { float a = i * Mathf.PI / 4; var blade = RoundedBody("Blower Fan Blade", blower, new Vector3(Mathf.Sin(a) * .28f, -.29f, Mathf.Cos(a) * .28f), new Vector3(.13f, .04f, .37f), .025f, dark); blade.localRotation = Quaternion.Euler(0, i * 45 + 25, 0); }
            RoundedBody("Air Chamber Lid", plates[8].transform, new Vector3(0, -.07f, 0), new Vector3(3.10f, .18f, 6.25f), .045f, navy);
            var power = plates[9].transform;
            RoundedBody("Power Supply Case", power, new Vector3(-1.05f, -.58f, 1.0f), new Vector3(.60f, .36f, 1.65f), .035f, dark);
            for (int i = 0; i < 6; i++) RoundedBody("Power Supply Vent", power, new Vector3(-1.358f, -.57f, .48f + .20f * i), new Vector3(.01f, .13f, .04f), .003f, chrome);
            var bottom = plates[10].transform;
            RoundedBody("Service Floor", bottom, new Vector3(0, -1.0f, 0), new Vector3(3.60f, .22f, 7.20f), .055f, navy);
            foreach (float x in new[] { -1.40f, 1.40f }) foreach (float z in new[] { -2.50f, 2.50f })
            {
                RoundedBody("Chrome Table Leg", bottom, new Vector3(x, -1.56f, z), new Vector3(.36f, 1.30f, .36f), .045f, chrome);
                RoundedBody("Rubber Leveling Foot", bottom, new Vector3(x, -2.23f, z), new Vector3(.47f, .14f, .47f), .04f, dark);
            }
            var shell = plates[11].transform;
            foreach (float sign in new[] { -1f, 1f })
            {
                RoundedBody("Navy Cabinet Side", shell, new Vector3(sign * 1.78f, -.40f, 0), new Vector3(.22f, .96f, 6.80f), .05f, navy);
                HockeyPaint(shell, "Coral Side Stripe", new Vector3(sign * 1.895f, -.67f, 0), new Vector3(.01f, .06f, 6.3f), coral);
                ArcadeText("ARCADE", shell, new Vector3(sign * 1.90f, -.55f, 0), Quaternion.FromToRotation(Vector3.back, Vector3.right * sign), .085f, ice.color);
            }
            foreach (var collider in toy.GetComponentsInChildren<Collider>())
            { if (!collider.enabled) continue; var filter = collider.GetComponent<MeshFilter>(); if (filter == null) continue; collider.enabled = false; collider.gameObject.AddComponent<MeshCollider>().sharedMesh = filter.sharedMesh; }
            screws = new List<Radio3DScrew>(); var colors = new Material[5];
            for (int c = 0; c < 5; c++) colors[c] = Material(TrayColor((ScrewColorId)c));
            var rimMesh = CreateSodaContrastRim(); modelMeshes.Add(rimMesh);
            for (int f = 0; f < plates.Length; f++)
            {
                var group = new Radio3DScrew[recipe.Counts[f]];
                for (int n = 0; n < group.Length; n++)
                {
                    Vector3 normal; var pos = HockeySocket(f, n, out normal); pos = SeatOnPart(toy, plates[f], pos, normal);
                    var color = (ScrewColorId)recipe.Colors[f][n]; var screw = Screw(recipe.Names[f] + " " + n, toy, pos, normal, colors[(int)color], dark);
                    foreach (bool shadow in new[] { true, false })
                    {
                        var rim = new GameObject(shadow ? "Contrast Shadow" : "Contrast Rim", typeof(MeshFilter), typeof(MeshRenderer)); rim.transform.SetParent(screw.transform, false); rim.transform.localPosition = -Vector3.up * (shadow ? .016f : .013f); rim.transform.localScale = Vector3.one * (shadow ? 1.17f : 1f);
                        rim.GetComponent<MeshFilter>().sharedMesh = rimMesh; rim.GetComponent<MeshRenderer>().sharedMaterial = shadow ? dark : cream;
                    }
                    screw.Initialize(color); group[n] = screw; screws.Add(screw);
                }
                plates[f].Configure(group, f == 0 ? Vector3.back : f == 1 ? Vector3.forward : f == 10 ? Vector3.down : Vector3.up);
            }
            foreach (var part in plates) part.RefreshObstructions();
            toy.localScale = Vector3.one * .76f; toy.localRotation = Quaternion.Euler(-37, -26, 0);
        }
        private static Vector3 HockeySocket(int f, int n, out Vector3 normal)
        {
            normal = Vector3.up;
            if (f <= 1) { normal = f == 0 ? Vector3.back : Vector3.forward; return new Vector3(new[] { -1.48f, -.98f, 1.48f }[n % 3], new[] { -.03f, -.38f, -.73f }[n / 3] + (n % 3 == 1 ? .015f : 0), f == 0 ? -3.65f : 3.65f); }
            if (f == 2 || f == 3) { normal = n < 9 ? (f == 2 ? Vector3.left : Vector3.right) : Vector3.up; return new Vector3(f == 2 ? -1.67f : 1.67f, n < 9 ? .35f + (n % 2 == 0 ? .015f : -.015f) : .59f, n < 9 ? -3.15f + n * .78f : -2.40f + (n - 9) * 2.40f); }
            if (f == 4) return new Vector3(n % 2 == 0 ? -1.585f : 1.585f, .30f, -3.15f + n / 2 * .57f + (n % 2 == 0 ? .015f : -.015f));
            if (f == 5 || f == 6) { float sign = f == 5 ? -1 : 1; if (n < 3) { normal = Vector3.forward * sign; return new Vector3(new[] { -.78f, .02f, .79f }[n], -.47f, sign * 3.30f); } return new Vector3(n % 2 == 0 ? -.78f : .78f, -.25f, sign * (1.62f + (n - 3) / 2 * .52f)); }
            if (f == 7) return new Vector3(n % 2 == 0 ? -.77f : .77f, -.47f, -1.18f + n / 2 * .46f + (n % 2 == 0 ? .02f : -.015f));
            if (f == 8) return new Vector3(n % 2 == 0 ? -1.37f : 1.37f, .02f, -2.82f + n / 2 * 1.12f + (n % 2 == 0 ? .015f : -.015f));
            if (f == 9) { normal = n < 3 ? Vector3.left : n < 6 ? Vector3.up : Vector3.down; return new Vector3(n < 3 ? -1.36f : -1.05f, n < 3 ? -.58f : n < 6 ? -.39f : -.77f, new[] { .35f, 1.0f, 1.65f }[n % 3]); }
            if (f == 10) { normal = Vector3.down; if (n < 8) return new Vector3(n % 2 == 0 ? -1.32f : 1.32f, -1.12f, new[] { -2.98f, -.95f, .98f, 2.98f }[n / 2]); return new Vector3(n % 2 == 0 ? -1.4f : 1.4f, -2.31f, n < 10 ? -2.5f : 2.5f); }
            normal = n < 4 ? Vector3.left : n < 8 ? Vector3.right : Vector3.back;
            return n < 8 ? new Vector3(n < 4 ? -1.90f : 1.90f, -.20f + (n % 2 == 0 ? .025f : -.015f), new[] { -2.75f, -.93f, .95f, 2.75f }[n % 4]) : new Vector3(1.78f, -.39f, -3.4f);
        }
        private void HockeyPaint(Transform owner, string name, Vector3 pos, Vector3 size, Material material)
        { var paint = RoundedBody(name, owner, pos, size, .001f, material); foreach (var collider in paint.GetComponents<Collider>()) collider.enabled = false; }
        private void HockeyCircle(Transform owner, Vector3 pos, float radius, float width, Material material)
        {
            var vertices = new List<Vector3>(); var triangles = new List<int>();
            for (int n = 0; n <= 96; n++)
            { float a = n * Mathf.PI * 2 / 96; foreach (float r in new[] { radius - width, radius + width }) vertices.Add(new Vector3(Mathf.Sin(a) * r, 0, Mathf.Cos(a) * r)); if (n < 96) { int k = n * 2; triangles.AddRange(new[] { k, k + 1, k + 2, k + 1, k + 3, k + 2 }); } }
            var mesh = new Mesh { name = "Painted Hockey Circle" }; mesh.SetVertices(vertices); mesh.SetTriangles(triangles, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds(); modelMeshes.Add(mesh);
            var obj = new GameObject("Painted Hockey Circle", typeof(MeshFilter), typeof(MeshRenderer)); obj.transform.SetParent(owner, false); obj.transform.localPosition = pos; obj.GetComponent<MeshFilter>().sharedMesh = mesh; obj.GetComponent<MeshRenderer>().sharedMaterial = material;
        }
        private void HockeyPerforations(Transform owner, Material material)
        {
            var vertices = new List<Vector3>(); var triangles = new List<int>();
            for (int x = 0; x < 15; x++) for (int z = 0; z < 29; z++)
            {
                int k = vertices.Count; var p = new Vector3(-1.35f + x * .192f, .304f, -3.02f + z * .215f); vertices.Add(p);
                for (int j = 0; j <= 6; j++) { float a = j * Mathf.PI / 3; vertices.Add(p + new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)) * .012f); if (j < 6) triangles.AddRange(new[] { k, k + j + 1, k + j + 2 }); }
            }
            var mesh = new Mesh { name = "Air Holes Paint" }; mesh.SetVertices(vertices); mesh.SetTriangles(triangles, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds(); modelMeshes.Add(mesh);
            var obj = new GameObject("Air Holes", typeof(MeshFilter), typeof(MeshRenderer)); obj.transform.SetParent(owner, false); obj.GetComponent<MeshFilter>().sharedMesh = mesh; obj.GetComponent<MeshRenderer>().sharedMaterial = material;
        }
    }
}
