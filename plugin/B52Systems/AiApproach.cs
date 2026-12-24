using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace B52Systems
{
    /// <summary>
    /// A B-52-like approach speed for AI-flown B-52s. The game's AI flies the pattern at the aircraft's corner speed plus
    /// 2 m/s per 100 m from the pattern point, and the final turn and approach at landing speed plus 1.5 m/s per 100 m
    /// from touchdown: about 200 m/s 10 km out. A light jet sheds that on short final; a clean 200 t B-52 at idle
    /// doesn't, so AI B-52s reached the runway at 400 km/h, porpoising, and broke up (tests/ingame/b52_ai.txt).
    /// After the game's AI has set its inputs, this resets the throttle of an AI B-52 to hold the real B-52's profile:
    /// at most ApproachCap in the pattern, easing from about 115 m/s 10 km out to the approach speed (RefFactor over
    /// landing speed) at the runway, and gear down once on final and slow enough (the real crew lowers it early for the
    /// drag). Once lined up it goes around when the approach can't be saved (GoAroundCheck). Only B-52s,
    /// only these three approach modes; the game's own touchdown, rollout and go-around are untouched (AimFlightPath flies the flare).
    /// </summary>
    [HarmonyPatch(typeof(AIPilotLandingState), "RunMode")]
    internal static class AiApproach
    {
        internal const float ApproachCap = 125f, PerMetre = 0.004f, GearSpeed = 140f;
        private const int JoiningPattern = 0, TurningToFinal = 1, StabilizedApproach = 2;

        private static readonly FieldInfo ModeF = AccessTools.Field(typeof(AIPilotLandingState), "landingMode");
        private static readonly FieldInfo UsageF = AccessTools.Field(typeof(AIPilotLandingState), "runwayUsage");
        private static readonly FieldInfo SpeedF = AccessTools.Field(typeof(AIPilotLandingState), "adjustedLandingSpeed");
        private static readonly FieldInfo ParamsF = AccessTools.Field(typeof(AIPilotLandingState), "aircraftParameters");
        private static readonly FieldInfo AircraftF = AccessTools.Field(typeof(PilotBaseState), "aircraft");
        private static readonly FieldInfo InputsF = AccessTools.Field(typeof(PilotBaseState), "controlInputs");

        internal static float Target;   // last target speed, for the test driver
        private const float MinFinalThrottle = 0.08f;   // keeps the airbrake (the spoilers) shut on final
        // Approach speed: landing speed plus 15%. At 180 t that's about 80 m/s (155 kt), where 1 g takes about 6.5 deg
        // angle of attack against the 9 deg that full up-elevator holds with the flaps down.
        internal const float RefFactor = 1.15f;
        private const float BrakeMargin = 8f;            // m/s over the approach speed before the speedbrake may open
        private const float FlareHeight = 15f, FlareSink = 0.7f, FlareGain = 0.12f;   // the flare (radar m, m/s, stick per m/s)

        // Go-around. The game's AI never abandons an approach that is too high, too slow or overshot: it pressed on,
        // dived, stalled and hit short, or flew on past the runway (tests/ingame/b52_ai.txt). On the stabilized
        // approach, more than GoAroundLast out, a B-52 goes around (the game's own Aborting_Landing: full power, gear up,
        // climb away, then a new pattern) when it would need a glide steeper than GoAroundGlide to make the touchdown
        // point, when the touchdown point is behind it, when it is under landing speed and sinking hard, or when it isn't
        // lined up with the runway in time (21 Nov: it crossed the centreline at 45 deg 300 m out, 50 m high, and the
        // game's touchdown aim dived it into the ground).
        private const int AbortingLanding = 5;
        private const float GoAroundGlide = 5.5f, GoAroundHighMargin = 15f, GoAroundSink = 8f, GoAroundLast = 150f;
        private const float LineUpDistance = 2000f, LineUpTrack = 20f;   // lined up within 20 deg by 2 km out, near the centreline by 4 km
        private const float LineUpOffset = 25f, LineUpOffsetPerMetre = 0.08f;   // 105 m off 1 km out, 37 m at 150 m
        internal static int GoArounds;                   // for the test driver
        private static readonly MethodInfo SwitchModeM = AccessTools.Method(typeof(AIPilotLandingState), "SwitchMode");

        private static bool GoAroundCheck(AIPilotLandingState s, Aircraft ac, Airbase.Runway.RunwayUsage usage, float d, float h, float fwd, float vLand)
        {
            Vector3 rwy = usage.GetDirection(); rwy.y = 0f;
            Vector3 toTd = usage.GetTouchdownPoint() - ac.GlobalPosition(); toTd.y = 0f;
            string why = null;
            Vector3 vel = ac.rb.velocity; vel.y = 0f;
            Vector3 rwyN = rwy.normalized;
            float cross = Mathf.Abs(Vector3.Dot(-toTd, Vector3.Cross(Vector3.up, rwyN)));
            float track = vel.sqrMagnitude > 1f ? Mathf.Abs(Vector3.SignedAngle(rwyN, vel, Vector3.up)) : 0f;
            if (h > d * Mathf.Tan(GoAroundGlide * Mathf.Deg2Rad) + GoAroundHighMargin)
                why = $"{h:F0} m up {d:F0} m out, too high to land";
            else if (d < 2f * LineUpDistance && cross > LineUpOffset + LineUpOffsetPerMetre * d || d < LineUpDistance && track > LineUpTrack)
                why = $"not lined up {d:F0} m out: {cross:F0} m off the centreline, tracking {track:F0} deg off the runway";
            else if (Vector3.Dot(toTd, rwy) < 0f && ac.radarAlt > 20f)
                why = $"past the touchdown point {ac.radarAlt:F0} m up";
            else if (fwd < vLand && -ac.rb.velocity.y > GoAroundSink && ac.radarAlt > 30f)
                why = $"{fwd:F0} m/s, sinking at {-ac.rb.velocity.y:F0} m/s";
            if (why == null || SwitchModeM == null) return false;
            try { SwitchModeM.Invoke(s, new[] { System.Enum.ToObject(SwitchModeM.GetParameters()[0].ParameterType, AbortingLanding) }); }
            catch (System.Exception e) { Plugin.Log.LogWarning($"B-52J AI go-around failed: {e.Message}"); return false; }
            GoArounds++;
            Plugin.Log.LogInfo($"B-52J AI go-around: {why}");
            return true;
        }

        private static bool OnFinalNow(AIPilotLandingState s, int mode) =>
            mode == StabilizedApproach || (mode == TurningToFinal && ReachedF != null && ReachedF.GetValue(s) is bool r && r);
        private static readonly FieldInfo ReachedF = AccessTools.Field(typeof(AIPilotLandingState), "reachedFinal");
        private static float nextLog;

        /// <summary>Approach speed at distance d (m) from touchdown, for a landing speed vLand.</summary>
        internal static float TargetSpeed(float vLand, float d) => Mathf.Min(vLand + PerMetre * Mathf.Max(d - 500f, 0f), ApproachCap);

        /// <summary>Set while an AI B-52 flies its final turn or approach, for <see cref="AimFlightPath"/>.</summary>
        internal static Aircraft Approaching;
        internal static bool OnFinal;                 // lined up (reachedFinal, or the stabilized approach)
        internal static bool FinalTurn;               // in the final turn, not lined up yet
        internal static GlobalPosition Touchdown;
        internal static Vector3 RunwayDir;            // the landing direction, level

        private static void Prefix(AIPilotLandingState __instance)
        {
            Approaching = null;
            if (ModeF == null || AircraftF == null || UsageF == null) return;
            var ac = AircraftF.GetValue(__instance) as Aircraft;
            if (!Plugin.IsB52(ac)) return;
            int mode = System.Convert.ToInt32(ModeF.GetValue(__instance));
            if (mode != JoiningPattern && mode != TurningToFinal && mode != StabilizedApproach) return;
            try
            {
                var u = (Airbase.Runway.RunwayUsage)UsageF.GetValue(__instance);
                Touchdown = u.GetTouchdownPoint();
                RunwayDir = u.GetDirection(); RunwayDir.y = 0f; RunwayDir.Normalize();
            }
            catch { return; }
            OnFinal = mode == StabilizedApproach || (mode == TurningToFinal && ReachedF != null && ReachedF.GetValue(__instance) is bool r && r);
            FinalTurn = mode == TurningToFinal && !OnFinal;
            Approaching = ac;
        }

        /// <summary>Debug (Plugin.LogAiApproach): where the pitching moment comes from. Centre of mass, attitude, angle of
        /// attack, the fly-by-wire's pitch-rate demand and the actual rate, and each aero part's moment about the CoM
        /// (nose-up positive), largest first.</summary>
        private static void LogPitchBalance(Aircraft ac)
        {
            var rb = ac.rb; var t = ac.transform;
            var com = rb.worldCenterOfMass;
            var lc = t.InverseTransformPoint(com);
            var v = t.InverseTransformDirection(rb.velocity);
            float aoa = Mathf.Atan2(-v.y, v.z) * Mathf.Rad2Deg;
            float pitch = Mathf.Asin(Mathf.Clamp(t.forward.y, -1f, 1f)) * Mathf.Rad2Deg;
            var fbw = ac.GetControlsFilter()?.GetFlyByWire();
            var parts = new System.Collections.Generic.List<(string n, float m)>();
            float total = 0f;
            foreach (var p in ac.GetComponentsInChildren<AeroPart>())
            {
                if (p.rb != rb) continue;
                var f = AeroCentres.Force(p);
                float m = Vector3.Dot(Vector3.Cross(AeroCentres.WorldAC(p) - com, f), -t.right);   // nose-up positive
                total += m;
                if (Mathf.Abs(m) > 2e4f) parts.Add((p.name, m));
            }
            parts.Sort((a, b) => Mathf.Abs(b.m).CompareTo(Mathf.Abs(a.m)));
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < Mathf.Min(10, parts.Count); i++) sb.Append($" {parts[i].n} {parts[i].m / 1e6f:+0.00;-0.00}");
            Plugin.Log.LogInfo($"B-52J AI pitch: CoM z {lc.z:F2} y {lc.y:F2}, pitch {pitch:F1}, AoA {aoa:F1}, " +
                               $"rate {(fbw != null ? fbw.GetPitchAngVel() : 0f):F3} (want {(fbw != null ? fbw.GetTargetPitchAngVel() : 0f):F3}), " +
                               $"aero moment {total / 1e6f:+0.00;-0.00} MN.m:{sb}");
        }

        private static void Postfix(AIPilotLandingState __instance)
        {
            Approaching = null;
            if (ModeF == null || UsageF == null || AircraftF == null || InputsF == null) return;
            var ac = AircraftF.GetValue(__instance) as Aircraft;
            if (!Plugin.IsB52(ac) || ac.disabled) return;
            int mode = System.Convert.ToInt32(ModeF.GetValue(__instance));
            if (mode != JoiningPattern && mode != TurningToFinal && mode != StabilizedApproach) return;
            var inputs = InputsF.GetValue(__instance) as ControlInputs;
            var par = ParamsF?.GetValue(__instance) as AircraftParameters;
            if (inputs == null || par == null) return;

            float vLand = SpeedF != null ? (float)SpeedF.GetValue(__instance) : par.landingSpeed;
            Airbase.Runway.RunwayUsage usage;
            try { usage = (Airbase.Runway.RunwayUsage)UsageF.GetValue(__instance); } catch { return; }
            if (usage.Runway == null) return;
            var td = usage.GetTouchdownPoint();
            float d = FastMath.Distance(td, ac.GlobalPosition());
            float h0 = ac.GlobalPosition().y - td.y;                       // height above the touchdown point
            Target = mode == JoiningPattern ? ApproachCap : TargetSpeed(vLand * RefFactor, d);
            float fwd = Vector3.Dot(ac.transform.forward, ac.rb.velocity);
            if (Plugin.LogAiApproach != null && Plugin.LogAiApproach.Value && Time.time >= nextLog)
            {
                nextLog = Time.time + 2f;
                Vector3 rwy = usage.GetDirection(); rwy.y = 0f; rwy.Normalize();
                Vector3 vel = ac.rb.velocity; vel.y = 0f;
                Vector3 off = ac.GlobalPosition() - td; off.y = 0f;
                float track = Vector3.SignedAngle(rwy, vel, Vector3.up);                    // + : right of the runway course
                float cross = Vector3.Dot(off, Vector3.Cross(Vector3.up, rwy));             // + : right of the centreline
                float bank = Vector3.SignedAngle(Vector3.ProjectOnPlane(Vector3.up, ac.transform.forward),
                                                 ac.transform.up, ac.transform.forward);      // + : left wing up
                Plugin.Log.LogInfo($"B-52J AI approach: mode {mode}, final {ReachedF?.GetValue(__instance)}, {d:F0} m to touchdown, {h0:F0} m above it " +
                                   $"(3 deg path {0.05f * d:F0} m), {ac.speed:F0} m/s (target {Target:F0}), climb {ac.rb.velocity.y:F1} m/s, " +
                                   $"pitch input {inputs.pitch:F2}, throttle {inputs.throttle:F2}, bank {bank:F0}, track {track:F0} deg off the runway, " +
                                   $"{cross:F0} m off the centreline, aim {AimFlightPath.LastGamma:F1} deg, turn aim {AimFlightPath.LastTurn:F1} deg");
                LogPitchBalance(ac);
            }
            // Lined up in the final turn as well: the game doesn't always move on to its stabilized approach, and one B-52
            // flew on over the runway in its final turn and away down the runway heading at full power (21 Nov).
            if (OnFinalNow(__instance, mode) && d > GoAroundLast && GoAroundCheck(__instance, ac, usage, d, h0, fwd, vLand)) return;
            // In the pattern, and in the game's own flare and touchdown (the last 400 m), only ever slower than the game
            // asks for. In the final turn and on final, this holds the B-52's approach speed, a margin over its landing
            // speed (RefFactor): at the game's own landing speed (69-72 m/s) it flew at the angle of attack full
            // up-elevator can hold, with nothing left to correct a sink with, and every correction ended in a 10-20 m/s
            // sink (tests/ingame/b52_ai.txt). Below the glide path (under 70% of a 3 deg path's height) the more power of
            // the two, so a low, slow B-52 can power out.
            bool low = mode != JoiningPattern && h0 < 0.7f * 0.05f * d;
            float throttle = Mathf.Clamp((Target + 5f - fwd) * 0.1f, 0f, par.cruiseThrottle);
            bool shortFinal = mode == StabilizedApproach && d <= AimFlightPath.HandBack;
            if (mode == JoiningPattern || shortFinal) { if (!low) inputs.throttle = Mathf.Min(inputs.throttle, throttle); }
            else inputs.throttle = low ? Mathf.Max(inputs.throttle, throttle) : throttle;
            // On final, more than 400 m out: never quite idle, and power for the glide path. At exactly zero throttle the
            // game opens the airbrake, which on the B-52 is the spoilers: raised together they dump lift, and with full
            // nose-up stick it still came down at 11-14 m/s (a 10 deg glide) and hit 800 m short. A sink faster than the
            // 3 deg path (plus 2 m/s) adds power.
            // Short final (the game's own flare and touchdown, the last 400 m): it cuts the throttle to zero, which opens
            // the spoilers and dumps lift just before the wheels touch; the B-52 dropped onto the runway and broke its
            // wings. Until touchdown, keep the spoilers shut and add power against a sink over 3 m/s.
            if (mode == StabilizedApproach && d <= AimFlightPath.HandBack && ac.radarAlt > 0.5f)
            {
                float sinkExtra = Mathf.Clamp((-ac.rb.velocity.y - 3f) * 0.1f, 0f, 0.5f);
                inputs.throttle = Mathf.Clamp(Mathf.Max(inputs.throttle, MinFinalThrottle) + sinkExtra, 0f, par.cruiseThrottle);
            }
            // Fast, and not below the glide path: the speedbrake (the spoilers) may open, as the real crew sets airbrakes on
            // the approach. Without it a B-52 at 8% power on a 3 deg glide didn't slow: it came down final 25 m/s fast
            // (21 Nov). Only when fast: opened at approach speed they dumped the lift the B-52 was flying on, and it sank
            // at 20+ m/s with full nose-up elevator.
            bool brake = !low && fwd > Target + BrakeMargin;
            if (mode != JoiningPattern && !shortFinal && !brake)
            {
                float extra = 0f;
                if (OnFinalNow(__instance, mode))
                {
                    float pathSink = ac.speed * Mathf.Tan(3f * Mathf.Deg2Rad) + 2f;
                    extra = Mathf.Clamp((-ac.rb.velocity.y - pathSink) * 0.06f, 0f, 0.6f);
                }
                inputs.throttle = Mathf.Clamp(Mathf.Max(inputs.throttle, MinFinalThrottle) + extra, 0f, par.cruiseThrottle);
            }
            // The flare. In the last 400 m the game's touchdown sets the stick itself, aimed at the touchdown point: arriving
            // 16 m above the path it pushed (-0.1 to -0.17), pitched to -4 deg and hit nose first at 6-8 m/s sink, twice
            // (21 Nov). Instead the stick holds a sink rate: the 3 deg path's (a little more when high), easing from
            // FlareHeight down to FlareSink at the wheels. The fly-by-wire turns the stick into a pitch rate. (The game's
            // AutoAim has applied its own inputs already; the controls take these when the AI's inputs are read next.)
            if (shortFinal && ac.radarAlt > 0.3f)
            {
                float pathSink = ac.speed * Mathf.Tan(3f * Mathf.Deg2Rad);
                float high = h0 - d * Mathf.Tan(3f * Mathf.Deg2Rad);
                float want = Mathf.Clamp(pathSink + 0.05f * high, 1f, 6f);
                if (ac.radarAlt < FlareHeight) want = Mathf.Lerp(FlareSink, want, Mathf.Clamp01((ac.radarAlt - 2f) / (FlareHeight - 2f)));
                // the AI's pitch input is negative nose-up (the first try had it the other way and pushed into the runway)
                inputs.pitch = Mathf.Clamp(-(-ac.rb.velocity.y - want) * FlareGain, -1f, 0.3f);
            }
            if (mode != JoiningPattern && ac.speed < GearSpeed && ac.gearState == LandingGear.GearState.LockedRetracted)
                ac.SetGear(deployed: true);
        }
    }

    /// <summary>
    /// The B-52's glide path. In its final turn the game's AI points the aircraft's nose at the glide path ahead (AutoAim
    /// with aimVelocity off); a slow B-52 with gear and flaps down flies 6-9 deg below where its nose points, so that put
    /// it in a 10-14 deg dive, stick held nose-up, into the ground 7 km short. On the stabilized approach the AI chases
    /// glide-path errors with full-stick corrections that a 200 t bomber answers slowly: it swung +-20 m/s and hit short
    /// (tests/ingame/b52_ai.txt). For a B-52 lined up on final, more than 400 m out, this aims the flight path (as the
    /// game does on the approach) along the runway course at a 3 deg descent, corrected gently for height error and kept
    /// between 4.5 deg down (about 7 m/s sink at approach speed) and 2 deg up: gently, because while the aircraft
    /// banks the game's AutoAim scales its pitch correction down to a tenth, so a dive begun in a turn can't be stopped. It also flies the flare (below FlareHeight); the game's touchdown and rollout are untouched.
    /// </summary>
    [HarmonyPatch(typeof(AutopilotPlane), nameof(AutopilotPlane.AutoAim))]
    internal static class AimFlightPath
    {
        private const float Glide = 3f, MinGamma = -5f, MaxGamma = 2f, HighPerMetre = 0.03f, LowPerMetre = 0.05f;
        internal const float HandBack = 400f, HighBand = 60f;
        private const float SteepGamma = -6.5f;
        private const float FlareHeight = 15f, FlareGamma = -0.5f;
        // The pattern's bank limit. The game lets the AI bank up to 135 deg in the pattern and the final turn; a B-52 rolls
        // slowly and overbanked, and pulling in a steep bank only tightened a spiral dive (full nose-up stick at 38 m/s
        // sink, into the ground 7 km out). Heavy bombers fly the pattern at 30 deg at most.
        private const float MaxBank = 30f;
        // How far ahead the height error is taken (s): from the final turn on, the glide path's height error is the one
        // Lead seconds on. Taken as it stood, a 200 t bomber's late answer to each correction swung the climb rate
        // -24..+9 m/s in the final turn and -14..+3 on final; looking ahead, -18..+2 and -11..+2 (22 Nov).
        private const float Lead = 5f;
        private const float MaxAimTurn = 30f, TurnGain = 3f;   // 15 turned it 1.4 deg/s: 70 deg off when lined up "on final", it overshot 2 km
        // deg toward the centreline per metre off it. 0.03 swung it through the centreline at 40 deg and 700 m past it: the
        // track follows the aim some 12 s late, and an intercept that doesn't overshoot wants gain x speed x lag under 1/4.
        private const float InterceptPerMetre = 0.012f, MaxIntercept = 25f;
        // Near the centreline more: at 0.012 the last 150 m closed in 50 s, and two B-52s touched down 90 m off the runway.
        private const float NearPerMetre = 0.04f, NearBand = 150f;

        private static float InterceptAngle(float off) =>
            Mathf.Min(off <= NearBand ? off * NearPerMetre : NearBand * NearPerMetre + (off - NearBand) * InterceptPerMetre, MaxIntercept);
        internal static float LastGamma, LastTurn;      // the last aim, for the debug log

        /// <summary>The aim at most MaxAimTurn off the current track (TurnGain times the angle to the wanted course), and
        /// lowered in a bank by what AutoAim would read as above the nose. See the notes inside.</summary>
        private static void LimitTurn(Aircraft ac, ref Vector3 course, ref float gamma)
        {
            // At most MaxAimTurn off the current track. The game's AI banks toward its aim point and, in a bank, pulls up
            // toward it too; further off than this it asks for more bank than MaxBank, the bank is held at the limit,
            // and the pull it meant for the turn goes into a climb: the B-52 ballooned at up to 26 m/s while lined up,
            // and arrived 300-400 m above the glide path. Within the cap it turns at a steady bank instead. (A 4 deg cap held
            // the bank to 8 deg: lined up too slowly, it crossed the runway at 45 deg, 21 Nov.)
            Vector3 track = ac.rb.velocity; track.y = 0f;
            if (track.sqrMagnitude > 100f)
            {
                track.Normalize();
                // aimed twice as far off the track as the course: a degree or two off gave the AI no bank at all, and the
                // B-52 sat 100 m off the centreline from 4 km to 1 km out (21 Nov)
                LastTurn = Vector3.SignedAngle(track, course, Vector3.up);
                float turn = Mathf.Clamp(TurnGain * LastTurn, -MaxAimTurn, MaxAimTurn);
                course = Quaternion.AngleAxis(turn, Vector3.up) * track;
                // In a bank, AutoAim reads an aim point off to the side partly as above the nose and pulls for it: with the
                // aim 15 deg off, it held the stick back and came down at 4 deg against the 6.5 it was aiming for, too
                // high to land (21 Nov). The aim point goes that much lower, so only the glide path sets the pull.
                float bank = Vector3.Angle(Vector3.up, ac.transform.up);
                gamma -= Mathf.Abs(turn) * Mathf.Sin(Mathf.Min(bank, 90f) * Mathf.Deg2Rad);
            }
        }

        // Outside the final turn and the approach (game 0.35). The game's AI holds 100 m over the ground whenever it flies
        // under twice its landing speed, as a B-52 does just after takeoff, and its pattern entry dives toward the
        // glide path: a nimble jet levels off, but a 200 t bomber that pitched down from 215 m was still sinking at
        // 24 m/s when it hit the ground (tests/ingame/b52_ai.txt, 24 Dec). So an AI B-52 holds at least MinHold over the
        // terrain. Following the terrain, the game aims at a point that height over the ground 2 km ahead, wherever the
        // aim point is: where the ground falls away past the airfield that point was still below the B-52, and a pull-up
        // aimed above the nose changed nothing. So under MinHold and sinking, terrain following is off and the aim is a
        // climb straight ahead: gently (LevelGamma, banks to 30 deg), or, with the ground less than PullUpTime away at its
        // sink rate, hard and wings near level.
        private const float MinHold = 300f, PullUpTime = 12f, LevelGamma = 3f, PullUpGamma = 8f, LevelBank = 30f, PullUpBank = 10f;
        private static float lastPullUpLog;

        // The bank, by speed. Just after takeoff (80 m/s, the landing speed 72) the game lets its AI bank to 90 deg (it
        // scales the limit by speed over the corner speed, 125), and turning back for the airfield at 50 deg the B-52 was
        // past its stall speed for that bank (1.25 x) and dropped from 230 m into the ground, nose-up stick and all
        // (24 Dec). From MinBank at 1.2 x landing speed to MaxManeuverBank at twice it.
        private const float MinBank = 15f, MaxManeuverBank = 45f;

        private static void Guard(Aircraft ac, ref GlobalPosition toDestination, ref bool aimVelocity, ref float bankAllowed,
                                  ref bool followTerrain, ref float altitudeHold)
        {
            float vLand = ac.GetAircraftParameters().landingSpeed;
            bankAllowed = Mathf.Min(bankAllowed, Mathf.Lerp(MinBank, MaxManeuverBank, Mathf.InverseLerp(1.2f * vLand, 2f * vLand, ac.speed)));
            if (followTerrain && altitudeHold < MinHold) altitudeHold = MinHold;
            float vy = ac.rb != null ? ac.rb.velocity.y : 0f, h = ac.radarAlt;
            if (h < 3f || h > MinHold || vy > -1f) return;
            Vector3 track = ac.rb.velocity; track.y = 0f;
            if (track.sqrMagnitude < 100f) return;
            track.Normalize();
            bool hard = h / -vy < PullUpTime;
            followTerrain = false;
            aimVelocity = true;
            bankAllowed = Mathf.Min(bankAllowed, hard ? PullUpBank : LevelBank);
            toDestination = ac.GlobalPosition() + (track + Vector3.up * Mathf.Tan((hard ? PullUpGamma : LevelGamma) * Mathf.Deg2Rad)) * 1000f;
            if (hard && Time.time - lastPullUpLog > 5f)
            {
                lastPullUpLog = Time.time;
                Plugin.Log.LogInfo($"B-52J AI pull-up: {h:F0} m over the ground, sinking {-vy:F1} m/s");
            }
        }

        private static void Prefix(AutopilotPlane __instance, ref GlobalPosition toDestination, ref bool aimVelocity, ref float bankAllowed,
                                   ref bool followTerrain, ref float altitudeHold)   // "destination" to game 0.34
        {
            var me = __instance.aircraft;
            var ac = AiApproach.Approaching;
            bool approach = ac != null && me == ac && (AiApproach.OnFinal || AiApproach.FinalTurn);
            if (!approach && me != null && me.Player == null && Plugin.IsB52(me))
                Guard(me, ref toDestination, ref aimVelocity, ref bankAllowed, ref followTerrain, ref altitudeHold);
            if (ac == null || me != ac) return;
            bankAllowed = Mathf.Min(bankAllowed, MaxBank);
            var here = ac.GlobalPosition();
            float vy = ac.rb != null ? ac.rb.velocity.y : 0f;
            // In the pattern, the game's own aim. (Holding the pattern's height here with the same look-ahead, and its turns
            // to MaxAimTurn, didn't calm it: the climb still swung +-30 m/s in the pattern's 40 deg turns, and with the
            // turn limit it banked to 68 deg, 22 Nov.)
            if (!AiApproach.OnFinal && !AiApproach.FinalTurn) return;
            // In the final turn the game's own aim ballooned too: with the bank held to MaxBank the pull it meant for the
            // turn went into a climb, +34 m/s to 1000 m, and it reached the approach 580 m high (21 Nov). So from the final
            // turn on, the flight path is aimed here: the game's turn, the glide path's height.
            aimVelocity = true;                                    // the flight path, not the nose
            Vector3 toTd = AiApproach.Touchdown - here;
            float d = new Vector2(toTd.x, toTd.z).magnitude;
            float h = -toTd.y;                                     // height above the touchdown point
            // + : above the path, Lead seconds from now (height and distance both moved on), for the same damping
            float dAhead = Mathf.Max(d - ac.speed * Lead, 0f);
            float err = (ac.radarAlt < FlareHeight * 3f) ? h - d * Mathf.Tan(Glide * Mathf.Deg2Rad)
                                                          : h + vy * Lead - dAhead * Mathf.Tan(Glide * Mathf.Deg2Rad);
            if (d < HandBack) err = Mathf.Min(err, 0f);            // short final: no steepening to catch the path
            // above the path: down at up to 5 deg, back onto it; below it: level off quickly (60 m low = level flight)
            // well above the path (over 60 m) it may come down at up to 6.5 deg, with the speedbrake (AiApproach lets it
            // open). Easing down at most 4.5 deg, a B-52 that turned in 300 m high was still 70 m high 1 km out (21 Nov).
            float minG = err > HighBand ? SteepGamma : MinGamma;
            float gamma = Mathf.Clamp(-Glide - err * (err > 0f ? HighPerMetre : LowPerMetre), minG, MaxGamma);
            // The flare. The game's own touchdown aims the nose at the touchdown point: 16 m high 400 m out, it pushed to
            // -5 deg pitch, sped up and hit nose first at 8 m/s (21 Nov). Instead the glide flattens below FlareHeight,
            // to FlareGamma at the wheels (about 0.7 m/s at touchdown speed).
            if (ac.radarAlt < FlareHeight)
                gamma = Mathf.Max(gamma, Mathf.Lerp(FlareGamma, -Glide, Mathf.Clamp01((ac.radarAlt - 2f) / (FlareHeight - 2f))));
            // Along the runway, turned toward the centreline by InterceptPerMetre for each metre off it (at most
            // MaxIntercept), as a localizer intercept: the game's own aim point closed a 1 km offset so slowly that the
            // B-52 was still that far off 7 km out (21 Nov).
            // From the final turn on, not the game's turn point: it called the B-52 lined up while it crossed the centreline
            // at 70-80 deg, and turning at 2 deg/s it overshot by 2-4 km (21 Nov). Aimed at the intercept course, it rolls
            // out at most MaxIntercept onto the centreline, well before it.
            Vector3 course = AiApproach.RunwayDir;
            if (course.sqrMagnitude < 0.5f) { course = toDestination - here; course.y = 0f; }
            else
            {
                Vector3 off = -toTd; off.y = 0f;
                float cross = Vector3.Dot(off, Vector3.Cross(Vector3.up, course));          // + : right of the centreline
                course = Quaternion.AngleAxis(-Mathf.Sign(cross) * InterceptAngle(Mathf.Abs(cross)), Vector3.up) * course;
            }
            if (course.sqrMagnitude < 1e-4f) return;
            course.Normalize();
            LimitTurn(ac, ref course, ref gamma);
            LastGamma = gamma;
            toDestination = here + (course + Vector3.up * Mathf.Tan(gamma * Mathf.Deg2Rad)) * 1000f;
        }
    }
}

namespace B52Systems
{
    /// <summary>
    /// The game's AI hands a landed aircraft from its rollout to taxiing at the aircraft's own pace. A B-52 was handed over
    /// at 42 m/s (150 km/h), and the taxi AI turned it off the runway at once: the outrigger on the inside of the turn took
    /// 870 kN, the wingtip came off and the B-52 slid into the airbase (21 Nov, tests/ingame/b52_ai.txt). While an AI
    /// B-52 taxis faster than RollSpeed, this keeps it rolling straight on its brakes with the throttle closed; between
    /// that and TaxiSpeed it may steer but gets no throttle and a light brake; below it the game's taxi AI drives as
    /// usual. Taxiing never needs more (the takeoff run is its own state).
    /// </summary>
    [HarmonyPatch(typeof(AIPilotTaxiState), nameof(AIPilotTaxiState.FixedUpdateState))]
    internal static class AiTaxiSpeed
    {
        private const float RollSpeed = 15f;   // m/s: faster, it rolls straight on full brakes
        private const float TaxiSpeed = 8f;    // m/s, about 30 km/h: faster, no throttle and a light brake, still steering
        // (at 40 km/h in a taxi turn a wingtip scraped the ground and the AI crew got out, 21 Nov)
        private static readonly System.Reflection.FieldInfo AircraftF = AccessTools.Field(typeof(PilotBaseState), "aircraft");
        private static readonly System.Reflection.FieldInfo InputsF = AccessTools.Field(typeof(PilotBaseState), "controlInputs");

        private static void Postfix(AIPilotTaxiState __instance)
        {
            if (AircraftF == null || InputsF == null) return;
            var ac = AircraftF.GetValue(__instance) as Aircraft;
            if (!Plugin.IsB52(ac) || ac.disabled || ac.radarAlt > 2f || ac.speed <= TaxiSpeed) return;
            if (!(InputsF.GetValue(__instance) is ControlInputs inputs)) return;
            inputs.throttle = 0f;
            if (ac.speed > RollSpeed) { inputs.yaw = 0f; inputs.brake = 1f; }
            else inputs.brake = Mathf.Max(inputs.brake, 0.3f);
        }
    }
}
