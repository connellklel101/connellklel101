using UnityEngine;
using Wolf.Stealth;
using Wolf.World;
using F = Wolf.EditorTools.PlaceholderFigures;

namespace Wolf.EditorTools
{
    // The yard's night watch (beat 6, pro_yard) and the run back through the burning yard (beat 7).
    public static partial class HaldwickBuilder
    {
        // ---- beat 6: the watch ----

        /// <summary>The watch: two who walk, a third (Berserker and up) and Radbod at the brazier (pro_osric_saw_you), the last two off until the director calls them.</summary>
        static Watchman[] Watchmen(Transform watch)
        {
            var routes = SandboxKit.Group("Patrols", watch);
            var well = Watchman("Watchman_Well", watch, new Vector3(-8f, 0f, -46f), 90f, true,
                Point(routes, "W1_a", new Vector3(-8f, 0f, -46f), 90f), Point(routes, "W1_b", new Vector3(8f, 0f, -46f), 270f));
            var stables = Watchman("Watchman_Stables", watch, new Vector3(-17f, 0f, -38f), 180f, true,
                Point(routes, "W2_a", new Vector3(-17f, 0f, -38f), 180f), Point(routes, "W2_b", new Vector3(-19.4f, 0f, -48.4f), 90f)); // clear of the raid's handcart
            var shed = Watchman("Watchman_Shed", watch, new Vector3(-22f, 0f, -62f), 90f, true,
                Point(routes, "W3_a", new Vector3(-22f, 0f, -62f), 90f), Point(routes, "W3_b", new Vector3(-5f, 0f, -62f), 270f));
            shed.gameObject.SetActive(false);
            // Radbod warms his hands at a brazier by the well, the yard's hub (pro_yard: only if pro_osric_saw_you).
            var radbod = Watchman("Radbod_Brazier", watch, new Vector3(2.2f, 0f, -43.9f), 300f, false);
            radbod.gameObject.SetActive(false);
            return new[] { well, stables, shed, radbod };
        }

        static Watchman Watchman(string name, Transform parent, Vector3 at, float yaw, bool lantern, params Transform[] patrol)
        {
            var go = F.Person(name, parent, at, yaw, 1.8f, name.StartsWith("Radbod") ? F.OsricGreen : F.Watch);
            if (lantern)
            {
                F.Lantern(go, 1.8f);
                var lamp = go.transform.Find("Lantern");
                if (lamp != null) Lit(lamp.gameObject, 0.8f, 4.5f, false);
                F.Prop(go, PrimitiveType.Cylinder, "Spear", new Vector3(-0.42f, 1.1f, 0.1f), new Vector3(0.05f, 1.1f, 0.05f), F.Wood);
            }
            var w = go.AddComponent<Watchman>();
            w.Patrol = patrol;
            return w;
        }

        static Transform Point(Transform parent, string name, Vector3 at, float yaw)
        {
            var t = SandboxKit.Group(name, parent);
            t.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
            return t;
        }

        /// <summary>A light that counts for stealth: a torch 0.8, a brazier 0.9 (tech 5.6). Carried lanterns aren't route lights.</summary>
        static GameObject Lit(GameObject go, float level, float radius, bool route = true)
        {
            var l = go.AddComponent<StealthLight>();
            l.Level = level;
            l.Radius = radius;
            l.Route = route;
            return go;
        }

        static void YardStealth(MissionDirector mission, Watchman[] watchmen)
        {
            var o = Find(mission, "enc_pro_yard");
            var yard = GameObject.Find("Haldwick/Yard").transform;
            // Two hanging lanterns on the main route (they dim after three catches, with the torches and brazier).
            Lit(Fire("Lantern_Well", yard, new Vector3(0f, 2f, -42f), 1.1f, 7f), 0.8f, 5f);
            Lit(Fire("Lantern_Shed", yard, new Vector3(-12f, 2.6f, -53.6f), 1.1f, 7f), 0.8f, 5f);
            SandboxKit.Block(PrimitiveType.Cylinder, "Brazier_Well", yard, new Vector3(3.4f, 0.45f, -44.6f), new Vector3(0.7f, 0.45f, 0.7f), F.Steel);
            Lit(Fire("Brazier_Well_Fire", yard, new Vector3(3.4f, 1.2f, -44.6f), 1.8f, 9f), 0.9f, 6f);

            // Nine places to hide (pro_yard): crouch in them and the watch's eyes pass over.
            var spots = SandboxKit.Group("HideSpots", o.transform);
            // A hay cart high enough for a crouching boy to get under (its deck holds nobody up).
            SandboxKit.Block(PrimitiveType.Cube, "HayCart", yard, new Vector3(-12f, 1.1f, -36f), new Vector3(2.6f, 0.2f, 1.6f), F.Wood, false);
            SandboxKit.Block(PrimitiveType.Cube, "HayCart_Load", yard, new Vector3(-12f, 1.6f, -36f), new Vector3(2.4f, 0.8f, 1.4f), F.Collar, false);
            foreach (var x in new[] { -13.2f, -10.8f })
                SandboxKit.Block(PrimitiveType.Cylinder, "HayCart_Wheel", yard, new Vector3(x, 0.5f, -36.9f), Quaternion.Euler(90f, 0f, 0f), new Vector3(1f, 0.05f, 1f), F.Wood);
            SandboxKit.Block(PrimitiveType.Cube, "Crates", yard, new Vector3(-14f, 0.5f, -53.4f), new Vector3(2.2f, 1f, 1f), F.Wood);
            SandboxKit.Block(PrimitiveType.Cylinder, "Haystack", yard, new Vector3(12f, 0.9f, -35f), new Vector3(2.4f, 0.9f, 2.4f), F.Collar);
            var director = o.gameObject.AddComponent<StealthDirector>();
            director.Watchmen = new[] { watchmen[0], watchmen[1], watchmen[2] };
            director.FlagWatchman = watchmen[3];
            director.HideSpots = new[]
            {
                Hide(spots, "Hide_Woodpile", new Vector3(8f, 0f, -31.6f), new Vector3(3.2f, 2f, 1.8f), true),
                Hide(spots, "Hide_Well", new Vector3(-1.9f, 0f, -42f), new Vector3(1.6f, 2f, 2.4f), true),
                Hide(spots, "Hide_HayCart", new Vector3(-12f, 0f, -36f), new Vector3(2.6f, 1.2f, 1.6f), true),
                Hide(spots, "Hide_Kennels", new Vector3(-23.2f, 0f, -48f), new Vector3(1.6f, 2f, 4f), true),
                Hide(spots, "Hide_Crates", new Vector3(-14f, 0f, -52.4f), new Vector3(2.4f, 2f, 1.2f), true),
                Hide(spots, "Hide_Barrels", new Vector3(-30f, 0f, -54.9f), new Vector3(3f, 2f, 1.4f), true),
                Hide(spots, "Hide_ChapelPorch", new Vector3(15.6f, 0f, -38f), new Vector3(1.6f, 2f, 3f), true),
                Hide(spots, "Hide_Haystack", new Vector3(12f, 0f, -33.2f), new Vector3(2.6f, 2f, 1.4f), true),
                Hide(spots, "Hide_StableEaves", new Vector3(-28f, 0f, -32.8f), new Vector3(4f, 2f, 1.4f), true),
            };
            o.Play = director;
        }

        static HideSpot Hide(Transform parent, string name, Vector3 at, Vector3 size, bool crouch)
        {
            var go = new GameObject(name, typeof(ReachZone), typeof(HideSpot));
            go.transform.SetParent(parent, false);
            go.transform.position = at + Vector3.up * size.y * 0.5f;
            go.GetComponent<ReachZone>().Size = size;
            var h = go.GetComponent<HideSpot>();
            h.RequireCrouch = crouch;
            return h;
        }

        // ---- beat 7: hide-and-run ----

        static void Raid(Transform world, MissionDirector mission, GameObject watch)
        {
            var o = Find(mission, "pro_b07_escape");
            var root = SandboxKit.Group("Raid", world);
            var run = o.gameObject.AddComponent<HideAndRun>();

            // Postern to the great door, reversing beat 6's main route; it starts in the ravine, where raiders come from.
            var route = SandboxKit.Group("Route", root);
            var points = new[]
            {
                new Vector3(-47f, 0f, -50f), new Vector3(-33f, 0f, -50f), new Vector3(-26f, 0f, -52.5f), new Vector3(-12f, 0f, -52f),
                new Vector3(-3f, 0f, -46f), new Vector3(-2.5f, 0f, -43.8f), new Vector3(-1.8f, 0f, -39.5f), // round the well
                new Vector3(4f, 0f, -36f), new Vector3(3f, 0f, -27f), new Vector3(0f, 0f, -22f),
            };
            run.Route = new Transform[points.Length];
            for (int i = 0; i < points.Length; i++) run.Route[i] = Point(route, "R" + i, points[i], 0f);

            // Safe pockets every 12-18 m along the route (act1 3): a handcart (26 m), a water butt (40 m), a trough
            // north of the well (56 m); the door is at about 72 m.
            var pockets = SandboxKit.Group("Pockets", root);
            SandboxKit.Block(PrimitiveType.Cube, "Handcart", root, new Vector3(-21f, 0.55f, -49.6f), new Vector3(2f, 1.1f, 1.2f), F.Wood);
            SandboxKit.Block(PrimitiveType.Cylinder, "WaterButt", root, new Vector3(-8.5f, 0.6f, -50.6f), new Vector3(1.2f, 0.6f, 1.2f), F.Wood);
            SandboxKit.Block(PrimitiveType.Cube, "Trough", root, new Vector3(1f, 0.4f, -35.8f), new Vector3(2.2f, 0.8f, 0.6f), F.Wood);
            run.Pockets = new[]
            {
                Hide(pockets, "Pocket_Handcart", new Vector3(-21f, 0f, -51f), new Vector3(2.6f, 2.5f, 2f), false),
                Hide(pockets, "Pocket_WaterButt", new Vector3(-8.5f, 0f, -49.2f), new Vector3(2.4f, 2.5f, 2f), false),
                Hide(pockets, "Pocket_Well", new Vector3(1f, 0f, -37.2f), new Vector3(2.2f, 2.5f, 2.2f), false),
            };

            // Three fires and the beams (the third only from Berserker up), in route order for the count.
            var hazards = SandboxKit.Group("Hazards", root);
            run.Hazards = new[]
            {
                // Triggers lie past the pocket before them, so none goes off while the boy is safe.
                FireHazard(hazards, "Fire_ShedEaves", new Vector3(-16f, 0f, -52.5f), 29f),
                Beam(hazards, "Beam_Shed", new Vector3(-11f, 0f, -54.2f), 0f, new Vector3(-11f, 0f, -52f), 31f),
                FireHazard(hazards, "Fire_Cart", new Vector3(-5f, 0f, -47.5f), 42f),
                FireHazard(hazards, "Fire_Bower", new Vector3(5f, 0f, -33.5f), 59f),
                Beam(hazards, "Beam_HallEaves", new Vector3(4.2f, 0f, -24.2f), 270f, new Vector3(2.1f, 0f, -24.2f), 66f),
                Beam(hazards, "Beam_WellBeam", new Vector3(-4f, 0f, -45f), 90f, new Vector3(-2f, 0f, -45f), 44.5f),
            };

            // Six raiders, shapes in the dark, waiting off until the run sends them.
            var raiders = SandboxKit.Group("Raiders", root);
            run.Raiders = new Raider[6];
            for (int i = 0; i < run.Raiders.Length; i++)
            {
                var go = F.Person("Raider_" + (i + 1), raiders, new Vector3(-50f, 0f, -50f), 90f, 1.9f, F.Raider);
                F.Prop(go, PrimitiveType.Cube, "Axe", new Vector3(0.45f, 1.1f, 0.25f), new Vector3(0.06f, 0.9f, 0.06f), F.Wood, new Vector3(20f, 0f, 0f));
                // A round shield on the left arm, angled out, in black and blood red.
                PropModels.Shield("Shield", go.transform, new Vector3(-0.5f, 1.05f, 0.22f), Quaternion.Euler(0f, -25f, 0f), F.Raider, PropModels.Blood);
                foreach (var c in go.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c); // shapes, not walls: they never hold the boy up
                run.Raiders[i] = go.AddComponent<Raider>();
                go.SetActive(false);
            }
            run.HideDuring = new[] { watch };
            o.Play = run;
        }

        static Hazard FireHazard(Transform parent, string name, Vector3 at, float trigger)
        {
            var go = new GameObject(name, typeof(ReachZone));
            go.transform.SetParent(parent, false);
            go.transform.position = at + Vector3.up * 1.5f;
            go.GetComponent<ReachZone>().Size = new Vector3(3f, 3f, 3f);
            // The flames grow from the ground: they scale about a pivot at their foot.
            var body = SandboxKit.Group("FlamesPivot", go.transform);
            body.localPosition = new Vector3(0f, -1.5f, 0f);
            SandboxKit.Block(PrimitiveType.Cube, "Flames", body, new Vector3(0f, 0.9f, 0f), new Vector3(2.2f, 1.8f, 2.2f), F.Flame, false);
            var glow = Fire("Glow", go.transform, Vector3.zero, 3f, 10f);
            go.transform.Find("Glow").localPosition = new Vector3(0f, 0.5f, 0f);
            var h = go.AddComponent<Hazard>();
            h.Kind = HazardKind.Fire;
            h.TriggerAt = trigger;
            h.Body = body;
            h.Glow = glow.GetComponent<Light>();
            go.SetActive(false); // no fires until the raid
            return h;
        }

        /// <summary>A burning beam standing at <paramref name="foot"/>; it falls along <paramref name="yaw"/> across <paramref name="zone"/>.</summary>
        static Hazard Beam(Transform parent, string name, Vector3 foot, float yaw, Vector3 zone, float trigger)
        {
            var go = new GameObject(name, typeof(ReachZone));
            go.transform.SetParent(parent, false);
            go.transform.position = zone + Vector3.up * 1.5f;
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            go.GetComponent<ReachZone>().Size = new Vector3(1.6f, 3f, 4.2f);
            var pivot = SandboxKit.Group("Pivot", go.transform);
            pivot.SetPositionAndRotation(foot, Quaternion.Euler(0f, yaw, 0f));
            SandboxKit.Block(PrimitiveType.Cube, "Timber", pivot, new Vector3(0f, 2f, 0f), new Vector3(0.35f, 4f, 0.35f), F.Wood, false);
            SandboxKit.Block(PrimitiveType.Cube, "Embers", pivot, new Vector3(0f, 3.6f, 0f), new Vector3(0.45f, 0.7f, 0.45f), F.Flame, false);
            var h = go.AddComponent<Hazard>();
            h.Kind = HazardKind.Beam;
            h.TriggerAt = trigger;
            h.Warn = 0.9f;
            h.Body = pivot;
            go.SetActive(false);
            return h;
        }

        static BeatObjective Find(MissionDirector mission, string id)
        {
            foreach (var o in mission.Objectives) if (o != null && o.BeatId == id) return o;
            throw new System.Exception("no objective " + id);
        }
    }
}
