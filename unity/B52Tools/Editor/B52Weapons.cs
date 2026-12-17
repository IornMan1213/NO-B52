using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace B52Tools
{
    /// <summary>
    /// Generates the B-52 weapon racks (WeaponMount assets + rack prefabs) from the real ordnance list.
    /// Each rack clones the game's own munition (MountedMissile) from a vanilla donor rack and lays out the real
    /// count: clip-in / rotary layouts for the internal bay, HSAB clusters for the wing pylons.
    /// </summary>
    public static class B52Weapons
    {
        const string DoNotShip = "Assets/Blueprinter/_donotship/MonoBehaviour/";
        const string Dir = "Assets/Blueprinter/Mods/B52/Weapons";

        // Game munition family -> vanilla donor rack (its first MountedMissile child is cloned).
        static readonly Dictionary<string, string> Donor = new Dictionary<string, string>
        {
            { "bomb_250", "bomb_250_internalx18" },           { "bomb_500", "bomb_500_internalx8" },
            { "bomb_125", "bomb_125_internalx6" },            { "bomb_250_glide", "bomb_250_glide_internalx18" },
            { "bomb_500_glide", "bomb_500_glide_internalx6" }, { "bomb_glide1", "bomb_glide1_six_internal" },
            { "bomb_penetrator1", "bomb_penetrator1_internalx4" }, { "bomb_cluster1", "bomb_cluster1_dual_internal" },
            { "nuke_tac", "nuclearBomb1_internalx4" },        { "nuke_strat", "nuclearBomb1_strategic_internalx4" },
            { "cruise", "CruiseMissile1_internalx6" },        { "cruise_nuke", "CruiseMissile20kt_internalx2" },
            { "ashm1", "AShM1_internalx6" },                  { "ashm2", "AShM2_internalx4" },
            { "agm_heavy", "AGM_heavy_internalx8" },          { "tbm_nuke", "BallisticMissile1_tacNuke_internalx2" },
            { "mald", "CruiseMissile1_internalx6" },          { "mald_j", "CruiseMissile1_internalx6" },
            { "calcm", "CruiseMissile20kt_internalx2" },      // the ALCM's airframe; warhead from the ALM-C450 (see Conventional)
        };

        // Every weapon in the table is its own munition (MakeMunition): a MissileDefinition, WeaponInfo and missile
        // prefab cloned from the game's closest one, with the real name, description and weight. Without that the game
        // names every rack after the donor ("PAB-250 x51" for Mk 82s: WeaponMount.Initialize rebuilds mountName from
        // the info) and weighs it with the donor's mass (Initialize again, and each MountedMissile adds
        // info.massPerRound = definition.mass), so the real weights in this table never reached the aircraft.
        // Thrust, fuel and fin area are scaled with the mass, so each one flies exactly like its donor.
        //
        // ADM-160 MALD / MALD-J (decoy: true): from the game's ALM-C450 cruise missile (B52Systems.Decoys adds the
        // jamming). Scaled to 2.85 m; 115 kg; no warhead; thrust/finArea kept at the donor's ratio, so the same subsonic
        // top speed (top speed = sqrt(thrust / (0.5 Cd rho finArea))); 2,400 s burn for ~600+ km. radarSize 0.1 = the
        // B-52J's: enemy radar sees a bomber (signal ~ RCS^0.25).
        static readonly Dictionary<string, Object> MunitionInfo = new Dictionary<string, Object>();
        static readonly Dictionary<string, float> MunitionScale = new Dictionary<string, float>();

        public class W
        {
            public string code, name, family, shortName, desc; public int internalCount, perPylon; public float unitKg;
            /// <summary>Real length, m: the model is scaled to it (0: the donor's size).</summary>
            public float length;
            /// <summary>decoy: no warhead, a B-52's radar size, MALD flight (see above). inert: no warhead (practice).</summary>
            public bool decoy, inert;
            /// <summary>Family whose warhead replaces the airframe's own (and whose submunition dispenser, if the
            /// airframe has one, is removed): a unitary bomb on a glide body, a conventional warhead on a nuclear missile.</summary>
            public string warhead;
            public W(string code, string name, string family, int internalCount, int perPylon, float unitKg,
                     string sn, string desc, float len = 0f, bool decoy = false, bool inert = false, string warhead = null)
            {
                this.code = code; this.name = name; this.family = family; this.internalCount = internalCount; this.perPylon = perPylon;
                this.unitKg = unitKg; shortName = sn; this.desc = desc; length = len; this.decoy = decoy; this.inert = inert;
                this.warhead = warhead;
            }
        }

        // The user's B-52H ordnance envelope. internal = bay (clip-in racks or rotary launcher), perPylon = each of
        // the two wing HSAB pylons. Ranges in the source use the upper figure that fits the 31,750 kg payload limit.
        public static readonly W[] Table =
        {
            // Nuclear
            new W("AGM86B",  "AGM-86B ALCM",       "cruise_nuke", 8, 6, 1458, "ALCM",
                  "Air-Launched Cruise Missile: a subsonic, terrain-hugging nuclear cruise missile (W80 warhead), the B-52's standoff nuclear weapon since 1982."),
            new W("AGM69",   "AGM-69 SRAM",        "tbm_nuke",    8, 6, 1010, "SRAM",
                  "Short-Range Attack Missile (retired 1990): a fast nuclear rocket fired at air defences and targets on the way in.", len: 4.83f),
            new W("B61",     "B61",                "nuke_tac",    8, 0, 320, "B61",
                  "Variable-yield nuclear gravity bomb, released from the bomb bay."),
            new W("B83",     "B83",                "nuke_strat",  8, 0, 1100, "B83",
                  "Strategic nuclear gravity bomb: the most powerful weapon in the US stockpile."),
            new W("B53",     "B53",                "nuke_strat",  2, 0, 4010, "B53",
                  "9-megaton strategic nuclear bomb carried by B-52s in the Cold War (retired 1997)."),
            new W("AGM181",  "AGM-181 LRSO",       "cruise_nuke", 8, 6, 1500, "LRSO",
                  "Long Range Standoff weapon: the stealthy nuclear cruise missile replacing the ALCM on the B-52J."),
            // Conventional standoff & strike
            new W("AGM158A", "AGM-158A JASSM",     "cruise",      8, 6, 1020, "JASSM",
                  "Joint Air-to-Surface Standoff Missile: a stealthy subsonic cruise missile with a 450 kg penetrating warhead and an infrared seeker."),
            new W("AGM158B", "AGM-158B JASSM-ER",  "cruise",      8, 6, 1021, "JASSM-ER",
                  "Extended-range JASSM: a turbofan engine and more fuel for over 900 km of reach."),
            new W("AGM158C", "AGM-158C LRASM",     "ashm1",       8, 6, 1100, "LRASM",
                  "Long Range Anti-Ship Missile: a JASSM-ER airframe with its own sensors to find and pick out ships on its own."),
            new W("AGM86C",  "AGM-86C/D CALCM",    "calcm",       8, 4, 1950, "CALCM",   // 16 x 1,950 kg = 31.2 t: 20 would exceed the payload limit
                  "Conventional ALCM (retired 2019): the ALCM airframe with a 1,360 kg blast warhead, first used in the 1991 Gulf War.", warhead: "cruise"),
            new W("AGM84",   "AGM-84 Harpoon",     "ashm2",       0, 4, 519, "HARPOON",  // 519 kg: the air-launched AGM-84D (no booster)
                  "All-weather sea-skimming anti-ship missile with active radar homing."),
            new W("AGM142",  "AGM-142 Have Nap",   "agm_heavy",   0, 2, 1360, "HAVE NAP",
                  "Heavy rocket-powered missile with a TV or infrared seeker, flown into the target from the cockpit.", len: 4.82f),
            new W("AGM154",  "AGM-154 JSOW",       "bomb_glide1", 0, 6, 483, "JSOW",
                  "Joint Standoff Weapon: an unpowered GPS-guided glide bomb that flies out of reach of point defences.", len: 4.06f),
            new W("AGM129",  "AGM-129 ACM",        "cruise_nuke", 8, 0, 1250, "ACM",    // one rotary ring: two rings of 6.3 m missiles are longer than the bay
                  "Advanced Cruise Missile (retired 2012): the stealthy successor to the ALCM."),
            // Conventional gravity
            new W("MK82",    "Mk 82",              "bomb_250",    27, 12, 227, "MK-82", "500 lb general-purpose bomb."),
            new W("M117",    "M117",               "bomb_250",    27, 12, 340, "M117", "750 lb general-purpose bomb, the B-52's main bomb over Vietnam."),
            new W("MK84",    "Mk 84",              "bomb_500",    12, 9, 907, "MK-84", "2,000 lb general-purpose bomb."),
            new W("BDU48",   "BDU-48",             "bomb_125",    17, 0, 4.5f, "BDU-48",   // 10 lb practice bomb
                  "10 lb practice bomb: a spotting charge, no warhead.", inert: true),
            // Cluster
            new W("CBU52",   "CBU-52",             "bomb_cluster1", 27, 12, 356, "CBU-52", "Cluster bomb of 220 fragmentation bomblets."),
            new W("CBU58",   "CBU-58",             "bomb_cluster1", 27, 12, 372, "CBU-58", "Cluster bomb of 650 bomblets with incendiary pellets."),
            new W("CBU71",   "CBU-71",             "bomb_cluster1", 27, 12, 372, "CBU-71", "Cluster bomb of 650 time-delayed bomblets."),
            new W("CBU87",   "CBU-87 CEM",         "bomb_cluster1", 24, 8, 430, "CBU-87", "Combined Effects Munition: 202 anti-armour, fragmentation and incendiary bomblets."),
            new W("CBU89",   "CBU-89 Gator",       "bomb_cluster1", 24, 9, 322, "CBU-89", "Gator scatterable mines: anti-tank and anti-personnel."),
            // Laser-guided
            // GBU-10 / GBU-31: the game's 500 kg glide body (GBM-500LR) is a dispenser of 12 smart submunitions, so they
            // were cluster weapons; its dispenser comes off and the GPO-500's unitary warhead goes in.
            new W("GBU10",   "GBU-10 Paveway II",  "bomb_500_glide", 4, 3, 934, "GBU-10", "2,000 lb laser-guided bomb.", warhead: "bomb_500"),
            new W("GBU12",   "GBU-12 Paveway II",  "bomb_250_glide", 4, 3, 227, "GBU-12", "500 lb laser-guided bomb."),
            new W("GBU28",   "GBU-28",             "bomb_penetrator1", 0, 2, 2130, "GBU-28", "5,000 lb laser-guided bunker buster."),
            // JDAM
            new W("GBU31",   "GBU-31 JDAM",        "bomb_500_glide", 8, 8, 925, "GBU-31", "2,000 lb GPS-guided bomb (JDAM kit on a Mk 84).", warhead: "bomb_500"),
            new W("GBU38",   "GBU-38 JDAM",        "bomb_250_glide", 32, 24, 241, "GBU-38", "500 lb GPS-guided bomb (JDAM kit on a Mk 82)."),
            // GBU-54 is a 500 lb bomb (a Mk 82 with a laser JDAM kit): the game's 250 kg glide bomb, 15 in the bay as the
            // envelope lists (the 2,000 lb model it used before hung 15 below the doors, so it had been cut to 8).
            new W("GBU54",   "GBU-54 Laser JDAM",  "bomb_250_glide", 15, 0, 253, "GBU-54", "500 lb Laser JDAM: GPS guidance with a laser seeker for moving targets."),
            // WCMD
            new W("CBU103",  "CBU-103 WCMD",       "bomb_cluster1", 16, 7, 430, "CBU-103", "CBU-87 with a Wind Corrected Munitions Dispenser tail kit."),
            new W("CBU104",  "CBU-104 WCMD",       "bomb_cluster1", 16, 7, 322, "CBU-104", "CBU-89 Gator with a Wind Corrected Munitions Dispenser tail kit."),
            new W("CBU105",  "CBU-105 WCMD",       "bomb_cluster1", 16, 7, 417, "CBU-105", "Sensor-fuzed anti-armour weapon on a WCMD tail kit."),
            // Decoys
            new W("ADM160B", "ADM-160B MALD",      "mald",   0, 8, 115, "MALD",
                  "Miniature Air-Launched Decoy. No warhead: flies the route to its aimpoint with the radar signature of a B-52, " +
                  "drawing radars and SAMs away from the bombers.", len: 2.85f, decoy: true),
            new W("ADM160C", "ADM-160C MALD-J",    "mald_j", 0, 8, 115, "MALD-J",
                  "MALD with a jammer: looks like a B-52 on radar and jams enemy radars within ~30 km of its path.", len: 2.85f, decoy: true),
            // Naval mines
            new W("MK56",    "Mk 56 Quickstrike",  "bomb_500",    8, 6, 909, "MK-56", "2,000 lb air-dropped naval mine."),
            new W("MK62",    "Mk 62 Quickstrike",  "bomb_250",    32, 24, 227, "MK-62", "500 lb air-dropped naval mine (a Mk 82 with a mine kit)."),
            new W("MK63",    "Mk 63 Quickstrike",  "bomb_500",    8, 5, 447, "MK-63", "1,000 lb air-dropped naval mine."),
            new W("MK65",    "Mk 65 Quickstrike",  "bomb_500",    8, 5, 1086, "MK-65", "2,000 lb air-dropped naval mine."),
        };

        /// <summary>Where the real weapon differs from the game munition it is made from (the user's picks, WP12).
        /// yieldKt: the real warhead (the game's yields are in kg of TNT). rangeKm: the AI's launch range, and the motor's
        /// burn time is stretched by burnScale so it flies that far (measured in game: b52check logs each one's top speed
        /// and powered range). thrustScale: top speed goes with sqrt(thrust). unguided: the game's bombs all steer
        /// to their aimpoint; these fall where they're dropped.</summary>
        class Real { public float yieldKt, rangeKm, burnScale = 1f, thrustScale = 1f, thrustN, burnS; public bool unguided, keepBoost; }
        static readonly Dictionary<string, Real> Reals = new Dictionary<string, Real>
        {
            { "B61",     new Real { yieldKt = 340f } },       // B61-7 top setting
            { "B83",     new Real { yieldKt = 1200f } },
            { "B53",     new Real { yieldKt = 9000f } },
            { "AGM86B",  new Real { yieldKt = 150f } },       // W80-1
            { "AGM129",  new Real { yieldKt = 150f } },       // W80-1
            { "AGM181",  new Real { yieldKt = 150f } },       // W80-4 (figure not public; the W80-1's)
            { "AGM69",   new Real { yieldKt = 200f } },       // W69
            // Ranges at the sea-level cruise speed b52check measured (they fly low): 345 m/s for the JASSM family
            { "AGM142",  new Real { rangeKm = 80f,  thrustN = 2900f, burnS = 270f, keepBoost = true } },   // the donor's 3.5 s rocket kick, then 270 s of sustainer at ~280 m/s for 80 km
            { "AGM158A", new Real { rangeKm = 370f, burnScale = 1.8f } },               // 600 s -> 1,080 s
            { "AGM158B", new Real { rangeKm = 925f, burnScale = 4.5f } },               // 600 s -> 2,700 s
            { "AGM158C", new Real { rangeKm = 370f, burnScale = 1.8f, thrustScale = 0.65f } }, // the JASSM-ER's subsonic cruise (427 -> 345 m/s)
            { "MK82",    new Real { unguided = true } },
            { "M117",    new Real { unguided = true } },
            { "MK84",    new Real { unguided = true } },
        };

        static Type T(string n) => Type.GetType(n + ", Assembly-CSharp") ?? throw new Exception("type " + n);

        /// <summary>Builds every rack; returns (internal mounts, pylon mounts) in table order.</summary>
        public static (List<ScriptableObject> bay, List<ScriptableObject> pylon) Generate(Action<string> log)
        {
            if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder("Assets/Blueprinter/Mods/B52", "Weapons");
            var bay = new List<ScriptableObject>(); var pylon = new List<ScriptableObject>();
            MunitionInfo.Clear(); MunitionScale.Clear();
            foreach (var w in Table)
            {
                var donor = AssetDatabase.LoadAssetAtPath<ScriptableObject>(DoNotShip + Donor[w.family] + "_PLACEHOLDER.asset");
                if (!donor) { log("  ! donor rack missing for " + w.code); continue; }
                // Without its own munition a rack would carry the donor: for the MALDs, real, armed cruise missiles.
                if (!MakeMunition(w, donor, log)) throw new Exception($"Munition {w.code} could not be built (donor placeholders missing?); stopping so its racks don't ship the donor weapon");
                if (w.internalCount > 0) bay.Add(MakeMount(w, donor, true, w.internalCount, log));
                if (w.perPylon > 0) pylon.Add(MakeMount(w, donor, false, w.perPylon, log));
            }
            // Racks a previous build made that this one didn't (a count changed, e.g. AGM86C hsabx6 -> hsabx4) would still
            // be packed into the mod and offered in game: remove them.
            var made = new HashSet<string>(bay.Concat(pylon).Where(m => m).Select(m => m.name));
            int stale = 0;
            foreach (var guid in AssetDatabase.FindAssets("B52_", new[] { Dir }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var name = System.IO.Path.GetFileNameWithoutExtension(path);
                if (!System.Text.RegularExpressions.Regex.IsMatch(name, @"^B52_.+_(bay|hsab)x\d+$") || made.Contains(name)) continue;
                AssetDatabase.DeleteAsset(path); stale++;
            }
            log($"Weapons: {bay.Count} bay racks, {pylon.Count} pylon racks" + (stale > 0 ? $", {stale} stale rack files removed" : ""));
            return (bay, pylon);
        }

        static ScriptableObject MakeMount(W w, ScriptableObject donor, bool internalBay, int count, Action<string> log)
        {
            var key = $"B52_{w.code}_{(internalBay ? "bay" : "hsab")}x{count}";
            var unit = DonorUnit(donor);
            if (!unit) { log("  ! no MountedMissile in " + donor.name); return null; }
            var (len, dia) = UnitSize(unit);
            var munition = MunitionInfo[w.code];
            float scale = MunitionScale[w.code];
            len *= scale; dia *= scale;
            var model = WeaponModel(w.code);
            var rackMesh = model.stowed ? model.stowed : model.flight;
            if (rackMesh) { len = rackMesh.bounds.size.z; dia = BodyDiameter(rackMesh) * 1.1f; log($"  rack {w.code} {(internalBay ? "bay" : "hsab")}x{count}: own model {len:F2} m long, body {dia:F2} m with clearance"); }
            var root = new GameObject(key);
            var positions = internalBay ? BayLayout(count, len, dia, w.family) : PylonLayout(count, len, dia);
            for (int i = 0; i < count; i++)
            {
                var m = (GameObject)Object.Instantiate(((Component)unit).gameObject, root.transform);
                m.name = $"{w.code}_{i + 1}";
                m.transform.localPosition = positions[i];
                m.transform.localRotation = Quaternion.identity;
                if (scale != 1f) m.transform.localScale = Vector3.one * scale;
                var mm = new SerializedObject(m.GetComponent(T("MountedMissile")));
                mm.FindProperty("info").objectReferenceValue = munition; mm.ApplyModifiedPropertiesWithoutUndo();
                if (rackMesh) SwapModel(m, rackMesh, WeaponMaterial(w.code), scale);
            }
            if (!internalBay)
            {
                var meshPath = $"{Dir}/{key}_rack.asset";
                AssetDatabase.DeleteAsset(meshPath);
                var mesh = RackMesh(positions, len, dia, key);
                AssetDatabase.CreateAsset(mesh, meshPath);
                var rack = new GameObject("rack");
                rack.transform.SetParent(root.transform, false);
                rack.AddComponent<MeshFilter>().sharedMesh = mesh;
                rack.AddComponent<MeshRenderer>().sharedMaterial = RackMaterial();
            }
            var prefabPath = $"{Dir}/{key}.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Object.DestroyImmediate(root);

            var mount = ScriptableObject.CreateInstance(donor.GetType());
            EditorUtility.CopySerialized(donor, mount);
            mount.name = key;
            var so = new SerializedObject(mount);
            so.FindProperty("prefab").objectReferenceValue = prefab;
            so.FindProperty("jsonKey").stringValue = key;
            so.FindProperty("mountName").stringValue = $"{w.name} x{count}" + (internalBay ? (IsRotary(w.family) ? " (rotary)" : "") : " (HSAB)");
            so.FindProperty("ammo").intValue = count;
            so.FindProperty("missileBay").boolValue = internalBay;
            so.FindProperty("mass").floatValue = w.unitKg * count;
            so.FindProperty("emptyMass").floatValue = internalBay ? 0f : 450f;            // HSAB beam + MERs
            so.FindProperty("drag").floatValue = internalBay ? 0f : 0.04f * count + 0.1f;
            so.FindProperty("emptyDrag").floatValue = internalBay ? 0f : 0.1f;
            so.FindProperty("RCS").floatValue = internalBay ? 0f : 0.05f * count;
            so.FindProperty("disabled").boolValue = false;
            so.FindProperty("info").objectReferenceValue = munition;
            so.ApplyModifiedPropertiesWithoutUndo();
            var path = $"{Dir}/{key}.asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(mount, path);
            return mount;
        }

        /// <summary>The donor rack's first MountedMissile: the model every weapon of a rack is cloned from.</summary>
        static Component DonorUnit(ScriptableObject rack)
        {
            var prefab = rack ? (GameObject)new SerializedObject(rack).FindProperty("prefab").objectReferenceValue : null;
            return prefab ? prefab.GetComponentsInChildren(T("MountedMissile"), true).FirstOrDefault() : null;
        }

        /// <summary>Length and diameter of one mounted weapon, from its renderers.</summary>
        static (float len, float dia) UnitSize(Component unit)
        {
            var probe = (GameObject)Object.Instantiate(unit.gameObject);
            var rs = probe.GetComponentsInChildren<Renderer>();
            var b = rs.Length > 0 ? rs[0].bounds : new Bounds(Vector3.zero, new Vector3(0.4f, 0.4f, 3f));
            foreach (var r in rs) b.Encapsulate(r.bounds);
            Object.DestroyImmediate(probe);
            return (Mathf.Max(1f, b.size.z), Mathf.Max(0.25f, Mathf.Max(b.size.x, b.size.y)));
        }

        /// <summary>The munition a mounted weapon fires: its WeaponInfo, missile prefab and MissileDefinition.</summary>
        static (ScriptableObject info, GameObject prefab, ScriptableObject def) DonorMunition(Component unit)
        {
            var info = unit ? (ScriptableObject)new SerializedObject(unit).FindProperty("info").objectReferenceValue : null;
            var prefab = info ? (GameObject)new SerializedObject(info).FindProperty("weaponPrefab").objectReferenceValue : null;
            var missile = prefab ? prefab.GetComponent(T("Missile")) : null;
            var def = missile ? (ScriptableObject)new SerializedObject(missile).FindProperty("definition").objectReferenceValue : null;
            return (info, prefab, def);
        }

        static string Str(Object o, string field) => new SerializedObject(o).FindProperty(field).stringValue;

        /// <summary>The weapon's own munition: MissileDefinition + WeaponInfo + missile prefab cloned from the donor
        /// rack's munition, with the real name, description and weight. Records the info and the model scale for
        /// MakeMount; false if the donor can't be read.</summary>
        static bool MakeMunition(W w, ScriptableObject donorRack, Action<string> log)
        {
            var unit = DonorUnit(donorRack);
            var (srcInfo, srcPrefab, srcDef) = DonorMunition(unit);
            if (!srcDef) { log($"  ! {w.code}: donor munition missing in {donorRack.name}"); return false; }
            var (len, _) = UnitSize(unit);
            var model = WeaponModel(w.code);
            // With its own model, the game munition (colliders, effects) is sized to the model's real length
            float scale = model.flight ? model.flight.bounds.size.z / len : w.length > 0f ? w.length / len : 1f;
            string airframe = Str(srcInfo, "weaponName"), hits = airframe;

            // Another warhead (w.warhead): the airframe is srcPrefab, the warhead that family's. A nuclear airframe with a
            // conventional warhead (CALCM: the ALCM's with the ALM-C450's) takes that munition's info and cost too.
            Component warheadFrom = null; ScriptableObject valueFrom = srcDef, damageFrom = null;
            if (w.warhead != null)
            {
                var wh = DonorMunition(DonorUnit(AssetDatabase.LoadAssetAtPath<ScriptableObject>(DoNotShip + Donor[w.warhead] + "_PLACEHOLDER.asset")));
                if (!wh.def) { log($"  ! {w.code}: warhead donor {w.warhead} missing"); return false; }
                warheadFrom = wh.prefab.GetComponent(T("Missile"));
                if (new SerializedObject(srcInfo).FindProperty("nuclear").boolValue && !new SerializedObject(wh.info).FindProperty("nuclear").boolValue)
                { srcInfo = wh.info; valueFrom = wh.def; }
                else damageFrom = wh.info;
                hits = Str(wh.info, "weaponName");
            }
            string key = "B52_" + w.code;

            var def = ScriptableObject.CreateInstance(srcDef.GetType()); EditorUtility.CopySerialized(srcDef, def); def.name = key;
            var info = ScriptableObject.CreateInstance(srcInfo.GetType()); EditorUtility.CopySerialized(srcInfo, info); info.name = "info_" + key;
            var defPath = $"{Dir}/{key}.asset"; var infoPath = $"{Dir}/info_{key}.asset";
            AssetDatabase.DeleteAsset(defPath); AssetDatabase.CreateAsset(def, defPath);
            AssetDatabase.DeleteAsset(infoPath); AssetDatabase.CreateAsset(info, infoPath);

            var go = (GameObject)PrefabUtility.InstantiatePrefab(srcPrefab);
            PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            go.name = key;
            if (scale != 1f) go.transform.localScale = Vector3.one * scale;
            var missile = go.GetComponent(T("Missile"));
            var ms = new SerializedObject(missile);
            ms.FindProperty("definition").objectReferenceValue = def;
            ms.FindProperty("info").objectReferenceValue = info;
            if (warheadFrom)
            {
                var ws = new SerializedObject(warheadFrom);
                foreach (var f in new[] { "warhead", "blastYield", "pierceDamage", "impactFuse", "impactFuseDelay" })
                    ms.CopyFromSerializedProperty(ws.FindProperty(f));
                // A submunition dispenser (the GBM-500LR's: its bomblets and casings stay as part of the model) would
                // still open the bomb 2.5 km out instead of letting the warhead hit.
                foreach (var c in go.GetComponents<MonoBehaviour>())
                    if (c && new SerializedObject(c).FindProperty("submunitions") != null)
                    { log($"  {w.code}: removed the {c.GetType().Name} (unitary warhead)"); Object.DestroyImmediate(c); }
                // Its 12 bomblet meshes sit hidden inside the casing: without the dispenser they are only extra draws
                var bomblets = go.GetComponentsInChildren<Transform>(true).Where(t => t != go.transform && t.name.StartsWith("submunition")).ToList();
                foreach (var t in bomblets) if (t) Object.DestroyImmediate(t.gameObject);
                if (bomblets.Count > 0) log($"  {w.code}: removed {bomblets.Count} bomblet meshes");
            }
            float donorMass = ms.FindProperty("mass").floatValue, donorFin = ms.FindProperty("finArea").floatValue;
            var motors = ms.FindProperty("motors");
            float kg = w.unitKg;
            if (w.decoy)
            {
                // MALD flight: 115 kg, a fifth of the donor's fin area and thrust (the same top speed), 2,400 s of fuel
                ms.FindProperty("finArea").floatValue = donorFin * 0.2f;
                for (int i = 0; i < motors.arraySize; i++)
                {
                    var m = motors.GetArrayElementAtIndex(i);
                    m.FindPropertyRelative("thrust").floatValue *= 0.2f;
                    m.FindPropertyRelative("fuelMass").floatValue = 45f;
                    m.FindPropertyRelative("burnTime").floatValue = 2400f;
                }
            }
            else
            {
                // The real weight, with thrust, fuel and fin area scaled with it: the same accelerations, top speed
                // (sqrt(thrust / finArea)) and burn time, so it flies like the donor.
                float r = kg / donorMass;
                ms.FindProperty("finArea").floatValue = donorFin * r;
                for (int i = 0; i < motors.arraySize; i++)
                {
                    var m = motors.GetArrayElementAtIndex(i);
                    m.FindPropertyRelative("thrust").floatValue *= r;
                    m.FindPropertyRelative("fuelMass").floatValue *= r;
                }
            }
            ms.FindProperty("mass").floatValue = kg;
            Reals.TryGetValue(w.code, out var real);
            if (real != null)
            {
                if (real.yieldKt > 0f) ms.FindProperty("blastYield").floatValue = real.yieldKt * 1e6f;
                // keepBoost: the donor's motor stays as a first stage (with a third of its fuel), and the sustainer below
                // runs after it on the rest (the game burns motors in order, each until its fuel is gone)
                int first = 0;
                if (real.keepBoost && motors.arraySize == 1)
                {
                    motors.InsertArrayElementAtIndex(0);
                    var boost = motors.GetArrayElementAtIndex(0);
                    float fuel = boost.FindPropertyRelative("fuelMass").floatValue;
                    boost.FindPropertyRelative("fuelMass").floatValue = fuel / 3f;
                    motors.GetArrayElementAtIndex(1).FindPropertyRelative("fuelMass").floatValue = fuel * 2f / 3f;
                    motors.GetArrayElementAtIndex(1).FindPropertyRelative("delayTimer").floatValue = 0f;
                    first = 1;
                }
                for (int i = first; i < motors.arraySize; i++)
                {
                    var m = motors.GetArrayElementAtIndex(i);
                    m.FindPropertyRelative("burnTime").floatValue *= real.burnScale;
                    m.FindPropertyRelative("thrust").floatValue *= real.thrustScale;
                    if (real.thrustN > 0f) m.FindPropertyRelative("thrust").floatValue = real.thrustN;
                    if (real.burnS > 0f) m.FindPropertyRelative("burnTime").floatValue = real.burnS;
                }
                // No steering: the seeker still arms and fuzes it, but the missile has no torque to turn toward its aimpoint
                if (real.unguided) ms.FindProperty("torque").floatValue = 0f;
            }
            // The warhead lives on the missile prefab (Missile.blastYield / pierceDamage), not the info: the decoys
            // used to keep the ALM-C450's 450 kg one and blew up at their aimpoint.
            if (w.decoy || w.inert)
            {
                ms.FindProperty("blastYield").floatValue = w.inert ? 1f : 0f;   // practice bomb: a spotting charge
                ms.FindProperty("pierceDamage").floatValue = 0f;
            }
            ms.ApplyModifiedPropertiesWithoutUndo();
            float yield = ms.FindProperty("blastYield").floatValue;
            var prefabPath = $"{Dir}/{key}.prefab";
            if (model.flight) SwapModel(go, model.flight, WeaponMaterial(w.code), scale);
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
            Object.DestroyImmediate(go);

            string desc = w.desc + (w.decoy || w.inert ? "" :
                airframe == hits ? $" In game it flies and hits like the {airframe}." : $" In game it flies like the {airframe} and hits like the {hits}.");
            var ds = new SerializedObject(def);
            ds.FindProperty("jsonKey").stringValue = key;
            ds.FindProperty("unitName").stringValue = w.name;
            ds.FindProperty("description").stringValue = desc;
            ds.FindProperty("mass").floatValue = kg;
            foreach (var d in new[] { "length", "width", "height" }) ds.FindProperty(d).floatValue *= scale;
            if (valueFrom != srcDef)
            {
                var vs = new SerializedObject(valueFrom);
                foreach (var f in new[] { "value", "typeIdentity", "roleIdentity" }) ds.CopyFromSerializedProperty(vs.FindProperty(f));
            }
            if (w.decoy) { ds.FindProperty("code").stringValue = w.shortName; ds.FindProperty("radarSize").floatValue = 0.1f; ds.FindProperty("value").floatValue = 0.3f; }
            ds.FindProperty("unitPrefab").objectReferenceValue = prefab;
            ds.ApplyModifiedPropertiesWithoutUndo();
            var isx = new SerializedObject(info);
            isx.FindProperty("weaponName").stringValue = w.name;
            isx.FindProperty("shortName").stringValue = w.shortName;
            isx.FindProperty("description").stringValue = desc;
            if (w.decoy || w.inert)
            {
                isx.FindProperty("blastDamage").floatValue = 0f;
                isx.FindProperty("pierceDamage").floatValue = 0f;
            }
            else if (damageFrom)
            {
                var dsx = new SerializedObject(damageFrom);
                foreach (var f in new[] { "blastDamage", "pierceDamage", "armorTierEffectiveness" }) isx.CopyFromSerializedProperty(dsx.FindProperty(f));
            }
            if (w.decoy) isx.FindProperty("costPerRound").floatValue = 0.3f;
            if (real != null && real.rangeKm > 0f) isx.FindProperty("targetRequirements").FindPropertyRelative("maxRange").floatValue = real.rangeKm * 1000f;
            isx.FindProperty("weaponPrefab").objectReferenceValue = prefab;
            isx.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(def); EditorUtility.SetDirty(info);
            MunitionInfo[w.code] = info; MunitionScale[w.code] = scale;
            log($"  munition {key} ({w.name}): {kg} kg (donor {airframe} {donorMass} kg), model {len * scale:F2} m (x{scale:F2}), yield {yield}" +
                (model.flight ? $", own model {model.flight.bounds.size.x:F2} x {model.flight.bounds.size.y:F2} x {model.flight.bounds.size.z:F2} m" : ""));
            return true;
        }

        /// <summary>Missiles that load on the bay's rotary launcher rather than clip-in racks.</summary>
        static bool IsRotary(string family) => family.StartsWith("cruise") || family == "calcm" || family == "tbm_nuke" || family == "ashm1";

        // Bay: 10.3 m long x 1.7 m wide x 1.8 m tall. Cruise missiles go on an 8-round rotary launcher; bombs on
        // clip-in racks in rows x columns x layers. Origin is the bay centre.
        static Vector3[] BayLayout(int n, float len, float dia, string family)
        {
            var p = new Vector3[n];
            if (IsRotary(family))
            {
                int perRing = 8; int rings = Mathf.CeilToInt(n / (float)perRing);
                for (int i = 0; i < n; i++)
                {
                    float a = (i % perRing) * Mathf.PI * 2f / perRing;
                    int ring = i / perRing;
                    float z = rings == 1 ? 0 : (ring - (rings - 1) / 2f) * Mathf.Min(len * 1.02f, 10.3f / rings);
                    // 8 cm above the bay centre: measured in game (tests/ingame bayfit), this keeps every rotary load
                    // above the door line, and the bay (tools/blender_prep.py bay_box) is tall and wide enough for the
                    // finned cruise missiles: 5 cm under the roof, 8 cm inside the walls.
                    p[i] = new Vector3(Mathf.Cos(a) * 0.55f, Mathf.Sin(a) * 0.55f + 0.08f, z);
                }
                return p;
            }
            int rows = Mathf.Max(1, Mathf.FloorToInt(10.0f / (len * 1.05f)));
            int cols = Mathf.Clamp(Mathf.FloorToInt(1.6f / (dia * 1.1f)), 1, 4);
            int perLayer = rows * cols;
            for (int i = 0; i < n; i++)
            {
                int layer = i / perLayer, k = i % perLayer, r = k / cols, c = k % cols;
                p[i] = new Vector3((c - (cols - 1) / 2f) * dia * 1.1f,
                                   0.6f - layer * dia * 1.15f,
                                   (r - (rows - 1) / 2f) * len * 1.05f);
            }
            return p;
        }

        // HSAB: the 6 m adapter beam under the pylon (tools/blender_pylons.py; the mount origin is its underside)
        // carries an ejector rack per tandem station and tier, each holding up to three weapons side by side.
        // Every tier hangs RackTier below the one above: the rack's crossbar, the sway braces, then the weapon.
        const float CrossH = 0.07f, BraceH = 0.05f, TierGap = 0.06f;
        static float TierPitch(float dia) => CrossH + BraceH + dia + TierGap;
        static float CrossTop(int tier, float dia) => -0.02f - tier * TierPitch(dia);

        static Vector3[] PylonLayout(int n, float len, float dia)
        {
            var p = new Vector3[n];
            int along = Mathf.Clamp(Mathf.FloorToInt(6.2f / (len * 1.05f)), 1, 3);
            const int across = 3;
            int perTier = along * across;
            for (int i = 0; i < n; i++)
            {
                int tier = i / perTier, k = i % perTier, a = k / across, c = k % across;
                p[i] = new Vector3((c - 1) * dia * 1.15f, CrossTop(tier, dia) - CrossH - BraceH - dia / 2f,
                                   (a - (along - 1) / 2f) * len * 1.05f);
            }
            return p;
        }

        /// <summary>The rack hardware for a wing load: for each tandem station and tier an ejector-rack crossbar over
        /// its weapons (with fairing ends), two pairs of sway braces and an ejector hook on each weapon, a block up to
        /// the adapter beam for the top tier, and side posts from the lower tiers up to the beam. One mesh, in the
        /// rack prefab, so it stays on the pylon after the weapons are released.</summary>
        static Mesh RackMesh(Vector3[] pos, float len, float dia, string key)
        {
            var v = new List<Vector3>(); var t = new List<int>();
            void Box(Vector3 c, Vector3 s, Quaternion r)
            {
                var h = s / 2f;
                Vector3[] n = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
                foreach (var f in n)
                {
                    // two axes in the face's plane
                    var u = Mathf.Abs(f.y) > 0.5f ? Vector3.right : Vector3.up;
                    var w = Vector3.Cross(f, u);
                    var fc = Vector3.Scale(f, h);
                    var uu = Vector3.Scale(u, h); var ww = Vector3.Scale(w, h);
                    int b = v.Count;
                    v.Add(c + r * (fc - uu - ww)); v.Add(c + r * (fc + uu - ww)); v.Add(c + r * (fc + uu + ww)); v.Add(c + r * (fc - uu + ww));
                    // wind so the face looks along f: Unity's front face is the one whose Cross(b - a, c - a) points
                    // at the viewer (the same rule RecalculateNormals uses)
                    var nrm = Vector3.Cross(v[b + 1] - v[b], v[b + 2] - v[b]);
                    if (Vector3.Dot(nrm, r * f) > 0) { t.Add(b); t.Add(b + 1); t.Add(b + 2); t.Add(b); t.Add(b + 2); t.Add(b + 3); }
                    else { t.Add(b); t.Add(b + 2); t.Add(b + 1); t.Add(b); t.Add(b + 3); t.Add(b + 2); }
                }
            }
            var id = Quaternion.identity;
            float crossLen = Mathf.Clamp(len * 0.5f, 0.8f, 1.8f);
            // group the weapons by station (z) and tier (y)
            foreach (var g in pos.GroupBy(q => (Mathf.Round(q.z * 100), Mathf.Round(q.y * 100))))
            {
                var ws = g.ToList();
                float y = ws[0].y, z = ws[0].z;
                int tier = Mathf.RoundToInt((CrossTop(0, dia) - CrossH - BraceH - dia / 2f - y) / TierPitch(dia));
                float top = CrossTop(tier, dia);
                float x0 = ws.Min(q => q.x), x1 = ws.Max(q => q.x);
                float halfW = (x1 - x0) / 2f + dia * 0.32f, xc = (x0 + x1) / 2f;
                // crossbar, with tapered fairing blocks at both ends
                Box(new Vector3(xc, top - CrossH / 2f, z), new Vector3(halfW * 2f, CrossH, crossLen), id);
                foreach (var e in new[] { -1f, 1f })
                    Box(new Vector3(xc, top - CrossH * 0.35f, z + e * (crossLen / 2f + 0.09f)), new Vector3(halfW * 1.6f, CrossH * 0.6f, 0.18f),
                        Quaternion.Euler(e * 14f, 0, 0));
                foreach (var q in ws)
                {
                    float wTop = q.y + dia / 2f;
                    // ejector hook and housing
                    Box(new Vector3(q.x, top - CrossH - 0.02f, q.z), new Vector3(0.09f, 0.05f, 0.22f), id);
                    // sway braces: two pairs, angled in onto the weapon's shoulders
                    foreach (var dz in new[] { -crossLen * 0.33f, crossLen * 0.33f })
                        foreach (var sx in new[] { -1f, 1f })
                        {
                            var a = new Vector3(q.x + sx * dia * 0.42f, top - CrossH, q.z + dz);
                            var b = new Vector3(q.x + sx * dia * 0.25f, wTop - dia * 0.06f, q.z + dz);
                            Box((a + b) / 2f, new Vector3(0.035f, (a - b).magnitude + 0.01f, 0.05f),
                                Quaternion.FromToRotation(Vector3.up, a - b));
                        }
                }
                if (tier == 0)          // adapter block up to the beam
                    Box(new Vector3(xc, top / 2f, z), new Vector3(0.24f, Mathf.Abs(top) + 0.01f, crossLen * 0.6f), id);
                else                    // side posts up past the tiers above to the beam
                    foreach (var sx in new[] { -1f, 1f })
                        foreach (var dz in new[] { -crossLen * 0.4f, crossLen * 0.4f })
                            Box(new Vector3(xc + sx * (halfW - 0.03f), top / 2f, z + dz), new Vector3(0.05f, Mathf.Abs(top), 0.05f), id);
            }
            var m = new Mesh { name = key + "_rack" };
            m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds();
            return m;
        }

        // ------------------------------------------------------------------ tail turret (B-52H)
        // The B-52H's tail armament, an optional station (the B-52J has none: the guns came off from late 1991): the
        // M61A1 20 mm six-barrel cannon, aimed by the AN/ASG-21 radar fire-control system and worked by the gunner from
        // the upper deck. Built on the game's own 20 mm rotary turret mount (turret_20mm_rotary: Turret + Gun, an AI
        // gunner that engages what the aircraft detects, manual aim along the cockpit view when its station is
        // selected), with the model's own barrels (tools/blender_tailgun.py) and an aft-facing firing cone.
        // Round count: 1,242 is the commonly quoted figure (not confirmed from a primary source); 4,000 rounds/min is
        // the M61A1's low rate.
        public const string TailTurretKey = "B52_M61A1_tail";
        const int TailRounds = 1242;
        const float TailRpm = 4000f;
        const float TailCone = 60f;            // half-angle of the coverage cone behind the tail, deg
        const float TailMuzzle = 0.71f;        // barrel tips, m aft of the pivot (blender_tailgun.py)

        /// <summary>The tail turret mount. <paramref name="barrels"/>: the barrels' mesh with its origin on the
        /// turret's pivot; <paramref name="barrelRot"/> and <paramref name="barrelScale"/> place it in the mount's frame
        /// (the mount faces aft: its +Z is the aircraft's -Z).</summary>
        public static ScriptableObject MakeTailTurret(Mesh barrels, Quaternion barrelRot, Vector3 barrelScale, Action<string> log)
        {
            var srcMount = AssetDatabase.LoadAssetAtPath<ScriptableObject>(DoNotShip + "turret_20mm_rotary_PLACEHOLDER.asset");
            var srcInfo = AssetDatabase.LoadAssetAtPath<ScriptableObject>(DoNotShip + "Gun20mm_Rotary_Turret_PLACEHOLDER.asset");
            var srcPrefab = srcMount ? (GameObject)new SerializedObject(srcMount).FindProperty("prefab").objectReferenceValue : null;
            if (!srcMount || !srcInfo || !srcPrefab) { log("  ! tail turret: donor turret_20mm_rotary missing"); return null; }
            const string key = TailTurretKey;
            const string name = "M61A1 Vulcan 20 mm (B-52H tail turret)";
            const string desc = "The B-52H's tail armament: an M61A1 six-barrel 20 mm cannon aimed by the AN/ASG-21 radar " +
                "fire-control system and worked by the gunner from the upper deck. Engages fighters closing from behind on its " +
                "own, or select it to aim it yourself. The B-52J flies without it: the tail guns came off from 1991.";

            var info = ScriptableObject.CreateInstance(srcInfo.GetType()); EditorUtility.CopySerialized(srcInfo, info);
            info.name = "info_" + key;
            var infoPath = $"{Dir}/info_{key}.asset";
            AssetDatabase.DeleteAsset(infoPath); AssetDatabase.CreateAsset(info, infoPath);
            var isx = new SerializedObject(info);
            isx.FindProperty("weaponName").stringValue = name;
            isx.FindProperty("shortName").stringValue = "M61 TAIL";
            isx.FindProperty("description").stringValue = desc;
            isx.ApplyModifiedPropertiesWithoutUndo();

            var go = (GameObject)PrefabUtility.InstantiatePrefab(srcPrefab);
            PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            go.name = key;
            Transform Kid(string n) => go.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == n);
            var turretT = Kid("turret"); var gunT = Kid("gun"); var muzzleT = Kid("muzzle"); var barrelT = Kid("barrel");
            if (!turretT || !gunT || !muzzleT || !barrelT) { Object.DestroyImmediate(go); log("  ! tail turret: donor layout changed (turret/gun/muzzle/barrel)"); return null; }

            // Visuals: the donor's turret head and gun body go; the boot they sit in is the hull's (it stays on the tail).
            foreach (var t in new[] { turretT, gunT })
            {
                Object.DestroyImmediate(t.GetComponent<MeshRenderer>());
                Object.DestroyImmediate(t.GetComponent<MeshFilter>());
            }
            var colorable = go.GetComponent(T("ColorableMount"));
            if (colorable) Object.DestroyImmediate(colorable);     // nothing left to paint (Hardpoint looks for it with TryGetComponent)
            gunT.localPosition = Vector3.zero;                       // elevation pivot = traverse pivot = the boot's centre
            muzzleT.localPosition = new Vector3(0f, 0f, TailMuzzle);
            muzzleT.localRotation = Quaternion.identity;
            barrelT.localPosition = Vector3.zero;                    // spun by the Gun round its local Z: the barrels' axis
            barrelT.localRotation = barrelRot;
            barrelT.localScale = barrelScale;
            barrelT.GetComponent<MeshFilter>().sharedMesh = barrels;
            barrelT.GetComponent<MeshRenderer>().sharedMaterial = PaintMaterial("B52_GunMetal", "gunmetal", new Color(0.16f, 0.16f, 0.17f, 1f), new Color(0.8f, 0.8f, 0.8f, 0.55f));

            // One firing cone straight aft; the donor's (a chin turret's: forward-down, with up and down exclusions) go.
            foreach (var n in new[] { "firingCone_positiveForward", "firingCone_negativeDown", "firingCone_negativeUp" })
            { var c = Kid(n); if (c) Object.DestroyImmediate(c.gameObject); }
            var cone = new GameObject("firingCone_aft").transform;
            cone.SetParent(go.transform, false);

            var turret = turretT.GetComponent(T("Turret"));
            var ts = new SerializedObject(turret);
            ts.FindProperty("targetAcquisitionMode").enumValueIndex = 0;   // parentUnitTargetDetector: what the B-52 detects
            ts.FindProperty("traverseRange").floatValue = TailCone;        // +-60 deg either side
            ts.FindProperty("traverseRate").floatValue = 90f;              // radar-slaved: fast
            ts.FindProperty("elevationRate").floatValue = 90f;
            ts.FindProperty("minElevation").floatValue = -TailCone;
            ts.FindProperty("maxElevation").floatValue = TailCone;
            ts.FindProperty("lockTime").floatValue = 0.4f;                 // radar lock-on before the first burst
            var fc = ts.FindProperty("firingCones");
            fc.arraySize = 1;
            var c0 = fc.GetArrayElementAtIndex(0);
            c0.FindPropertyRelative("transform").objectReferenceValue = cone;
            c0.FindPropertyRelative("coneAngle").floatValue = TailCone;
            c0.FindPropertyRelative("exclusion").boolValue = false;
            ts.ApplyModifiedPropertiesWithoutUndo();

            var gun = gunT.GetComponent(T("Gun"));
            var gs = new SerializedObject(gun);
            gs.FindProperty("info").objectReferenceValue = info;
            gs.FindProperty("fireRate").floatValue = TailRpm;
            gs.FindProperty("magazineCapacity").intValue = TailRounds;
            gs.FindProperty("recoilTransform").objectReferenceValue = null;   // the donor's kick would push the barrels out of the boot
            gs.ApplyModifiedPropertiesWithoutUndo();

            var prefabPath = $"{Dir}/{key}.prefab";
            AssetDatabase.DeleteAsset(prefabPath);
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
            Object.DestroyImmediate(go);

            var mount = ScriptableObject.CreateInstance(srcMount.GetType());
            EditorUtility.CopySerialized(srcMount, mount);
            mount.name = key;
            var so = new SerializedObject(mount);
            so.FindProperty("prefab").objectReferenceValue = prefab;
            so.FindProperty("jsonKey").stringValue = key;
            so.FindProperty("info").objectReferenceValue = info;
            so.FindProperty("mountName").stringValue = $"M61A1 tail turret ({TailRounds:N0} rounds, B-52H)";
            so.FindProperty("ammo").intValue = TailRounds;
            so.FindProperty("turret").boolValue = true;
            so.FindProperty("colorable").boolValue = false;
            so.FindProperty("mass").floatValue = TailRounds * 0.30f;     // 20 mm rounds with links
            so.FindProperty("emptyMass").floatValue = 550f;              // gun, drive, ammunition can and ASG-21 electronics
            so.FindProperty("drag").floatValue = 0f; so.FindProperty("emptyDrag").floatValue = 0f;   // already part of the tail cone
            so.FindProperty("RCS").floatValue = 0f; so.FindProperty("emptyRCS").floatValue = 0f;
            so.FindProperty("disabled").boolValue = false;
            so.ApplyModifiedPropertiesWithoutUndo();
            var path = $"{Dir}/{key}.asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(mount, path);
            log($"  tail turret {key}: {TailRounds} rounds at {TailRpm} rpm, +-{TailCone} deg cone, barrels {barrels.vertexCount} vertices");
            return mount;
        }

        // ---- The weapons' own models (WP8): tools/blender_weapons.py and tools/blender_weapon_imports.py write
        // WeaponModels/<code>.fbx ("flight" mesh, and "stowed" where the wings fold for carriage) and its texture.
        const string ModelDir = "Assets/Blueprinter/Mods/B52/WeaponModels";
        static readonly Dictionary<string, (Mesh flight, Mesh stowed)> modelCache = new Dictionary<string, (Mesh, Mesh)>();
        static readonly Dictionary<string, Material> weaponMats = new Dictionary<string, Material>();

        static (Mesh flight, Mesh stowed) WeaponModel(string code)
        {
            if (modelCache.TryGetValue(code, out var c)) return c;
            var path = $"{ModelDir}/{code}.fbx";
            var imp = AssetImporter.GetAtPath(path) as ModelImporter;
            if (imp == null) return modelCache[code] = (null, null);
            if (!imp.bakeAxisConversion || imp.materialImportMode != ModelImporterMaterialImportMode.None || imp.importAnimation || !imp.isReadable)
            {
                imp.isReadable = true;                                   // BodyDiameter reads the vertices
                imp.useFileScale = true; imp.globalScale = 1f; imp.bakeAxisConversion = true;
                imp.materialImportMode = ModelImporterMaterialImportMode.None; imp.importAnimation = false;
                imp.animationType = ModelImporterAnimationType.None; imp.importNormals = ModelImporterNormals.Import;
                imp.SaveAndReimport();
            }
            var meshes = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Mesh>().ToList();
            Mesh M(string n) => meshes.FirstOrDefault(m => m.name == n || m.name.StartsWith(n));
            return modelCache[code] = (M("flight") ?? meshes.FirstOrDefault(), M("stowed"));
        }

        /// <summary>The body's diameter over the middle 60% of its length (a plain cylinder has vertices only at its
        /// ends, which the middle third can miss), so tail fins and
        /// strakes don't count (racks pack bodies; real fins sit between their neighbours).</summary>
        static float BodyDiameter(Mesh mesh)
        {
            // Radius of every vertex over the middle 60%, the 90th percentile, so the few vertices of strakes and seams
            // (tools/blender_weapons.py) don't count as body. The suspension lugs are left out by place, on the top
            // centre line: they raised the bounds' centre, and every radius with it, and the CBU and M117 racks came
            // out 10% too wide and hung below the doors.
            var b = mesh.bounds;
            var mid = mesh.vertices.Where(v => Mathf.Abs(v.z - b.center.z) < b.size.z * 0.3f &&
                                               !(Mathf.Abs(v.x - b.center.x) < 0.03f && v.y > b.center.y)).ToList();
            if (mid.Count <= 8) return Mathf.Max(b.size.x, b.size.y);
            float cy = (mid.Min(v => v.y) + mid.Max(v => v.y)) / 2f;
            var r = mid.Select(v => new Vector2(v.x - b.center.x, v.y - cy).magnitude).OrderBy(x => x).ToList();
            return 2f * r[(int)(r.Count * 0.9f)];
        }

        /// <summary>The game's skin shader with the weapon's texture (its own, or the shared palette).</summary>
        static Material WeaponMaterial(string code)
        {
            var tex = new[] { "png", "jpeg", "jpg" }.Select(e => $"{ModelDir}/{code}_tex.{e}").FirstOrDefault(p => System.IO.File.Exists(p))
                      ?? $"{ModelDir}/weapon_palette.png";
            if (weaponMats.TryGetValue(tex, out var have) && have) return have;
            var ti = (TextureImporter)AssetImporter.GetAtPath(tex);
            bool palette = tex.EndsWith(".png") && new System.IO.FileInfo(tex).Length < 4096;   // a colour atlas: crisp cells
            if (ti != null && palette && (ti.filterMode != FilterMode.Point || ti.mipmapEnabled))
            { ti.filterMode = FilterMode.Point; ti.mipmapEnabled = false; ti.SaveAndReimport(); }
            var mat = PaintMaterial("B52_Weapon_" + System.IO.Path.GetFileNameWithoutExtension(tex), "weapon",   // one set of filler maps for all
                                    Color.white, new Color(0.25f, 0.25f, 0.25f, 0.42f));
            var col = AssetDatabase.LoadAssetAtPath<Texture2D>(tex);
            mat.SetTexture("_Basecolor", col); mat.SetTexture("_Livery", col); mat.SetTexture("_BasecolorDmg", col);
            EditorUtility.SetDirty(mat);
            return weaponMats[tex] = mat;
        }

        /// <summary>Hide the game munition's own meshes on <paramref name="root"/> and put the weapon's model where they
        /// were (its middle on theirs), at real size whatever <paramref name="scale"/> the munition was given.</summary>
        static void SwapModel(GameObject root, Mesh mesh, Material mat, float scale)
        {
            var rs = root.GetComponentsInChildren<Renderer>(true).Where(r => r is MeshRenderer || r is SkinnedMeshRenderer).ToList();
            Vector3 centre = Vector3.zero;
            if (rs.Count > 0)
            {
                var b = new Bounds(root.transform.InverseTransformPoint(rs[0].bounds.center), Vector3.zero);
                foreach (var r in rs)
                {
                    var wb = r.bounds;
                    for (int i = 0; i < 8; i++)
                        b.Encapsulate(root.transform.InverseTransformPoint(wb.center + Vector3.Scale(wb.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1))));
                    r.enabled = false;
                }
                centre = b.center;
            }
            var child = new GameObject("B52_model");
            child.transform.SetParent(root.transform, false);
            // The models' noses are at Blender's +Y, which Unity's FBX import puts at -Z whatever the export's axis
            // settings (seen in game: tests/ingame/b52_munition_fit.txt): turned round to face +Z, the munition's forward
            var turn = Quaternion.Euler(0f, 180f, 0f);
            child.transform.localRotation = turn;
            child.transform.localScale = Vector3.one / scale;
            child.transform.localPosition = centre - turn * mesh.bounds.center / scale;
            child.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = child.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat;
        }

        static Material rackMat;
        static Material RackMaterial() =>
            rackMat ? rackMat : rackMat = PaintMaterial("B52_RackPaint", "rack", new Color(0.36f, 0.37f, 0.38f, 1f), new Color(0.35f, 0.35f, 0.35f, 0.38f));

        /// <summary>A plain-colour skin material (the game's aircraft skin shader): <paramref name="metalSmooth"/> R = metal, A = smoothness.</summary>
        static Material PaintMaterial(string matName, string tex, Color colour, Color metalSmooth)
        {
            var path = $"{Dir}/{matName}.mat";
            AssetDatabase.DeleteAsset(path);
            var shader = AssetDatabase.LoadAssetAtPath<Shader>("Assets/Blueprinter/_donotship/Shader/Shader Graphs_AircraftSkin_PLACEHOLDER.shader");
            Texture2D Tex(string name, Color c, bool linear)
            {
                var p = $"{Dir}/{name}.png";
                var tx = new Texture2D(4, 4, TextureFormat.RGBA32, false, linear);
                tx.SetPixels(Enumerable.Repeat(c, 16).ToArray()); tx.Apply();
                System.IO.File.WriteAllBytes(p, tx.EncodeToPNG()); Object.DestroyImmediate(tx);
                AssetDatabase.ImportAsset(p);
                var ti = (TextureImporter)AssetImporter.GetAtPath(p); ti.sRGBTexture = !linear; ti.SaveAndReimport();
                return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
            }
            var col = Tex(tex + "_colour", colour, false);
            var nrm = Tex(tex + "_normal", new Color(0.5f, 0.5f, 1f, 1f), true);
            var ms = Tex(tex + "_ms", metalSmooth, true);
            var white = Tex(tex + "_white", Color.white, true);
            var mat = new Material(shader) { name = matName };
            mat.SetTexture("_Basecolor", col); mat.SetTexture("_Livery", col); mat.SetTexture("_BasecolorDmg", col);
            mat.SetTexture("_Normal", nrm); mat.SetTexture("_NormalDmg", nrm);
            mat.SetTexture("_Metallic", ms); mat.SetTexture("_AO", white); mat.SetFloat("_HitPoints", 100f);
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }
    }
}
