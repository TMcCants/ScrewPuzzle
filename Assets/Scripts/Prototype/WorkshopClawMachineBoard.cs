using System.Collections.Generic;
using UnityEngine;

namespace ScrewPuzzle
{
    public partial class Radio3DPrototypeBootstrap
    {
        protected void BuildClawMachine(out Transform toy, out List<Radio3DScrew> screws, out Radio3DPlate[] plates)
        {
            Camera.main.gameObject.AddComponent<WorkshopAirportBackdrop>().Configure("Art/Workshop/Vintage-Arcade-Background", "Vintage Arcade Background");
            toy = new GameObject("Rotating Claw Prize Machine").transform;
            var recipe = new WorkshopClawMachineRecipe(); plates = new Radio3DPlate[recipe.Names.Length];
            for (int f = 0; f < plates.Length; f++)
            { plates[f] = new GameObject(recipe.Names[f] + " Assembly").AddComponent<Radio3DPlate>(); plates[f].transform.SetParent(toy, false); }
            var pink = ArcadeFinish(new Color(.68f, .055f, .26f), .15f, .55f);
            var cream = ArcadeFinish(new Color(1f, .94f, .77f), .05f, .45f);
            var mint = ArcadeFinish(new Color(.24f, .78f, .65f), .15f, .5f);
            var chrome = ArcadeFinish(new Color(.73f, .83f, .88f), .75f, .72f);
            var dark = Material(new Color(.045f, .035f, .075f));
            var lavender = Material(new Color(.63f, .46f, .80f)); var yellow = Material(new Color(1f, .74f, .23f));
            var glass = Material(new Color(.65f, .94f, 1)); glass.shader = Resources.Load<Shader>("Art/Workshop/ClawGlass");
            var console = plates[0].transform;
            RoundedBody("Raspberry Control Console", console, new Vector3(0, -.64f, -1.42f), new Vector3(3.10f, .40f, .65f), .07f, pink);
            RoundedBody("Control Fascia Inlay", console, new Vector3(0, -.64f, -1.755f), new Vector3(2.86f, .18f, .02f), .025f, cream);
            Shape("Joystick Base", PrimitiveType.Cylinder, console, new Vector3(-.61f, -.41f, -1.56f), new Vector3(.35f, .035f, .35f), chrome);
            Shape("Joystick Stem", PrimitiveType.Cylinder, console, new Vector3(-.61f, -.25f, -1.56f), new Vector3(.055f, .13f, .055f), chrome);
            Shape("Joystick Ball", PrimitiveType.Sphere, console, new Vector3(-.61f, -.11f, -1.56f), Vector3.one * .23f, mint);
            Shape("Grab Button Bezel", PrimitiveType.Cylinder, console, new Vector3(.64f, -.40f, -1.56f), new Vector3(.44f, .04f, .44f), chrome);
            Shape("Grab Button", PrimitiveType.Cylinder, console, new Vector3(.64f, -.34f, -1.56f), new Vector3(.33f, .05f, .33f), yellow);
            var front = plates[1].transform;
            foreach (float x in new[] { -1.50f, 1.50f }) RoundedBody("Front Window Upright", front, new Vector3(x, .72f, -1.35f), new Vector3(.16f, 3.10f, .18f), .035f, cream);
            foreach (float y in new[] { -.78f, 2.22f }) RoundedBody("Front Window Crosspiece", front, new Vector3(0, y, -1.35f), new Vector3(3.16f, .16f, .18f), .035f, cream);
            RoundedBody("Front Glass Pane", front, new Vector3(0, .72f, -1.34f), new Vector3(2.85f, 2.85f, .025f), .007f, glass);
            var gleam = RoundedBody("Front Glass Reflection", front, new Vector3(.82f, 1.1f, -1.365f), new Vector3(.018f, 1.20f, .003f), .001f, cream); gleam.localRotation = Quaternion.Euler(0, 0, -25); foreach (var c in gleam.GetComponents<Collider>()) c.enabled = false;
            for (int side = 0; side < 2; side++)
            {
                var owner = plates[2 + side].transform; float x = side == 0 ? -1.55f : 1.55f;
                foreach (float z in new[] { -1.28f, 1.28f }) RoundedBody("Side Window Upright", owner, new Vector3(x, .72f, z), new Vector3(.18f, 3.10f, .16f), .035f, pink);
                foreach (float y in new[] { -.78f, 2.22f }) RoundedBody("Side Window Crosspiece", owner, new Vector3(x, y, 0), new Vector3(.18f, .16f, 2.72f), .035f, pink);
                RoundedBody("Side Glass Pane", owner, new Vector3(x, .72f, 0), new Vector3(.025f, 2.85f, 2.40f), .007f, glass);
            }
            var marquee = plates[4].transform;
            RoundedBody("Prize Marquee Cabinet", marquee, new Vector3(0, 2.63f, 0), new Vector3(3.32f, .76f, 2.94f), .10f, pink);
            RoundedBody("Mint Marquee Crown", marquee, new Vector3(0, 3.02f, 0), new Vector3(3.40f, .12f, 3.0f), .045f, mint);
            ArcadeText("PRIZE TIME", marquee, new Vector3(0, 2.65f, -1.49f), Quaternion.identity, .125f, cream.color);
            var chute = plates[5].transform;
            foreach (float x in new[] { -.92f, .92f }) RoundedBody("Prize Hatch Side", chute, new Vector3(x, -1.49f, -1.42f), new Vector3(.18f, .82f, .20f), .035f, mint);
            foreach (float y in new[] { -1.87f, -1.10f }) RoundedBody("Prize Hatch Crosspiece", chute, new Vector3(0, y, -1.42f), new Vector3(1.98f, .16f, .20f), .035f, mint);
            var flap = RoundedBody("Smoked Prize Flap", chute, new Vector3(0, -1.48f, -1.54f), new Vector3(1.66f, .60f, .045f), .025f, dark); flap.localRotation = Quaternion.Euler(-8, 0, 0);
            ArcadeText("PRIZES", chute, new Vector3(0, -1.48f, -1.58f), Quaternion.identity, .10f, cream.color);
            RoundedBody("Upper Prize Chute Guide", chute, new Vector3(0, -.68f, -1.48f), new Vector3(1.80f, .20f, .30f), .03f, chrome);
            RoundedBody("Prize Funnel Floor", chute, new Vector3(0, -.76f, -.2f), new Vector3(1.70f, .12f, 1.80f), .035f, chrome);
            foreach (float x in new[] { -.78f, .78f }) RoundedBody("Prize Chute Sidewall", chute, new Vector3(x, -.91f, -.75f), new Vector3(.10f, .47f, 1.12f), .025f, chrome);
            var gantry = plates[6].transform;
            foreach (float z in new[] { -.72f, .72f }) RoundedBody("Chrome Gantry Cross Rail", gantry, new Vector3(0, 1.90f, z), new Vector3(2.62f, .16f, .15f), .025f, chrome);
            foreach (float x in new[] { -1.12f, 1.12f }) RoundedBody("Gantry Travel Runner", gantry, new Vector3(x, 1.90f, 0), new Vector3(.18f, .18f, 1.70f), .025f, dark);
            RoundedBody("Travel Motor Cover", gantry, new Vector3(0, 1.91f, 0), new Vector3(1.24f, .16f, 1.08f), .035f, mint);
            var carriage = plates[7].transform;
            RoundedBody("Claw Carriage Case", carriage, new Vector3(0, 1.47f, 0), new Vector3(1.12f, .64f, .90f), .045f, chrome);
            Shape("Suspension Cable", PrimitiveType.Cylinder, carriage, new Vector3(0, .93f, 0), new Vector3(.045f, .25f, .045f), dark);
            Shape("Claw Hub", PrimitiveType.Cylinder, carriage, new Vector3(0, .62f, 0), new Vector3(.28f, .07f, .28f), chrome);
            for (int i = 0; i < 3; i++)
            {
                var radial = new Vector3(Mathf.Sin(i * Mathf.PI * 2 / 3), 0, Mathf.Cos(i * Mathf.PI * 2 / 3));
                ClawRod(carriage, radial * .1f + Vector3.up * .62f, radial * .40f + Vector3.up * .30f, chrome);
                ClawRod(carriage, radial * .40f + Vector3.up * .30f, radial * .23f + Vector3.up * .18f, chrome);
            }
            var prizes = plates[8].transform;
            RoundedBody("Prize Platform Tray", prizes, new Vector3(0, -.32f, 0), new Vector3(2.84f, .20f, 2.48f), .055f, cream);
            PlushPrize(prizes, new Vector3(-.78f, 0, .37f), lavender, cream, dark);
            PlushPrize(prizes, new Vector3(.74f, 0, .38f), mint, cream, dark);
            PlushPrize(prizes, new Vector3(.03f, 0, -.60f), yellow, cream, dark);
            var rear = plates[9].transform;
            RoundedBody("Raspberry Rear Service Panel", rear, new Vector3(0, .70f, 1.36f), new Vector3(3.10f, 3.05f, .15f), .055f, pink);
            for (int i = 0; i < 6; i++) RoundedBody("Rear Vent", rear, new Vector3(-.66f + .265f * i, .71f, 1.445f), new Vector3(.09f, .49f, .018f), .012f, dark);
            var power = plates[10].transform;
            RoundedBody("Lower Power Supply", power, new Vector3(0, -1.75f, .20f), new Vector3(1.80f, .50f, 1.30f), .04f, dark);
            foreach (float x in new[] { -.57f, 0f, .57f }) RoundedBody("Power Heat Sink", power, new Vector3(x, -1.47f, .2f), new Vector3(.12f, .08f, .9f), .015f, chrome);
            var cabinet = plates[11].transform;
            RoundedBody("Raspberry Lower Cabinet", cabinet, new Vector3(0, -1.70f, 0), new Vector3(3.20f, 1.62f, 2.70f), .08f, pink);
            foreach (float x in new[] { -1.25f, 1.25f }) foreach (float z in new[] { -.95f, .95f }) RoundedBody("Rubber Cabinet Foot", cabinet, new Vector3(x, -2.63f, z), new Vector3(.44f, .27f, .44f), .05f, dark);
            foreach (float x in new[] { -1.55f, 1.55f }) foreach (float z in new[] { -1.35f, 1.35f }) RoundedBody("Cabinet Corner Post", cabinet, new Vector3(x, .65f, z), new Vector3(.20f, 3.35f, .20f), .035f, mint);
            RoundedBody("Motor Controller Board", plates[12].transform, new Vector3(0, .75f, .95f), new Vector3(1.75f, 1.60f, .12f), .03f, Material(new Color(.05f, .30f, .20f)));
            foreach (float y in new[] { .37f, .91f }) RoundedBody("Motor Driver Chip", plates[12].transform, new Vector3(0, y, .87f), new Vector3(.60f, .24f, .05f), .02f, dark);
            foreach (var collider in toy.GetComponentsInChildren<Collider>())
            { if (!collider.enabled) continue; var filter = collider.GetComponent<MeshFilter>(); if (filter == null) continue; collider.enabled = false; collider.gameObject.AddComponent<MeshCollider>().sharedMesh = filter.sharedMesh; }
            screws = new List<Radio3DScrew>(); var colors = new Material[5]; for (int c = 0; c < 5; c++) colors[c] = Material(TrayColor((ScrewColorId)c));
            var rimMesh = CreateSodaContrastRim(); modelMeshes.Add(rimMesh);
            for (int f = 0; f < plates.Length; f++)
            {
                var group = new Radio3DScrew[recipe.Counts[f]];
                for (int n = 0; n < group.Length; n++)
                {
                    Vector3 normal; var pos = ClawSocket(f, n, out normal); pos = SeatOnPart(toy, plates[f], pos, normal);
                    var color = (ScrewColorId)recipe.Colors[f][n]; var screw = Screw(recipe.Names[f] + " " + n, toy, pos, normal, colors[(int)color], dark);
                    foreach (bool shadow in new[] { true, false })
                    {
                        var rim = new GameObject(shadow ? "Contrast Shadow" : "Contrast Rim", typeof(MeshFilter), typeof(MeshRenderer)); rim.transform.SetParent(screw.transform, false); rim.transform.localPosition = -Vector3.up * (shadow ? .016f : .013f); rim.transform.localScale = Vector3.one * (shadow ? 1.17f : 1f);
                        rim.GetComponent<MeshFilter>().sharedMesh = rimMesh; rim.GetComponent<MeshRenderer>().sharedMaterial = shadow ? dark : cream;
                    }
                    screw.Initialize(color); group[n] = screw; screws.Add(screw);
                }
                plates[f].Configure(group, f == 2 ? Vector3.left : f == 3 ? Vector3.right : f == 4 ? Vector3.up : f == 9 || f == 10 || f == 12 ? Vector3.forward : f == 11 ? Vector3.down : Vector3.back);
            }
            foreach (var part in plates) part.RefreshObstructions(); toy.localScale = Vector3.one * .86f; toy.localRotation = Quaternion.Euler(-8, -25, 0);
        }
        private static Vector3 ClawSocket(int f, int n, out Vector3 normal)
        {
            normal = Vector3.back;
            if (f == 0) { if (n < 6) return new Vector3(new[] { -1.23f, -.74f, -.24f, .28f, .78f, 1.24f }[n], -.71f + (n % 2 == 0 ? .01f : -.01f), -1.76f); normal = Vector3.up; return new Vector3(new[] { -1.23f, .02f, 1.23f }[n - 6], -.43f, -1.64f); }
            if (f == 1) { if (n < 8) return new Vector3(n % 2 == 0 ? -1.50f : 1.50f, new[] { -.30f, .43f, 1.16f, 1.95f }[n / 2], -1.45f); if (n < 11) return new Vector3(new[] { -1.10f, .02f, 1.10f }[n - 8], 2.22f, -1.45f); return new Vector3(new[] { -1.2f, -.4f, .4f, 1.2f }[n - 11], -.78f, -1.45f); }
            if (f == 2 || f == 3) { normal = f == 2 ? Vector3.left : Vector3.right; float x = f == 2 ? -1.55f : 1.55f; if (n < 8) return new Vector3(x, new[] { -.45f, .35f, 1.18f, 1.97f }[n / 2], n % 2 == 0 ? -1.28f : 1.28f); normal = n < 10 ? Vector3.up : Vector3.down; return new Vector3(x, n < 10 ? 2.22f : -.78f, n % 2 == 0 ? -.6f : .6f); }
            if (f == 4) { if (n < 4) return new Vector3(n % 2 == 0 ? -1.42f : 1.42f, n < 2 ? 2.39f : 2.89f, -1.49f); normal = Vector3.up; return new Vector3(new[] { -1.2f, -.60f, .02f, .61f, 1.20f }[n - 4], 3.08f, n % 2 == 0 ? -.60f : .60f); }
            if (f == 5) { if (n < 3) return new Vector3(new[] { -.65f, .02f, .66f }[n], -.68f, -1.64f); return new Vector3(n % 2 == 0 ? -.92f : .92f, new[] { -1.21f, -1.49f, -1.77f }[(n - 3) / 2], -1.53f); }
            if (f == 6) { normal = n < 6 ? Vector3.back : Vector3.forward; return new Vector3(new[] { -1.05f, -.63f, -.21f, .22f, .64f, 1.05f }[n % 6], 1.90f, n < 6 ? -.81f : .81f); }
            if (f == 7) { if (n < 6) return new Vector3(new[] { -.43f, .02f, .44f }[n % 3], n < 3 ? 1.28f : 1.65f, -.46f); normal = Vector3.up; return new Vector3(new[] { -.43f, .02f, .44f }[n % 3], 1.80f, n < 9 ? -.32f : .32f); }
            if (f == 8) { normal = n < 6 ? Vector3.back : n < 12 ? Vector3.forward : Vector3.down; if (n < 12) return new Vector3(new[] { -1.16f, -.70f, -.24f, .23f, .69f, 1.15f }[n % 6], -.32f, n < 6 ? -1.25f : 1.25f); return new Vector3(new[] { -1.10f, .02f, 1.10f }[n - 12], -.43f, 0); }
            if (f == 9) { normal = Vector3.forward; return new Vector3(new[] { -1.22f, .03f, 1.23f }[n % 3], new[] { -.60f, .23f, 1.15f, 1.97f }[n / 3] + (n % 3 == 1 ? .02f : 0), 1.45f); }
            if (f == 10) { normal = n < 6 ? Vector3.forward : Vector3.left; return n < 6 ? new Vector3(new[] { -.70f, .02f, .71f }[n % 3], n < 3 ? -1.60f : -1.90f, .88f) : new Vector3(-.92f, -1.75f, new[] { -.3f, .2f, .7f }[n - 6]); }
            if (f == 11) { normal = n < 9 ? Vector3.down : n < 11 ? Vector3.left : Vector3.right; return n < 9 ? new Vector3(new[] { -1.2f, .02f, 1.2f }[n % 3], -2.53f, new[] { -.9f, .02f, .9f }[n / 3]) : new Vector3(n < 11 ? -1.65f : 1.65f, -1.65f, n == 9 ? -.60f : n == 10 ? .60f : 0); }
            normal = Vector3.forward; return new Vector3(new[] { -.68f, .02f, .69f }[n % 3], n < 3 ? .20f : 1.30f, 1.02f);
        }
        private void ClawRod(Transform owner, Vector3 a, Vector3 b, Material material)
        { var rod = RoundedBody("Chrome Claw Finger", owner, (a + b) * .5f, new Vector3(.065f, (b - a).magnitude, .065f), .023f, material); rod.localRotation = Quaternion.FromToRotation(Vector3.up, b - a); }
        private void PlushPrize(Transform owner, Vector3 p, Material fur, Material cream, Material dark)
        {
            Shape("Plush Bear Body", PrimitiveType.Sphere, owner, p + Vector3.up * .13f, new Vector3(.40f, .53f, .32f), fur);
            Shape("Plush Bear Head", PrimitiveType.Sphere, owner, p + Vector3.up * .43f, new Vector3(.42f, .39f, .36f), fur);
            foreach (float sign in new[] { -1f, 1f })
            {
                Shape("Plush Bear Ear", PrimitiveType.Sphere, owner, p + new Vector3(sign * .16f, .59f, 0), Vector3.one * .15f, fur);
                Shape("Plush Bear Foot", PrimitiveType.Sphere, owner, p + new Vector3(sign * .13f, -.11f, -.03f), new Vector3(.20f, .17f, .26f), fur);
                Shape("Plush Bear Arm", PrimitiveType.Sphere, owner, p + new Vector3(sign * .23f, .16f, -.02f), new Vector3(.19f, .29f, .19f), fur);
                Shape("Plush Bear Eye", PrimitiveType.Sphere, owner, p + new Vector3(sign * .073f, .47f, -.17f), Vector3.one * .044f, dark);
            }
            Shape("Plush Bear Muzzle", PrimitiveType.Sphere, owner, p + new Vector3(0, .405f, -.18f), new Vector3(.15f, .10f, .065f), cream);
            Shape("Plush Bear Nose", PrimitiveType.Sphere, owner, p + new Vector3(0, .433f, -.218f), Vector3.one * .035f, dark);
        }
    }
}
