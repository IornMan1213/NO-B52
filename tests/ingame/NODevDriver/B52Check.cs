using System;
using System.Linq;
using System.Reflection;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using UnityEngine;

namespace NODevDriverB52
{
    /// <summary>"b52check": is the B-52J mod loaded and set up the way a player gets it? One "[TEST] PASS/FAIL" line each.</summary>
    static class B52Check
    {
        internal static void Run(ManualLogSource log, Action<bool, string> test)
        {
            test(Chainloader.PluginInfos.ContainsKey("com.ironman1213.b52systems"), "B52Systems.dll loaded");
            if (Chainloader.PluginInfos.TryGetValue("com.ironman1213.b52systems", out var info))
            {
                var cfg = info.Instance.Config;
                test(cfg.TryGetEntry<bool>("Telemetry", "Enabled", out var tel) && !(bool)tel.DefaultValue, "telemetry is off by default");
                test(info.Instance.GetComponent("HudReadout") != null, "HUD readout is attached");
            }
            var defs = Resources.FindObjectsOfTypeAll<AircraftDefinition>();
            var b52 = defs.FirstOrDefault(d => d.jsonKey == "B52J");
            test(b52 != null, "B52J aircraft definition registered");
            if (b52 != null) log.LogInfo($"  B52J: {b52.unitName}, span {b52.width} m, description: {b52.description}");
            var keys = Resources.FindObjectsOfTypeAll<ScriptableObject>().Select(o => o.name).ToList();
            foreach (var k in new[] { "B52_ADM160B", "B52_ADM160C" })
                test(keys.Contains(k), $"decoy {k} registered");
            int racks = keys.Count(n => n.StartsWith("B52_") && (n.Contains("_bayx") || n.Contains("_hsabx")));
            test(racks >= 60, $"B-52 weapon racks registered ({racks})");
            test(keys.Contains("B52_M61A1_tail"), "B-52H tail turret mount registered (B52_M61A1_tail)");
            var cfgTail = Chainloader.PluginInfos.TryGetValue("com.ironman1213.b52systems", out var pi2) && pi2.Instance.Config.TryGetEntry<bool>("Weapons", "AiTailGun", out var tail) && !(bool)tail.DefaultValue;
            test(cfgTail, "AI B-52Js fly without the tail gun by default (Weapons.AiTailGun off)");
            test(keys.Contains("B52_AGM86C_hsabx4") && !keys.Contains("B52_AGM86C_hsabx6"), "CALCM pylon rack is x4 (payload limit)");
            Munitions(log, test);
            var heavy = Chainloader.PluginInfos.ContainsKey("com.ironman1213.heavyhangar");
            log.LogInfo($"  Heavy Hangar installed: {heavy}");
        }

        /// <summary>Every B-52 rack, as the game sees it after WeaponMount.Initialize: it fires its own B-52 munition
        /// (not the donor's), keeps its name, and weighs the real weight; decoys and the practice bomb carry no warhead.</summary>
        static void Munitions(ManualLogSource log, Action<bool, string> test)
        {
            var racks = Encyclopedia.WeaponLookup.Values.Where(m => m && m.jsonKey != null && m.jsonKey.StartsWith("B52_") &&
                                                                    (m.jsonKey.Contains("_bayx") || m.jsonKey.Contains("_hsabx"))).ToList();
            var yieldField = typeof(Missile).GetField("blastYield", Any);
            var notOwn = new System.Collections.Generic.List<string>();
            var renamed = new System.Collections.Generic.List<string>();
            foreach (var m in racks.OrderBy(m => m.jsonKey))
            {
                var missile = m.info && m.info.weaponPrefab ? m.info.weaponPrefab.GetComponent<Missile>() : null;
                var def = missile ? missile.definition : null;
                string code = m.jsonKey.Substring(4, m.jsonKey.LastIndexOf('_') - 4);
                if (def == null || def.jsonKey != "B52_" + code) notOwn.Add($"{m.jsonKey} ({(def ? def.jsonKey : "none")})");
                if (m.jsonKey.Contains("_hsabx") ? !m.mountName.EndsWith("(HSAB)") : !m.mountName.StartsWith(m.info ? m.info.weaponName : "?")) renamed.Add($"{m.jsonKey} '{m.mountName}'");
                float yield = missile && yieldField != null ? (float)yieldField.GetValue(missile) : -1f;
                log.LogInfo($"  rack {m.jsonKey}: '{m.mountName}', {m.ammo} x {(m.info ? m.info.weaponName : "?")} ({(def ? def.mass : 0):F1} kg), " +
                            $"mount {m.mass:F0} kg, yield {yield}");
            }
            test(racks.Count > 0 && notOwn.Count == 0, notOwn.Count == 0 ? $"all {racks.Count} B-52 racks fire their own munition"
                                                                         : $"racks firing another munition: {string.Join(", ", notOwn)}");
            test(renamed.Count == 0, renamed.Count == 0 ? "B-52 rack names kept" : $"racks renamed by the game: {string.Join(", ", renamed)}");
            WeaponMount R(string k) => Encyclopedia.WeaponLookup.TryGetValue(k, out var x) ? x : null;
            var mk82 = R("B52_MK82_bayx27");
            test(mk82 && Mathf.Abs(mk82.mass - 27 * 227f) < 1f, $"Mk 82 x27 weighs 27 x 227 kg ({(mk82 ? mk82.mass : 0):F0} kg)");
            var sram = R("B52_AGM69_bayx8");
            test(sram && Mathf.Abs(sram.mass - 8 * 1010f) < 1f, $"SRAM x8 weighs 8 x 1,010 kg, not the 2.5 t ballistic missile ({(sram ? sram.mass : 0):F0} kg)");
            foreach (var k in new[] { "B52_ADM160B_hsabx8", "B52_ADM160C_hsabx8", "B52_BDU48_bayx17" })
            {
                var m = R(k);
                var missile = m && m.info && m.info.weaponPrefab ? m.info.weaponPrefab.GetComponent<Missile>() : null;
                float y = missile && yieldField != null ? (float)yieldField.GetValue(missile) : -1f;
                test(missile && y >= 0f && y <= 1f && m.info.blastDamage == 0f, $"{k}: no warhead (yield {y}, info blast {(m && m.info ? m.info.blastDamage : -1)})");
            }
            var calcm = R("B52_AGM86C_bayx8");
            var cm = calcm && calcm.info && calcm.info.weaponPrefab ? calcm.info.weaponPrefab.GetComponent<Missile>() : null;
            float cy = cm && yieldField != null ? (float)yieldField.GetValue(cm) : -1f;
            test(cm && !calcm.info.nuclear && cy > 0f && cy < 10000f, $"CALCM is conventional (yield {cy}, nuclear {(calcm && calcm.info ? calcm.info.nuclear : true)})");
            // Flight of each powered munition (WP12): top speed at 8 km and at sea level, burn time, and the powered range
            // at the 8 km speed, against the range the AI launches from
            var topSpeed = Method(typeof(Missile), "GetTopSpeed", log);
            var motorsF = typeof(Missile).GetField("motors", Any);
            foreach (var m in racks.GroupBy(r => r.info).Select(g => g.First()).OrderBy(r => r.jsonKey))
            {
                var mis = m.info && m.info.weaponPrefab ? m.info.weaponPrefab.GetComponent<Missile>() : null;
                var ms = mis && motorsF != null ? motorsF.GetValue(mis) as Array : null;
                if (ms == null || ms.Length == 0 || topSpeed == null) continue;
                var last = ms.GetValue(ms.Length - 1);
                float burn = (float)last.GetType().GetField("burnTime", Any).GetValue(last);
                float vHigh = (float)topSpeed.Invoke(mis, new object[] { 8000f, 8000f }), vLow = (float)topSpeed.Invoke(mis, new object[] { 0f, 0f });
                float y = yieldField != null ? (float)yieldField.GetValue(mis) : -1f;
                log.LogInfo($"  flight {m.info.weaponName}: top speed {vHigh:F0} m/s at 8 km, {vLow:F0} m/s at sea level; burn {burn:F0} s, " +
                            $"powered range {vHigh * burn / 1000f:F0} km; AI range {m.info.targetRequirements.maxRange / 1000f:F0} km; yield {y / 1e6f:F3} kt");
            }
            // AI B-52s: a decoy aimed at a unit mustn't count as an attack on it (B52Systems.DecoysAreNotAttacks)
            var tic = Method(typeof(Missile), "TargetIDChanged", log);
            var owners = tic == null ? null : HarmonyLib.Harmony.GetPatchInfo(tic)?.Postfixes.Select(p => p.PatchMethod.DeclaringType?.FullName).ToList();
            test(owners != null && owners.Contains("B52Systems.DecoysAreNotAttacks"),
                 $"decoys don't count as attacks: Missile.TargetIDChanged postfixes {(owners == null ? "none" : string.Join(", ", owners))}");
            var sc = Method(typeof(OpticalSeekerCruiseMissile), "SlowChecks", log);
            var pre = sc == null ? null : HarmonyLib.Harmony.GetPatchInfo(sc)?.Prefixes.Select(p => p.PatchMethod.DeclaringType?.FullName).ToList();
            test(pre != null && pre.Contains("B52Systems.DecoysFlyWithoutTarget"),
                 $"decoys fly on without a target: OpticalSeekerCruiseMissile.SlowChecks prefixes {(pre == null ? "none" : string.Join(", ", pre))}");
        }

        const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        // the method declared on that type (game 0.35 has more than one of some names: GetMethod threw AmbiguousMatchException)
        static MethodInfo Method(Type t, string name, ManualLogSource log)
        {
            var all = t.GetMethods(Any).Where(m => m.Name == name).ToArray();
            if (all.Length > 1) log.LogInfo($"  {t.Name}.{name}: {all.Length} methods: {string.Join("; ", all.Select(m => m.DeclaringType.Name + "(" + string.Join(", ", m.GetParameters().Select(q => q.ParameterType.Name)) + ")"))}");
            return all.FirstOrDefault(m => m.DeclaringType == t) ?? all.FirstOrDefault();
        }
        static Type B52Type(string name) =>
            Chainloader.PluginInfos.TryGetValue("com.ironman1213.b52systems", out var i) ? i.Instance.GetType().Assembly.GetType("B52Systems." + name) : null;

        /// <summary>"b52live": checks on the player's own B-52 while it exists (one PASS/FAIL line each):
        /// the crosswind crab resets for a new aircraft (SY1), one engine sound per pod (SD1), and the altimeter's
        /// three pointers match the altitude (CK1). The fans (EX11) are sampled by the driver over a second.</summary>
        internal static void Live(Aircraft ac, ManualLogSource log, Action<bool, string> test)
        {
            // SY1: CrabSelected outlives the aircraft (static); GearSystem must zero it when its owner isn't this aircraft
            var gear = B52Type("GearSystem");
            var crab = gear?.GetField("CrabSelected", Any); var owner = gear?.GetField("crabOwner", Any);
            if (crab == null || owner == null) test(false, "crab reset: GearSystem fields not found");
            else { owner.SetValue(null, null); crab.SetValue(null, 10f); pendingCrabCheck = (crab, Time.frameCount); }

            // Every particle effect has a material the game can draw (the tyre dust had none: pink squares on dirt)
            var bad = ac.GetComponentsInChildren<ParticleSystemRenderer>(true)
                .Where(r => r.sharedMaterial == null || r.sharedMaterial.shader == null || !r.sharedMaterial.shader.isSupported)
                .Select(r => $"{r.name} ({(r.sharedMaterial ? r.sharedMaterial.name : "no material")} / {(r.sharedMaterial && r.sharedMaterial.shader ? r.sharedMaterial.shader.name : "no shader")})").ToList();
            foreach (var m in Resources.FindObjectsOfTypeAll<Material>().Where(m => bad.Any(b => b.Contains("(" + m.name + " "))))
                log.LogInfo($"  loaded material {m.name}: shader {(m.shader ? m.shader.name + (m.shader.isSupported ? "" : " (not supported)") : "none")}, instance {m.GetInstanceID()}");
            test(bad.Count == 0, bad.Count == 0 ? "particle effects all have a working material"
                                                : $"particle effects without a working material: {string.Join(", ", bad)}");

            // SD1: two turbofans per pod, only the first one's turbine loop audible
            var fans = ac.GetComponentsInChildren<Turbofan>(true);
            var spool = typeof(Turbofan).GetField("turbineSpoolAudio", Any);
            if (spool != null)
            {
                // Game 0.35: a spool and an intake source per engine; the game sets both volumes every frame from
                // turbineAudioVolume (0 on the second engine of each pod) and the RPM, and the pitch from the base pitch.
                float F(Turbofan f, string field) => (float)typeof(Turbofan).GetField(field, Any).GetValue(f);
                var loud = fans.Where(f => F(f, "turbineAudioVolume") > 0f).ToList();
                var intakes = fans.Select(f => typeof(Turbofan).GetField("turbineIntakeAudio", Any).GetValue(f) as AudioSource).ToList();
                bool own = fans.All(f => spool.GetValue(f) as AudioSource != null) && intakes.All(a => a != null) && intakes.Distinct().Count() == fans.Length;
                var playing = loud.Select(f => spool.GetValue(f) as AudioSource).Where(s => s != null && s.isActiveAndEnabled && s.volume > 0f).ToList();
                bool running = fans.Any(f => F(f, "currentRPM") > 1f);
                log.LogInfo($"  engines {fans.Length}, with a turbine sound {loud.Count}: base pitch {string.Join(", ", loud.Select(f => F(f, "turbineAudioBasePitch").ToString("F2")))}; " +
                            $"own spool and intake sources {own}; ignition {ac.Ignition}, N1 {string.Join(", ", fans.Select(f => F(f, "currentRPM").ToString("F0")))}; " +
                            $"running {running}, audible now {playing.Count}: pitch {string.Join(", ", playing.Select(s => s.pitch.ToString("F2")))}");
                test(fans.Length == 8 && loud.Count == 4 && own && loud.Select(f => Mathf.Round(F(f, "turbineAudioBasePitch") * 100)).Distinct().Count() == 4,
                     $"engine sound: {loud.Count} turbine sounds for {fans.Length} engines, each pod pitched differently");
                if (running) test(playing.Count == loud.Count, $"engine sound: {playing.Count} of {loud.Count} turbine sounds audible with the engines running");
            }
            else
            {
                var audible = fans.Select(f => typeof(Turbofan).GetField("turbineAudio", Any)?.GetValue(f) as AudioSource)
                                  .Where(a => a != null && a.volume > 0f).ToList();
                log.LogInfo($"  engines {fans.Length}, audible turbine loops {audible.Count}: pitch {string.Join(", ", audible.Select(a => a.pitch.ToString("F2")))}");
                test(fans.Length == 8 && audible.Count == 4 && audible.Select(a => Mathf.Round(a.pitch * 100)).Distinct().Count() == 4,
                     $"engine sound: {audible.Count} turbine loops for {fans.Length} engines, each pod pitched differently");
            }

            // Game 0.35: the HUD's terrain-warning readout needs the aircraft's CockpitWarningLights (without them the
            // B-52's start-up threw on spawn: no fuel, no weapons, engines off)
            var cwlField = typeof(Aircraft).GetField("cockpitWarningLights", Any);
            if (cwlField != null)
            {
                var cwl = cwlField.GetValue(ac) as Component;
                var lamp = cwl != null ? cwl.GetType().GetField("terrainWarningRenderer", Any)?.GetValue(cwl) as Renderer : null;
                test(cwl != null && lamp != null, $"terrain warning: CockpitWarningLights {(cwl != null ? "on " + cwl.name : "missing")}, lamp {(lamp != null ? lamp.name : "missing")}");
                float fuel = ac.GetFuelLevel();
                test(fuel > 0.05f, $"spawned with fuel (level {fuel:F2})");
            }

            // CK1: needles turned from their rest pose by the angle the altitude calls for
            var inst = ac.GetComponentInChildren(B52Type("Instruments"), true);
            if (inst == null) { test(false, "altimeter: Instruments not found"); return; }
            float ft = ac.transform.position.GlobalY() * 3.28084f;            // as Instruments does
            string Needle(string field, string rest, float expected)
            {
                var t = B52Type("Instruments").GetField(field, Any)?.GetValue(inst) as Transform;
                var q0 = (Quaternion)(B52Type("Instruments").GetField(rest, Any)?.GetValue(inst) ?? Quaternion.identity);
                if (t == null) return $"{field} missing";
                float got = Quaternion.Angle(q0, t.localRotation), want = Mathf.Min(expected, 360f - expected);
                okNeedles &= Mathf.Abs(got - want) < 3f;
                return $"{field} {got:F0} (want {want:F0})";
            }
            okNeedles = true;
            var line = string.Join(", ", Needle("alt", "alt0", Mathf.Repeat(ft, 1000f) / 1000f * 300f),
                                         Needle("alt1k", "alt1k0", Mathf.Repeat(ft, 10000f) / 10000f * 300f),
                                         Needle("alt10k", "alt10k0", Mathf.Clamp(ft, 0f, 100000f) / 100000f * 300f));
            test(okNeedles, $"altimeter at {ft:F0} ft: {line}");
        }
        static bool okNeedles;
        static (FieldInfo field, int frame)? pendingCrabCheck;

        /// <summary>Called every frame by the driver: the crab check's answer, a few frames after "b52live" set it up.</summary>
        internal static void Tick(Action<bool, string> test)
        {
            if (pendingCrabCheck is var (field, frame) && Time.frameCount > frame + 5)
            {
                float v = (float)field.GetValue(null);
                test(v == 0f, $"crab reset: a crab set in another aircraft is cleared for this one ({v:F0} deg now)");
                pendingCrabCheck = null;
            }
        }
    }
}
