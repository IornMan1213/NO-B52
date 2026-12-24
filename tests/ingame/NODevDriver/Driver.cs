using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NODevDriverB52
{
    /// <summary>Dev-only (never shipped): the B-52 copy of the MiG-29 pack's test driver (own GUID and command file, so both can be
    /// installed). Drives the game's UI from BepInEx/nodev_b52_cmd.txt, one command per line, for unattended tests.
    /// Commands: buttons | click &lt;label&gt; | clickat &lt;x&gt; &lt;y&gt; (screen px, top-left origin) | wait &lt;s&gt; | shot &lt;file&gt; | b52check | say | quit
    /// and the measuring commands below. tests/ingame/run.sh feeds it a scenario and collects the "[TEST]" lines.</summary>
    // While a test flies the player's jet, it holds the stick and throttle: the game's player pilot (PilotPlayerState) writes the
    // real stick or mouse into the control inputs every physics step, and its own throttle (simulatedThrottle) every frame.
    [HarmonyLib.HarmonyPatch]
    static class StickHold
    {
        internal static Vector3? Held;   // the game's pitch, roll, yaw inputs (-1..1; pitch + is nose DOWN), or null to give the stick back
        internal static float? Throttle;   // 0..1; the player's throttle is left there when the hold ends

        static IEnumerable<System.Reflection.MethodBase> TargetMethods()
        {
            foreach (var name in new[] { "PlayerControls", "PlayerAxisControls" })
            {
                var m = HarmonyLib.AccessTools.Method(typeof(PilotPlayerState), name);
                if (m != null) yield return m;
            }
        }

        static readonly System.Reflection.FieldInfo inputsField = HarmonyLib.AccessTools.Field(typeof(PilotBaseState), "controlInputs");
        static readonly System.Reflection.FieldInfo throttleField = HarmonyLib.AccessTools.Field(typeof(PilotPlayerState), "simulatedThrottle");

        static void Postfix(PilotPlayerState __instance)
        {
            var inp = inputsField?.GetValue(__instance) as ControlInputs;
            if (Held is Vector3 s)
            {
                __instance.pitchInput = s.x; __instance.rollInput = s.y; __instance.yawInput = s.z;
                if (inp != null) { inp.pitch = s.x; inp.roll = s.y; inp.yaw = s.z; }
            }
            if (Throttle is float t) { throttleField?.SetValue(__instance, t); if (inp != null) inp.throttle = t; }
        }
    }

    // Logs who starts an ejection (the AI decides for itself, in several of the game's pilot states): a postfix only,
    // it changes nothing.
    [HarmonyLib.HarmonyPatch(typeof(Aircraft), nameof(Aircraft.StartEjectionSequence))]
    static class EjectionWatch
    {
        static void Postfix(Aircraft __instance)
        {
            var st = new System.Diagnostics.StackTrace(1, false);
            var frames = string.Join(" <- ", System.Linq.Enumerable.Take(System.Linq.Enumerable.Select(st.GetFrames() ?? new System.Diagnostics.StackFrame[0], f => f.GetMethod() is System.Reflection.MethodBase m ? m.DeclaringType?.Name + "." + m.Name : "?"), 6));
            BepInEx.Logging.Logger.CreateLogSource("NO Dev Driver B-52 eject").LogInfo($"ejection started on {__instance.name} (player {(__instance.Player != null)}), {__instance.speed:F0} m/s, radar alt {__instance.radarAlt:F0} m: {frames}");
        }
    }

    [BepInPlugin("iornman.nodevdriver.b52", "NO Dev Driver B-52", "0.0.1")]
    public class Driver : BaseUnityPlugin
    {
        string CmdFile => Path.Combine(Paths.BepInExRootPath, "nodev_b52_cmd.txt");   // its own file: the MiG pack's driver reads nodev_cmd.txt
        readonly Queue<string> queue = new Queue<string>();
        float next;

        void Awake()
        {
            new HarmonyLib.Harmony("nodev.driver.b52").PatchAll(typeof(StickHold)); new HarmonyLib.Harmony("nodev.driver.b52.eject").PatchAll(typeof(EjectionWatch));
            var go = new GameObject("NODevDriverB52"); DontDestroyOnLoad(go); go.hideFlags = HideFlags.HideAndDontSave;
            go.AddComponent<Runner>().owner = this;
        }

        class Runner : MonoBehaviour
        {
            internal Driver owner;
            void Update() { owner.HoldLook(); B52Check.Tick(owner.Test); owner.Tick(); }
        }

        // "look": the pilot's head held at a pan/tilt (degrees) every frame, so a following "shot" shows the real cockpit
        // view (the game's cockpit overlay camera and exposure) in that direction
        Vector2? lookHeld;
        void HoldLook()
        {
            if (lookHeld == null) return;
            var csm = FindObjectOfType<CameraStateManager>();
            if (csm == null) return;
            csm.panView = lookHeld.Value.x; csm.tiltView = lookHeld.Value.y;
            var st = csm.cockpitState;
            if (st == null) return;
            var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            typeof(CameraCockpitState).GetField("panView", bf)?.SetValue(st, lookHeld.Value.x);
            typeof(CameraCockpitState).GetField("tiltView", bf)?.SetValue(st, lookHeld.Value.y);
        }

        void Tick()
        {
            if (Time.unscaledTime < next) return;
            next = Time.unscaledTime + 0.5f;
            if (queue.Count == 0 && File.Exists(CmdFile))
            {
                foreach (var l in File.ReadAllLines(CmdFile)) if (l.Trim().Length > 0) queue.Enqueue(l.Trim());
                File.Delete(CmdFile);
            }
            if (queue.Count == 0) return;
            var cmd = queue.Dequeue();
            try { Run(cmd); } catch (System.Exception e) { Logger.LogError($"{cmd}: {e}"); }
        }

        static string Label(Component b)
        {
            var tmp = b.GetComponentInChildren<TMPro.TMP_Text>(true);
            if (tmp != null && !string.IsNullOrEmpty(tmp.text)) return tmp.text.Trim();
            var t = b.GetComponentInChildren<Text>(true);
            return t != null ? t.text.Trim() : b.name;
        }

        System.Collections.IEnumerator Fps(float secs)
        {
            int frames = 0; float t0 = Time.unscaledTime, worst = 0f;
            while (Time.unscaledTime - t0 < secs) { yield return null; frames++; worst = Mathf.Max(worst, Time.unscaledDeltaTime); }
            float dt = (Time.unscaledTime - t0) / frames;
            Logger.LogInfo($"  fps {1f / dt:F1} ({dt * 1000f:F2} ms/frame, worst {worst * 1000f:F1} ms) over {frames} frames");
        }

        System.Collections.IEnumerator GearLog(float secs)
        {
            var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
            var gears = FindObjectsOfType<MonoBehaviour>().Where(m => m.GetType().Name == "LandingGear").ToList();
            var peak = gears.ToDictionary(g => g, g => 0f); var peakHinge = gears.ToDictionary(g => g, g => 0f);
            var was = gears.ToDictionary(g => g, g => g.enabled);
            float t0 = Time.time;
            while (Time.time - t0 < secs)
            {
                yield return new WaitForFixedUpdate();
                foreach (var g in gears)
                {
                    if (g == null) continue;
                    var ty = g.GetType();
                    float c = (float)ty.GetField("compressionDistance", bf).GetValue(g);
                    var hinge = ty.GetField("gearHinge", bf).GetValue(g) as Component;
                    float hx = hinge != null ? hinge.transform.localEulerAngles.x : 0f;
                    if (c > peak[g]) peak[g] = c;
                    if (Mathf.Abs(Mathf.DeltaAngle(0f, hx)) > Mathf.Abs(Mathf.DeltaAngle(0f, peakHinge[g]))) peakHinge[g] = hx;
                    if (was[g] && !g.enabled) { Logger.LogInfo($"  BROKE {g.name} at t={Time.time - t0:F2}: comp {c:F3} hingeX {hx:F2}"); was[g] = false; }
                }
            }
            foreach (var g in gears) if (g != null) Logger.LogInfo($"  {g.name}: peak comp {peak[g]:F3}, peak hingeX {peakHinge[g]:F2}, enabled {g.enabled}");
        }

        void Run(string cmd)
        {
            var parts = cmd.Split(new[] { ' ' }, 2);
            string verb = parts[0].ToLowerInvariant(), arg = parts.Length > 1 ? parts[1] : "";
            Logger.LogInfo($"> {cmd}");
            switch (verb)
            {
                case "acs":   // acs [airbase name part]: every aircraft in the scene, and whether each hangar of that airbase spawns a B-52J
                {
                    var hudAc = SceneSingleton<CombatHUD>.i != null ? SceneSingleton<CombatHUD>.i.aircraft : null;
                    foreach (var a2 in FindObjectsOfType<Aircraft>())
                        Logger.LogInfo($"  aircraft {a2.name} ({(a2.definition != null ? a2.definition.jsonKey : "-")}) at {a2.transform.position:F0}, active {a2.gameObject.activeInHierarchy}{(a2 == hudAc ? ", the player's" : "")}");
                    var b52def = Resources.FindObjectsOfTypeAll<AircraftDefinition>().FirstOrDefault(d => d.jsonKey == "B52J");
                    foreach (var h in FindObjectsOfType<Hangar>())
                    {
                        var abName = h.parentAirbase != null ? h.parentAirbase.name : "-";
                        if (arg.Length > 0 && !abName.ToLowerInvariant().Contains(arg.ToLowerInvariant())) continue;
                        var avail = h.GetAvailableAircraft();
                        Logger.LogInfo($"  hangar {(h.attachedUnit != null && h.attachedUnit.definition != null ? h.attachedUnit.definition.jsonKey : h.name)} at {abName}: B52J spawnable {(b52def != null && h.CanSpawnAircraft(b52def))}, offers {avail.Count()}: {string.Join(" ", avail.Select(d => d.jsonKey))}");
                    }
                    break;
                }
                case "buttons":
                    foreach (var b in FindObjectsOfType<Button>().Where(b => b.isActiveAndEnabled && b.interactable))
                    {
                        var p = RectTransformUtility.WorldToScreenPoint(null, b.transform.position);
                        Logger.LogInfo($"  button '{Label(b)}' ({b.name}) at {p.x:F0},{Screen.height - p.y:F0}");
                    }
                    break;
                case "click":
                    var hit = FindObjectsOfType<Button>().Where(b => b.isActiveAndEnabled && b.interactable)
                        .FirstOrDefault(b => Label(b).ToLowerInvariant().Contains(arg.ToLowerInvariant()) || b.name.ToLowerInvariant().Contains(arg.ToLowerInvariant()));
                    if (hit == null) { Logger.LogWarning($"  no button '{arg}'"); break; }
                    Logger.LogInfo($"  clicking '{Label(hit)}' ({hit.name})");
                    hit.onClick.Invoke();
                    break;
                case "joinside":   // joinside left|right: the faction join button on that side, whatever its label
                    // (DarkSkies FactionGate can rename the factions on the join screen, say Boscali to Poland)
                    var sides = FindObjectsOfType<Button>().Where(b => b.isActiveAndEnabled && b.interactable && b.name == "Join Header")
                        .OrderBy(b => b.transform.position.x).ToList();
                    if (sides.Count == 0) { Logger.LogWarning("  no faction join buttons"); break; }
                    var side = arg.Trim() == "right" ? sides[sides.Count - 1] : sides[0];
                    Logger.LogInfo($"  joining '{Label(side)}' ({arg.Trim()})");
                    side.onClick.Invoke();
                    break;
                case "clickat":
                    var xy = arg.Split(' ');
                    var ped = new PointerEventData(EventSystem.current) { position = new Vector2(float.Parse(xy[0]), Screen.height - float.Parse(xy[1])), button = PointerEventData.InputButton.Left };
                    var results = new List<RaycastResult>();
                    EventSystem.current.RaycastAll(ped, results);
                    if (results.Count == 0) { Logger.LogWarning("  nothing there"); break; }
                    var go = results[0].gameObject;
                    ped.pointerPressRaycast = results[0]; ped.pointerCurrentRaycast = results[0];
                    var down = ExecuteEvents.ExecuteHierarchy(go, ped, ExecuteEvents.pointerDownHandler);
                    ExecuteEvents.ExecuteHierarchy(go, ped, ExecuteEvents.pointerUpHandler);
                    var clicked = ExecuteEvents.ExecuteHierarchy(go, ped, ExecuteEvents.pointerClickHandler);
                    Logger.LogInfo($"  hit {go.name} (down {(down != null ? down.name : "-")}, click {(clicked != null ? clicked.name : "-")})");
                    break;
                case "find":   // active UI objects whose name contains arg, with screen positions and any label
                    foreach (var rt in FindObjectsOfType<RectTransform>().Where(r => r.gameObject.activeInHierarchy && r.name.ToLowerInvariant().Contains(arg.ToLowerInvariant())))
                    {
                        var p = RectTransformUtility.WorldToScreenPoint(null, rt.position);
                        var tmp = rt.GetComponentInChildren<TMPro.TMP_Text>();
                        Logger.LogInfo($"  {rt.name} at {p.x:F0},{Screen.height - p.y:F0} '{(tmp != null ? tmp.text : "")}'");
                    }
                    break;
                case "inspect":   // fields of every component on active objects named arg
                    foreach (var go2 in FindObjectsOfType<Transform>().Where(t => t.gameObject.activeInHierarchy && t.name.ToLowerInvariant().Contains(arg.ToLowerInvariant())).Select(t => t.gameObject))
                        foreach (var comp in go2.GetComponents<Component>())
                        {
                            var ty = comp.GetType();
                            if (ty.Namespace != null && ty.Namespace.StartsWith("UnityEngine")) continue;
                            var vals = ty.GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic)
                                .Select(fi => { object v = null; try { v = fi.GetValue(comp); } catch { } return $"{fi.Name}={(v is Object uo ? (uo != null ? uo.name : "null") : v)}"; });
                            Logger.LogInfo($"  {go2.name}/{ty.Name}: {string.Join(", ", vals)}");
                        }
                    break;
                case "base":   // click the map icon of the airbase whose name contains arg
                    foreach (var icon in FindObjectsOfType<MonoBehaviour>().Where(m => m.GetType().Name == "AirbaseMapIcon"))
                    {
                        var fi = icon.GetType().GetField("<airbase>k__BackingField", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                        var ab = fi?.GetValue(icon) as Object;
                        Logger.LogInfo($"  icon {(ab != null ? ab.name : "?")}");
                        if (ab == null || !ab.name.ToLowerInvariant().Contains(arg.ToLowerInvariant())) continue;
                        var e = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
                        var r = ExecuteEvents.ExecuteHierarchy(icon.gameObject, e, ExecuteEvents.pointerClickHandler);
                        Logger.LogInfo($"  clicked {ab.name} ({(r != null ? r.name : "no handler")})");
                        break;
                    }
                    break;
                case "configmgr":   // open (true) or close BepInEx Configuration Manager's window
                    foreach (var pl in BepInEx.Bootstrap.Chainloader.PluginInfos.Values.Where(i => i.Metadata.GUID == "com.bepis.bepinex.configurationmanager").Select(i => (object)i.Instance))
                    {
                        var prop = pl.GetType().GetProperty("DisplayingWindow");
                        prop?.SetValue(pl, arg.Trim() != "false", null);
                        Logger.LogInfo($"  ConfigurationManager.DisplayingWindow = {prop?.GetValue(pl, null)}");
                    }
                    break;
                case "cmsearch":   // type into Configuration Manager's search box
                    foreach (var pl in BepInEx.Bootstrap.Chainloader.PluginInfos.Values.Where(i => i.Metadata.GUID == "com.bepis.bepinex.configurationmanager").Select(i => (object)i.Instance))
                    {
                        var prop = pl.GetType().GetProperty("SearchString", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                        if (prop != null) prop.SetValue(pl, arg, null);
                        Logger.LogInfo($"  search = {(prop != null ? prop.GetValue(pl, null) : "no SearchString property")}");
                    }
                    break;
                case "mouse":   // where Unity thinks the cursor is
                    Logger.LogInfo($"  mouse {Input.mousePosition}");
                    break;
                case "renderers":   // renderers whose name or parent's name contains arg: state and bounds
                    foreach (var r in Resources.FindObjectsOfTypeAll<Renderer>().Where(r => r.gameObject.scene.IsValid() &&
                             (r.name.ToLowerInvariant().Contains(arg.ToLowerInvariant()) || (r.transform.parent != null && r.transform.parent.name.ToLowerInvariant().Contains(arg.ToLowerInvariant())))))
                    {
                        var mf = r.GetComponent<MeshFilter>();
                        Logger.LogInfo($"  {r.transform.parent?.parent?.name}/{r.transform.parent?.name}/{r.name} active={r.gameObject.activeInHierarchy} enabled={r.enabled} mesh={(mf != null && mf.sharedMesh != null ? mf.sharedMesh.name : "-")} c={r.bounds.center:F2} s={r.bounds.size:F2} layer={r.gameObject.layer}");
                    }
                    break;
                case "view":   // view <x y z> <lx ly lz> <fov> <file>: camera at a point in the player's aircraft frame, looking at another (negative fov: orthographic half-height)
                {
                    var a = arg.Split(' ');
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    float F(int i) => float.Parse(a[i], System.Globalization.CultureInfo.InvariantCulture);
                    var fr = ac.transform;
                    var from = fr.TransformPoint(new Vector3(F(0), F(1), F(2))); var to = fr.TransformPoint(new Vector3(F(3), F(4), F(5)));
                    var go3 = new GameObject("devcam"); var cam = go3.AddComponent<Camera>();
                    cam.transform.position = from; cam.transform.LookAt(to, fr.up);
                    cam.fieldOfView = Mathf.Abs(F(6)); cam.nearClipPlane = 0.05f; cam.farClipPlane = 500f;
                    if (F(6) < 0f) { cam.orthographic = true; cam.orthographicSize = -F(6); cam.farClipPlane = 1.5f * Vector3.Distance(from, to); }
                    var main = Camera.main; if (main != null) cam.cullingMask = main.cullingMask | (1 << 3) | (1 << 14);   // + the cockpit interior layers
                    var rt = new RenderTexture(1600, 1000, 24); cam.targetTexture = rt; cam.Render();
                    RenderTexture.active = rt; var tex = new Texture2D(1600, 1000, TextureFormat.RGB24, false);
                    tex.ReadPixels(new Rect(0, 0, 1600, 1000), 0, 0); tex.Apply(); RenderTexture.active = null;
                    File.WriteAllBytes(Path.Combine(Paths.BepInExRootPath, a[7]), tex.EncodeToPNG());
                    Destroy(tex); rt.Release(); Destroy(rt); Destroy(go3);
                    Logger.LogInfo($"  view -> {a[7]}");
                    break;
                }
                case "pview":   // pview <x y z> <lx ly lz> <fov> <file>: like view, but through the game's own camera (its post-processing and exposure), i.e. what the player sees
                {
                    var a = arg.Split(' ');
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    var main = Camera.main;
                    if (ac == null || main == null) { Logger.LogWarning("  no aircraft or main camera"); break; }
                    float F(int i) => float.Parse(a[i], System.Globalization.CultureInfo.InvariantCulture);
                    var fr = ac.transform;
                    var from = fr.TransformPoint(new Vector3(F(0), F(1), F(2))); var to = fr.TransformPoint(new Vector3(F(3), F(4), F(5)));
                    var pos0 = main.transform.position; var rot0 = main.transform.rotation; var fov0 = main.fieldOfView; var tt0 = main.targetTexture;
                    main.transform.position = from; main.transform.LookAt(to, fr.up); main.fieldOfView = F(6);
                    var rt = new RenderTexture(1600, 1000, 24); main.targetTexture = rt; main.Render();
                    RenderTexture.active = rt; var tex = new Texture2D(1600, 1000, TextureFormat.RGB24, false);
                    tex.ReadPixels(new Rect(0, 0, 1600, 1000), 0, 0); tex.Apply(); RenderTexture.active = null;
                    main.targetTexture = tt0; main.transform.SetPositionAndRotation(pos0, rot0); main.fieldOfView = fov0;
                    File.WriteAllBytes(Path.Combine(Paths.BepInExRootPath, a[7]), tex.EncodeToPNG());
                    Destroy(tex); rt.Release(); Destroy(rt);
                    Logger.LogInfo($"  pview -> {a[7]}");
                    break;
                }
                case "look":   // look <pan deg> <tilt deg> | look off: hold the pilot's head there (for "shot"); look off lets the mouse have it back
                {
                    var a = arg.Split(' ');
                    float F(int i) => float.Parse(a[i], System.Globalization.CultureInfo.InvariantCulture);
                    lookHeld = arg == "off" ? (Vector2?)null : new Vector2(F(0), F(1));
                    break;
                }
                case "campos":   // campos: every enabled camera's position, forward, fov, near plane and culling layers, in the player's aircraft frame
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    foreach (var c in Camera.allCameras)
                    {
                        var lp = ac.transform.InverseTransformPoint(c.transform.position); var lf = ac.transform.InverseTransformDirection(c.transform.forward);
                        var layers = string.Join(",", Enumerable.Range(0, 32).Where(i => (c.cullingMask & (1 << i)) != 0));
                        Logger.LogInfo($"  {c.name}: pos {lp:F3} fwd {lf:F2} fov {c.fieldOfView:F1} near {c.nearClipPlane:F3} depth {c.depth} layers [{layers}]");
                    }
                    break;
                }
                case "pos":   // pos <substring>: aircraft-frame positions of the player's aircraft's transforms whose name contains it
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var all = FindObjectsOfType<UnitPart>().Where(p => p.parentUnit == ac).SelectMany(p => p.GetComponentsInChildren<Transform>(true)).Concat(ac.GetComponentsInChildren<Transform>(true)).Distinct();
                    foreach (var t in all.Where(x => x.name.ToLowerInvariant().Contains(arg.ToLowerInvariant())))
                        Logger.LogInfo($"  {t.name}: {ac.transform.InverseTransformPoint(t.position):F3} active={t.gameObject.activeInHierarchy}");
                    break;
                }
                case "camat":   // camat <transform|@ac> <dx> <dy> <dz> <fov> <file>: render from offset (aircraft frame) looking at the transform (@ac: the player's jet)
                {
                    var a = arg.Split(' ');
                    var cHud = SceneSingleton<CombatHUD>.i;
                    var own = cHud != null && cHud.aircraft != null ? cHud.aircraft.transform : null;
                    // a part name means the player's own aircraft first (other aircraft share names like cockpit, wingtip_L)
                    var t = a[0] == "@ac" ? own
                          : (own != null ? own.GetComponentsInChildren<Transform>(true).FirstOrDefault(x => x.name == a[0]) : null)
                            ?? Resources.FindObjectsOfTypeAll<Transform>().FirstOrDefault(x => x.gameObject.scene.IsValid() && x.gameObject.activeInHierarchy && x.name == a[0]);
                    if (t == null) { Logger.LogWarning("  no transform " + a[0]); break; }
                    var frame = t.root;
                    float F(int i) => float.Parse(a[i], System.Globalization.CultureInfo.InvariantCulture);
                    // In cockpit view the game hides the aircraft's exterior renderers: show them for the shot.
                    var shown = new List<Renderer>();
                    var acx = cHud != null ? cHud.aircraft : null;
                    if (acx != null && typeof(Aircraft).GetField("exteriorRenderers", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.GetValue(acx) is Renderer[] ext)
                        foreach (var r in ext) if (r && !r.enabled) { r.enabled = true; shown.Add(r); }
                    var go3 = new GameObject("devcam"); var cam = go3.AddComponent<Camera>();
                    cam.transform.position = t.position + frame.TransformDirection(new Vector3(F(1), F(2), F(3)));
                    cam.transform.LookAt(t.position, frame.up);
                    cam.fieldOfView = Mathf.Abs(F(4)); cam.nearClipPlane = 0.05f;
                    cam.farClipPlane = Mathf.Max(500f, 2f * new Vector3(F(1), F(2), F(3)).magnitude);   // far shots (1 km+) must still reach the target
                    if (F(4) < 0f) { cam.orthographic = true; cam.orthographicSize = -F(4); cam.farClipPlane = 1.2f * new Vector3(F(1), F(2), F(3)).magnitude; }   // negative fov: orthographic, half-height in m, sees only to just past the target
                    var main = Camera.main; if (main != null) cam.cullingMask = main.cullingMask;
                    var rt = new RenderTexture(1600, 1000, 24); cam.targetTexture = rt; cam.Render();
                    RenderTexture.active = rt; var tex = new Texture2D(1600, 1000, TextureFormat.RGB24, false);
                    tex.ReadPixels(new Rect(0, 0, 1600, 1000), 0, 0); tex.Apply(); RenderTexture.active = null;
                    File.WriteAllBytes(Path.Combine(Paths.BepInExRootPath, a[5]), tex.EncodeToPNG());
                    Destroy(tex); rt.Release(); Destroy(rt); Destroy(go3);
                    foreach (var r in shown) if (r) r.enabled = false;
                    Logger.LogInfo($"  camat {t.name} at {t.position:F3} (root {frame.name}) -> {a[5]}");
                    break;
                }
                case "dropdowns":   // list TMP dropdowns and their options
                {
                    var dds = FindObjectsOfType<TMPro.TMP_Dropdown>().Where(d => d.isActiveAndEnabled).OrderBy(d => d.transform.position.x).ToList();
                    for (int i = 0; i < dds.Count; i++)
                        Logger.LogInfo($"  dropdown {i} {dds[i].name} value={dds[i].value}: {string.Join(" | ", dds[i].options.Select((o, k) => k + "=" + o.text))}");
                    break;
                }
                case "pick":   // pick <dropdown index> <option index>
                {
                    var a = arg.Split(' ');
                    var dds = FindObjectsOfType<TMPro.TMP_Dropdown>().Where(d => d.isActiveAndEnabled).OrderBy(d => d.transform.position.x).ToList();
                    var dd = dds[int.Parse(a[0])]; dd.value = int.Parse(a[1]);
                    Logger.LogInfo($"  {dd.name} = {dd.options[dd.value].text}");
                    break;
                }
                case "mounts":   // what hangs under each hardpoint: renderer bounds relative to the hardpoint, in its frame
                    foreach (var hp in Resources.FindObjectsOfTypeAll<Transform>().Where(t => t.gameObject.scene.IsValid() && t.gameObject.activeInHierarchy && t.name.StartsWith("hardpoint_")))
                        foreach (var r in hp.GetComponentsInChildren<Renderer>().Where(r => r.enabled))
                        {
                            var mf = r.GetComponent<MeshFilter>();
                            if (mf == null || mf.sharedMesh == null) continue;
                            var b = mf.sharedMesh.bounds; float top = float.MinValue;
                            foreach (var c in new[] { new Vector3(-1, -1, -1), new Vector3(1, -1, -1), new Vector3(-1, 1, -1), new Vector3(1, 1, -1), new Vector3(-1, -1, 1), new Vector3(1, -1, 1), new Vector3(-1, 1, 1), new Vector3(1, 1, 1) })
                                top = Mathf.Max(top, hp.InverseTransformPoint(r.transform.TransformPoint(b.center + Vector3.Scale(b.extents, c))).y);
                            Logger.LogInfo($"  {hp.name} / {r.transform.parent?.name}/{r.name}: top {top:F3} m from the hardpoint");
                        }
                    break;
                case "fps":   // average frame time over the next N seconds (default 3)
                    StartCoroutine(Fps(arg.Length > 0 ? float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture) : 3f));
                    break;
                case "config":   // config <plugin guid>|<section>|<key>|<value>
                {
                    var a = arg.Split('|');
                    var info = BepInEx.Bootstrap.Chainloader.PluginInfos[a[0]];
                    var entry = info.Instance.Config[a[1], a[2]];
                    entry.BoxedValue = TomlTypeConverter.ConvertToValue(a[3], entry.SettingType);
                    Logger.LogInfo($"  {a[0]} {a[1]}/{a[2]} = {entry.BoxedValue}");
                    break;
                }
                case "gear":   // each LandingGear: compression, max, hinge local euler, enabled
                {
                    var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
                    foreach (var lg in FindObjectsOfType<MonoBehaviour>().Where(m => m.GetType().Name == "LandingGear"))
                    {
                        var ty = lg.GetType();
                        object G(string n) { var fi = ty.GetField(n, bf); return fi != null ? fi.GetValue(lg) : "?"; }
                        var hinge = G("gearHinge") as Component;
                        Logger.LogInfo($"  {lg.name} enabled={lg.enabled} comp={G("compressionDistance")} max={G("maxCompression")} fold={G("foldAmount")} travel={G("suspensionTravel")} force={G("compressionForce")} damp={G("dampingForce")} hinge={(hinge != null ? hinge.name + " " + hinge.transform.localEulerAngles.ToString("F2") : "null")}");
                    }
                    break;
                }
                case "drop":   // drop <height m> <sink m/s> [forward m/s]: lift the player's jet and drop it, logging the gear for 4 s
                {
                    var a = arg.Split(' ');
                    float h = float.Parse(a[0], System.Globalization.CultureInfo.InvariantCulture), vz = float.Parse(a[1], System.Globalization.CultureInfo.InvariantCulture);
                    float fwd = a.Length > 2 ? float.Parse(a[2], System.Globalization.CultureInfo.InvariantCulture) : 0f;
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var rbs = FindObjectsOfType<UnitPart>().Where(p => p.parentUnit == ac).Select(p => p.rb).Where(r => r != null).Distinct().ToList();
                    foreach (var r in rbs) { r.isKinematic = false; r.position += Vector3.up * h; r.velocity = Vector3.down * vz + ac.transform.forward * fwd; r.angularVelocity = Vector3.zero; }
                    Logger.LogInfo($"  dropped {rbs.Count} bodies {h} m at {vz} m/s");
                    StartCoroutine(GearLog(4f));
                    break;
                }
                case "expectlocked":   // expectlocked <control surface part> true|false: whether that ControlSurface of the player's jet is locked (no hydraulic power)
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var a = arg.Split(' ');
                    var cs = ac.GetComponentsInChildren<ControlSurface>(true).FirstOrDefault(x => x.name == a[0]);
                    if (cs == null) { Test(false, $"no control surface {a[0]}"); break; }
                    bool locked = (bool)typeof(ControlSurface).GetField("locked", Priv).GetValue(cs);
                    Test(locked == (a[1] == "true"), $"{a[0]} locked {locked}, expected {a[1]}");
                    break;
                }
                case "expectobj":   // expectobj <name>: an object of that name exists in the scene (active)
                {
                    var t = Resources.FindObjectsOfTypeAll<Transform>().FirstOrDefault(x => x.gameObject.scene.IsValid() && x.gameObject.activeInHierarchy && x.name == arg);
                    Test(t != null, $"object {arg}: {(t != null ? "on " + (t.parent ? t.parent.name : "-") : "not found")}");
                    break;
                }
                case "expecthidden":   // expecthidden <name>: an object of that name exists in the scene, shown or not
                {
                    var t = Resources.FindObjectsOfTypeAll<Transform>().FirstOrDefault(x => x.gameObject.scene.IsValid() && x.name == arg);
                    Test(t != null, $"object {arg} (shown or hidden): {(t != null ? "under " + (t.parent ? t.parent.name : "-") + (t.gameObject.activeInHierarchy ? ", shown" : ", hidden") : "not found")}");
                    break;
                }
                case "clearance":   // clearance [n]: the n (default 6) lowest colliders of the player's jet and how far each is above the ground under it
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    int count = arg.Length > 0 ? int.Parse(arg) : 6;
                    foreach (var col in ac.GetComponentsInChildren<Collider>().Where(x => x.enabled && !x.isTrigger).OrderBy(x => x.bounds.min.y).Take(count))
                    {
                        var p = col.bounds.center; p.y = col.bounds.min.y;
                        string gap = "no ground";
                        foreach (var h in Physics.RaycastAll(p + Vector3.up * 20f, Vector3.down, 60f, ~0, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance))
                            if (h.collider.GetComponentInParent<Aircraft>() != ac) { gap = $"{col.bounds.min.y - h.point.y:F2} m"; break; }
                        Logger.LogInfo($"  {col.name} ({col.GetType().Name}{(col is MeshCollider mc ? (mc.convex ? ", convex" : "") + ", " + (mc.sharedMesh ? mc.sharedMesh.name : "-") : "")}): lowest point {gap} above the ground");
                    }
                    break;
                }
                case "bellyhold":   // bellyhold <clearance m>: freeze the player's (held) jet level with its lowest collider that far above the ground below it
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    float c = float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture);
                    var cols = ac.GetComponentsInChildren<Collider>().Where(x => x.enabled && !x.isTrigger && x.GetComponentInParent<UnitPart>() != null).ToList();
                    float low = cols.Min(x => x.bounds.min.y);
                    float ground = float.NaN;
                    foreach (var h in Physics.RaycastAll(ac.transform.position + Vector3.up * 50f, Vector3.down, 200f, ~0, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance))
                        if (h.collider.GetComponentInParent<Aircraft>() != ac) { ground = h.point.y; break; }
                    if (float.IsNaN(ground)) { Logger.LogWarning("  no ground below"); break; }
                    float dy = ground + c - low;
                    var lowest = cols.OrderBy(x => x.bounds.min.y).First();
                    foreach (var r in FindObjectsOfType<UnitPart>().Where(p => p.parentUnit == ac).Select(p => p.rb).Where(r => r != null).Distinct())
                    { r.isKinematic = true; r.velocity = Vector3.zero; r.angularVelocity = Vector3.zero; r.position += Vector3.up * dy; r.transform.position += Vector3.up * dy; }
                    Logger.LogInfo($"  bellyhold {c}: lowest point {lowest.name} moved {dy:F2} m to {c} m above the ground");
                    break;
                }
                case "hold":   // hold <height m>: lift the player's jet and freeze it (kinematic) there; "hold 0" releases it
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    float h = float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture);
                    foreach (var r in FindObjectsOfType<UnitPart>().Where(p => p.parentUnit == ac).Select(p => p.rb).Where(r => r != null).Distinct())
                    {
                        if (h > 0f) { r.isKinematic = true; r.position += Vector3.up * h; r.transform.position += Vector3.up * h; }
                        else { r.isKinematic = false; r.velocity = Vector3.zero; }
                    }
                    Logger.LogInfo($"  hold {h}");
                    break;
                }
                case "move":   // move <dy m> [forward m]: shift the (held) player's jet up or down (and along its heading), staying kinematic
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var mv = arg.Split(' ');
                    float dy = float.Parse(mv[0], System.Globalization.CultureInfo.InvariantCulture);
                    float dz = mv.Length > 1 ? float.Parse(mv[1], System.Globalization.CultureInfo.InvariantCulture) : 0f;
                    var fw = Vector3.ProjectOnPlane(ac.transform.forward, Vector3.up).normalized;
                    var d = Vector3.up * dy + fw * dz;
                    foreach (var r in FindObjectsOfType<UnitPart>().Where(p => p.parentUnit == ac).Select(p => p.rb).Where(r => r != null).Distinct())
                    { r.position += d; r.transform.position += d; }
                    Logger.LogInfo($"  moved {dy}, radar alt {ac.radarAlt:F1}");
                    break;
                }
                case "dmgtex":   // dmgtex <basecolorDmg png|-> [normalDmg png|-]: replace the damage textures on the player's jet's skin materials (runtime only)
                case "skinhp":   // skinhp <v>: set _HitPoints on the player's jet's skin materials (look only, no damage)
                case "skinprop":   // skinprop <name> <float>: any float on those materials
                case "skintex":    // skintex <texture property> <png>: any texture on those materials (normal maps load linear)
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var a = arg.Split(' ');
                    Texture2D Load(string p, bool lin)
                    {
                        if (p == "-" ) return null;
                        var t = new Texture2D(2, 2, TextureFormat.RGBA32, true, lin);
                        ImageConversion.LoadImage(t, System.IO.File.ReadAllBytes(p));
                        return t;
                    }
                    Texture2D b = null, n = null;
                    if (verb == "dmgtex") { b = Load(a[0], false); if (a.Length > 1) n = Load(a[1], true); }
                    if (verb == "skintex") b = Load(a[1], a[0].Contains("Normal"));
                    int count = 0;
                    foreach (var r in FindObjectsOfType<Renderer>())   // complex physics re-parents the parts
                    {
                        var m = r.sharedMaterial;
                        if (m == null || !m.HasProperty("_HitPoints") || !(r.name.StartsWith("MiG29_skin") || m.name.StartsWith("B52_B52_Skin"))) continue;
                        m = r.material; count++;
                        if (verb == "dmgtex") { if (b != null) m.SetTexture("_BasecolorDmg", b); if (n != null) m.SetTexture("_NormalDmg", n); }
                        else if (verb == "skintex") m.SetTexture(a[0], b);
                        else if (verb == "skinhp") m.SetFloat("_HitPoints", float.Parse(a[0], System.Globalization.CultureInfo.InvariantCulture));
                        else m.SetFloat(a[0], float.Parse(a[1], System.Globalization.CultureInfo.InvariantCulture));
                    }
                    Logger.LogInfo($"  {verb} {arg}: {count} skin renderers");
                    break;
                }
                case "hit":       // hit <part> <pierce> <blast> [fire]: real damage through UnitPart.TakeDamage (armour, networked; server only)
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var a = arg.Split(' ');
                    var inv = System.Globalization.CultureInfo.InvariantCulture;
                    var p = FindObjectsOfType<UnitPart>().FirstOrDefault(u => u.parentUnit == ac && u.name == a[0]);
                    if (p == null) { Logger.LogWarning($"  no part {a[0]}"); break; }
                    float before = p.hitPoints;
                    p.TakeDamage(float.Parse(a[1], inv), float.Parse(a[2], inv), 1f, a.Length > 3 ? float.Parse(a[3], inv) : 0f, 0f, PersistentID.None);
                    Logger.LogInfo($"  hit {p.name}: hp {before:F0} -> {p.hitPoints:F0}");
                    break;
                }
                case "hitto":     // hitto <part> <hp>: blast hits of at most 20 net damage each until the part is down to that hp. Game 0.35
                                  // (on the host) checks a hit against the break threshold with its damage taken off twice: one big hit
                                  // breaks a part well above its threshold, small ones don't
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var a = arg.Split(' ');
                    var p = FindObjectsOfType<UnitPart>().FirstOrDefault(u => u.parentUnit == ac && u.name == a[0]);
                    if (p == null) { Logger.LogWarning($"  no part {a[0]}"); break; }
                    float target = float.Parse(a[1], System.Globalization.CultureInfo.InvariantCulture), before = p.hitPoints;
                    float tol = Mathf.Max(p.GetArmorProperties().blastTolerance, 0.01f);
                    for (int i = 0; i < 50 && p.hitPoints > target + 0.5f; i++)
                        p.TakeDamage(0f, Mathf.Min(20f, p.hitPoints - target) * tol, 1f, 0f, 0f, PersistentID.None);
                    Logger.LogInfo($"  hitto {p.name}: hp {before:F0} -> {p.hitPoints:F0}");
                    break;
                }
                case "structure":   // structure: the B-52's load and strength left at every part root (B52Systems.Structure)
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    var st = BepInEx.Bootstrap.Chainloader.PluginInfos.TryGetValue("com.ironman1213.b52systems", out var pi) ? pi.Instance.GetType().Assembly.GetType("B52Systems.Structure") : null;
                    if (ac == null || st == null) { Logger.LogWarning("  no aircraft or no B52Systems"); break; }
                    var rep = (string)st.GetMethod("Report").Invoke(null, new object[] { ac });
                    foreach (var line in rep.Split('\n')) Logger.LogInfo("  " + line);
                    break;
                }
                case "expectoff":   // expectoff <part> [<part>...] [<part>?...]: those parts have come off the player's jet, every other part is still on; a part marked ? may or may not be off
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var words = arg.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
                    var want = new HashSet<string>(words.Where(w => !w.EndsWith("?")));
                    var maybe = new HashSet<string>(words.Where(w => w.EndsWith("?")).Select(w => w.TrimEnd('?')));
                    var acParts2 = FindObjectsOfType<UnitPart>().Where(u => u.parentUnit == ac).ToList();
                    var off = acParts2.Where(u => u.IsDetached()).Select(u => u.name).OrderBy(s => s).ToList();
                    bool ok = want.IsSubsetOf(off) && off.All(o => want.Contains(o) || maybe.Contains(o));
                    Test(ok, $"detached parts: [{string.Join(" ", off)}], expected [{string.Join(" ", want.OrderBy(s => s))}]" + (maybe.Count > 0 ? $", may be off: [{string.Join(" ", maybe.OrderBy(s => s))}]" : ""));
                    break;
                }
                case "expectdead":   // expectdead [engine...]: exactly those engines of the player's jet have failed (Turbofan.operable false)
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                    var want = new HashSet<string>(arg.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries));
                    var dead = new List<string>();
                    foreach (var e in Resources.FindObjectsOfTypeAll<Turbofan>().Where(e => e.GetUnit() == ac && e.gameObject.scene.IsValid()).OrderBy(e => e.name))
                    {
                        bool op = (bool)typeof(Turbofan).GetField("operable", bf).GetValue(e);
                        float hp = (float)typeof(Turbofan).GetField("hitPoints", bf).GetValue(e);
                        Logger.LogInfo($"  {e.name}: {(op ? "running" : "failed")}, hp {hp:F0}, thrust {e.GetThrust() / 1000f:F1} kN");
                        if (!op) dead.Add(e.name);
                    }
                    Test(want.SetEquals(dead), $"failed engines: [{string.Join(" ", dead)}], expected [{string.Join(" ", want.OrderBy(s => s))}]");
                    break;
                }
                case "hurt":      // hurt <part substring|all> <amount>: ApplyDamage on the player's jet's parts (shading/effects, no detaching)
                case "partvis":   // partvis <part substring> on|off: show/hide every renderer of the matching parts (to see the seams they leave)
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var a = arg.Split(' ');
                    var sel = FindObjectsOfType<UnitPart>().Where(p => p.parentUnit == ac && (a[0] == "all" || p.name == a[0] || (a[0].EndsWith("*") && p.name.StartsWith(a[0].TrimEnd('*'))))).ToList();
                    foreach (var p in sel)
                    {
                        if (verb == "hurt") p.ApplyDamage(float.Parse(a[1], System.Globalization.CultureInfo.InvariantCulture), 0f, 0f, 0f);
                        else foreach (var r in p.GetComponentsInChildren<Renderer>(true).Where(r => r.GetComponentInParent<UnitPart>() == p)) r.enabled = a[1] == "on";
                    }
                    Logger.LogInfo($"  {verb} {arg}: {sel.Count} parts ({string.Join(",", sel.Select(p => p.name))})");
                    break;
                }
                case "fire":   // fire <from x y z> <to x y z> [damage]: a ray in the aircraft frame; the first collider it hits goes to the MiG plugin's Holes.Hit (as a round would), and its part takes the damage
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var a = arg.Split(' ');
                    float F(int i) => float.Parse(a[i], System.Globalization.CultureInfo.InvariantCulture);
                    var from = ac.transform.TransformPoint(new Vector3(F(0), F(1), F(2))); var to = ac.transform.TransformPoint(new Vector3(F(3), F(4), F(5)));
                    var dir = (to - from).normalized;
                    if (!Physics.Raycast(from, dir, out var fhit, (to - from).magnitude + 5f)) { Logger.LogWarning("  fire: no hit"); break; }
                    var holes = System.AppDomain.CurrentDomain.GetAssemblies().Select(x => x.GetType("MiG29Instruments.Holes")).FirstOrDefault(x => x != null);
                    var m = holes?.GetMethod("Hit", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
                    m?.Invoke(null, new object[] { fhit.collider, fhit.point, dir, 0.045f });
                    var part = fhit.collider.GetComponentInParent<UnitPart>();
                    if (part != null && a.Length > 6) part.ApplyDamage(F(6), 0f, 0f, 0f);
                    Logger.LogInfo($"  fire: hit {fhit.collider.name} part {part?.name} at {ac.transform.InverseTransformPoint(fhit.point):F2} holes {(m != null)}");
                    break;
                }
                case "warnlamp":   // warnlamp on|off: light the player's terrain-warning lamp for a screenshot (its CockpitWarningLights paused, or it would switch the lamp straight off), or hand it back
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var w = ac.GetComponentInChildren<CockpitWarningLights>(true);
                    var r = w != null ? typeof(CockpitWarningLights).GetField("terrainWarningRenderer", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.GetValue(w) as Renderer : null;
                    if (w == null || r == null) { Test(false, $"warnlamp: CockpitWarningLights {(w != null ? "found" : "missing")}, lamp {(r != null ? "found" : "missing")}"); break; }
                    bool lit = arg == "on";
                    w.enabled = !lit; r.enabled = lit;
                    Logger.LogInfo($"  warnlamp {arg}: {r.name} at {ac.transform.InverseTransformPoint(r.bounds.center):F2} (aircraft frame), {r.bounds.size.x:F2} x {r.bounds.size.y:F3} x {r.bounds.size.z:F3} m, material {(r.sharedMaterial != null ? r.sharedMaterial.name + " / " + (r.sharedMaterial.shader != null ? r.sharedMaterial.shader.name : "no shader") : "none")}");
                    break;
                }
                case "rvis":   // rvis <name prefix> on|off: show/hide the player's jet's renderers whose name starts with the prefix
                {
                    var a = arg.Split(' ');
                    int nr = 0;
                    foreach (var r in FindObjectsOfType<Renderer>(true)) if (r.name.StartsWith(a[0]) && r.GetComponentInParent<UnitPart>() != null) { r.enabled = a[1] == "on"; nr++; }
                    Logger.LogInfo($"  rvis {arg}: {nr} renderers");
                    break;
                }
                case "rnear":   // rnear <x y z> <radius>: the player's jet's renderers whose bounds come within radius of that point (aircraft frame)
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var a = arg.Split(' ');
                    float F(int i) => float.Parse(a[i], System.Globalization.CultureInfo.InvariantCulture);
                    var w = ac.transform.TransformPoint(new Vector3(F(0), F(1), F(2)));
                    foreach (var r in FindObjectsOfType<Renderer>().Where(r => r.enabled && r.GetComponentInParent<UnitPart>()?.parentUnit == ac && r.bounds.SqrDistance(w) < F(3) * F(3)))
                        Logger.LogInfo($"    {r.name} (part {r.GetComponentInParent<UnitPart>().name}) mat {r.sharedMaterial?.name} size {r.bounds.size:F2}");
                    break;
                }
                case "rabove":   // rabove <y>: the player's jet's enabled renderers reaching above that height (aircraft frame), with their extents
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    float y0 = float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture);
                    foreach (var r in FindObjectsOfType<Renderer>().Where(r => r.enabled && (r.GetComponentInParent<UnitPart>()?.parentUnit == ac || r.GetComponentInParent<Unit>() == ac)))
                    {
                        var b = r.bounds; var lo = ac.transform.InverseTransformPoint(b.min); var hi = ac.transform.InverseTransformPoint(b.max);
                        var top = Mathf.Max(lo.y, hi.y);
                        if (top > y0) Logger.LogInfo($"    {r.name} parent {r.transform.parent?.name} top {top:F2} centre {ac.transform.InverseTransformPoint(b.center):F2} size {b.size:F2} mat {r.sharedMaterial?.name}");
                    }
                    break;
                }
                case "wview":   // wview <object name> <dx dy dz> <fov> <file>: camera at the object's position + a world offset, looking at it (works on wrecks)
                {
                    var a = arg.Split(' ');
                    float F(int i) => float.Parse(a[i], System.Globalization.CultureInfo.InvariantCulture);
                    var target = FindObjectsOfType<Transform>().FirstOrDefault(x => x.name == a[0] && x.gameObject.activeInHierarchy);
                    if (target == null) { Logger.LogWarning($"  no object {a[0]}"); break; }
                    var go3 = new GameObject("devcam"); var cam = go3.AddComponent<Camera>();
                    cam.transform.position = target.position + new Vector3(F(1), F(2), F(3)); cam.transform.LookAt(target.position, Vector3.up);
                    cam.fieldOfView = F(4); cam.nearClipPlane = 0.05f; cam.farClipPlane = 2000f;
                    var main = Camera.main; if (main != null) cam.cullingMask = main.cullingMask;
                    var rt = new RenderTexture(1600, 1000, 24); cam.targetTexture = rt; cam.Render();
                    RenderTexture.active = rt; var tex = new Texture2D(1600, 1000, TextureFormat.RGB24, false);
                    tex.ReadPixels(new Rect(0, 0, 1600, 1000), 0, 0); tex.Apply(); RenderTexture.active = null;
                    File.WriteAllBytes(Path.Combine(Paths.BepInExRootPath, a[5]), tex.EncodeToPNG());
                    Destroy(tex); rt.Release(); Destroy(rt); Destroy(go3);
                    Logger.LogInfo($"  wview {a[0]} at {target.position} -> {a[5]}");
                    break;
                }
                case "glassprops":   // glassprops: every renderer of the player's jet with a glass material: on/off, then the material's shader, queue, keywords and property values
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var seen = new HashSet<Material>();
                    foreach (var r in ac.GetComponentsInChildren<Renderer>(true))
                        foreach (var m in r.sharedMaterials.Where(m => m != null && m.name.ToLowerInvariant().Contains("glass")))
                        {
                            Logger.LogInfo($"  {r.name}: enabled {r.enabled}, active {r.gameObject.activeInHierarchy}, material {m.name}");
                            if (!seen.Add(m)) continue;
                            var s = m.shader;
                            Logger.LogInfo($"    shader {s.name}, queue {m.renderQueue}, keywords [{string.Join(",", m.shaderKeywords)}]");
                            for (int i = 0; i < s.GetPropertyCount(); i++)
                            {
                                var n = s.GetPropertyName(i); var t = s.GetPropertyType(i);
                                string v = t == UnityEngine.Rendering.ShaderPropertyType.Color ? m.GetColor(n).ToString("F3")
                                         : t == UnityEngine.Rendering.ShaderPropertyType.Vector ? m.GetVector(n).ToString("F3")
                                         : t == UnityEngine.Rendering.ShaderPropertyType.Texture ? (m.GetTexture(n) != null ? m.GetTexture(n).name : "-")
                                         : m.GetFloat(n).ToString("F3");
                                Logger.LogInfo($"    {n} ({t}) = {v}");
                            }
                        }
                    break;
                }
                case "lights":   // lights: every light (type, intensity, which of layers 0/3/14 it lights, shadows), the ambient settings, and the main camera's layers
                {
                    string L(int mask) => $"0:{((mask >> 0) & 1) == 1} 3:{((mask >> 3) & 1) == 1} 14:{((mask >> 14) & 1) == 1}";
                    foreach (var l in FindObjectsOfType<Light>())
                        Logger.LogInfo($"  light {l.name} ({l.type}) on {l.enabled && l.gameObject.activeInHierarchy}, intensity {l.intensity:F2}, colour {l.color}, layers {L(l.cullingMask)}, shadows {l.shadows}, mode {l.renderMode}");
                    Logger.LogInfo($"  ambient {RenderSettings.ambientMode}, sky {RenderSettings.ambientSkyColor}, equator {RenderSettings.ambientEquatorColor}, ground {RenderSettings.ambientGroundColor}, intensity {RenderSettings.ambientIntensity:F2}, reflections {RenderSettings.defaultReflectionMode} x{RenderSettings.reflectionIntensity:F2}");
                    var cm = Camera.main; if (cm != null) Logger.LogInfo($"  main camera {cm.name}: layers {L(cm.cullingMask)}");
                    for (int i = 0; i < 32; i++) { var n = LayerMask.LayerToName(i); if (i == 0 || i == 3 || i == 14) Logger.LogInfo($"  layer {i} = {n}"); }
                    break;
                }
                case "matinfo":   // matinfo <renderer name>: that renderer of the player's jet: layer, shadows, and every property of each material
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    var r = ac != null ? ac.GetComponentsInChildren<Renderer>(true).FirstOrDefault(x => x.name == arg) : null;
                    if (r == null) { Logger.LogWarning("  no renderer " + arg); break; }
                    Logger.LogInfo($"  {r.name}: layer {r.gameObject.layer}, cast {r.shadowCastingMode}, receive {r.receiveShadows}, probes {r.reflectionProbeUsage}/{r.lightProbeUsage}");
                    foreach (var m in r.sharedMaterials.Where(m => m != null))
                    {
                        var s = m.shader;
                        Logger.LogInfo($"    material {m.name}: shader {s.name}, queue {m.renderQueue}, keywords [{string.Join(",", m.shaderKeywords)}]");
                        for (int i = 0; i < s.GetPropertyCount(); i++)
                        {
                            var n = s.GetPropertyName(i); var t = s.GetPropertyType(i);
                            string v = t == UnityEngine.Rendering.ShaderPropertyType.Color ? m.GetColor(n).ToString("F3")
                                     : t == UnityEngine.Rendering.ShaderPropertyType.Vector ? m.GetVector(n).ToString("F3")
                                     : t == UnityEngine.Rendering.ShaderPropertyType.Texture ? (m.GetTexture(n) != null ? m.GetTexture(n).name : "-")
                                     : m.GetFloat(n).ToString("F3");
                            if (!n.StartsWith("unity_")) Logger.LogInfo($"      {n} = {v}");
                        }
                    }
                    break;
                }
                case "glasspass":   // glasspass [<pass> on|off]: the player's jet's glass shader passes (ShadowCaster etc.) and whether each is enabled; with arguments, switch one on that jet's own copy
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var a = arg.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
                    foreach (var r in ac.GetComponentsInChildren<Renderer>(true))
                    {
                        var mats = r.sharedMaterials; bool changed = false;
                        for (int i = 0; i < mats.Length; i++)
                        {
                            var m = mats[i];
                            if (m == null || !m.name.ToLowerInvariant().Contains("glass")) continue;
                            if (a.Length >= 2)
                            {
                                if (!m.name.EndsWith("(test)")) { m = mats[i] = new Material(m) { name = m.name + " (test)" }; changed = true; }
                                m.SetShaderPassEnabled(a[0], a[1] == "on");
                            }
                            var passes = new List<string>();
                            for (int p = 0; p < m.passCount; p++) passes.Add($"{m.GetPassName(p)}={(m.GetShaderPassEnabled(m.GetPassName(p)) ? "on" : "off")}");
                            Logger.LogInfo($"  {r.name} [{m.name}] cast {r.shadowCastingMode}: {string.Join(" ", passes)}");
                        }
                        if (changed) r.sharedMaterials = mats;
                    }
                    break;
                }
                case "glassset":   // glassset <property> <v> [g b a]: set a float (one value) or colour (four) on the player's jet's glass (its own copy of the material, runtime only)
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var a = arg.Split(' ');
                    float F(int i) => float.Parse(a[i], System.Globalization.CultureInfo.InvariantCulture);
                    int n = 0;
                    foreach (var r in ac.GetComponentsInChildren<Renderer>(true))
                    {
                        var mats = r.sharedMaterials; bool changed = false;
                        for (int i = 0; i < mats.Length; i++)
                        {
                            if (mats[i] == null || !mats[i].name.ToLowerInvariant().Contains("glass")) continue;
                            if (!mats[i].name.EndsWith("(test)")) { mats[i] = new Material(mats[i]) { name = mats[i].name + " (test)" }; changed = true; }
                            if (a.Length >= 5) mats[i].SetColor(a[0], new Color(F(1), F(2), F(3), F(4))); else mats[i].SetFloat(a[0], F(1));
                            n++;
                        }
                        if (changed) r.sharedMaterials = mats;
                    }
                    Logger.LogInfo($"  glassset {arg}: {n} glass slots");
                    break;
                }
                case "shaderprops":   // shaderprops: the skin shader's properties
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var r = ac.GetComponentsInChildren<Renderer>(true).First(x => x.name.StartsWith("MiG29_skin"));
                    var s = r.sharedMaterial.shader;
                    Logger.LogInfo($"  shader {s.name} keywords {string.Join(",", r.sharedMaterial.shaderKeywords)}");
                    for (int i = 0; i < s.GetPropertyCount(); i++) Logger.LogInfo($"  prop {s.GetPropertyName(i)} {s.GetPropertyType(i)} {s.GetPropertyDescription(i)}");
                    break;
                }
                case "cfgset":   // cfgset <plugin GUID>|<section>|<key>|<value>: sets a plugin's config entry live (SettingChanged fires)
                {
                    var a = arg.Split('|');
                    if (a.Length < 4) { Logger.LogWarning("  cfgset guid|section|key|value"); break; }
                    if (!BepInEx.Bootstrap.Chainloader.PluginInfos.TryGetValue(a[0], out var pi)) { Logger.LogWarning("  no plugin " + a[0]); break; }
                    var cfg = pi.Instance.Config;
                    var def = new BepInEx.Configuration.ConfigDefinition(a[1], a[2]);
                    if (!cfg.ContainsKey(def)) { Logger.LogWarning($"  no entry {a[1]}/{a[2]}"); break; }
                    var e = cfg[def];   // any type: the value is converted from its text form (true/false, numbers, strings)
                    try { e.SetSerializedValue(a[3]); Logger.LogInfo($"  {a[1]}/{a[2]} = {e.BoxedValue}"); } catch (System.Exception ex) { Logger.LogWarning("  " + ex.Message); }
                    break;
                }
                case "texlimit":   // texlimit <n>: QualitySettings.globalTextureMipmapLimit (0 full, 1 half, 2 quarter: the game's Texture Quality)
                    QualitySettings.globalTextureMipmapLimit = int.Parse(arg);
                    Logger.LogInfo($"  globalTextureMipmapLimit {QualitySettings.globalTextureMipmapLimit}");
                    break;
                case "lodbias":   // lodbias <v>: QualitySettings.lodBias (small values force the distance levels up close)
                    QualitySettings.lodBias = float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture);
                    Logger.LogInfo($"  lodBias {QualitySettings.lodBias}");
                    break;
                case "parts":   // parts: every part of the player's jet: joints intact / total, hit points, own rigidbody or merged
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
                    int broken = 0, total = 0;
                    foreach (var p in FindObjectsOfType<UnitPart>().Where(p => p.parentUnit == ac).OrderBy(p => p.name))
                    {
                        var joints = p.GetType().GetField("joints", bf)?.GetValue(p) as System.Array;
                        int n = joints?.Length ?? 0, ok = 0;
                        if (joints != null) foreach (var j in joints) { var jj = j.GetType().GetField("joint", bf)?.GetValue(j) as Joint; if (jj != null) ok++; }
                        total += n; broken += n - ok;
                        var hp = p.GetType().GetField("hitPoints", bf)?.GetValue(p);
                        var mp = p.transform.Find("MiG29_massprops"); Logger.LogInfo($"  {p.name}: joints {ok}/{n} hp {hp} {(p.rb != null && p.rb != ac.rb ? "own rb" : "merged")} pos {ac.transform.InverseTransformPoint(p.transform.position):F2} com {(p.rb != null ? p.rb.centerOfMass.ToString("F3") : "-")} tuned {(mp != null ? mp.localPosition.ToString("F3") : "-")}");
                    }
                    Logger.LogInfo($"  parts summary: {broken} of {total} joints broken, alt {ac.radarAlt:F1} speed {ac.speed:F1}");
                    // A rigid airframe (the B-52's default) has no joints at all: every part shares the aircraft's rigidbody.
                    // Then "intact" means no part has come off.
                    var acParts = FindObjectsOfType<UnitPart>().Where(p => p.parentUnit == ac).ToList();
                    if (acParts.All(p => p.rb == null || p.rb == ac.rb))
                    {
                        int off = acParts.Count(p => p.IsDetached());
                        Test(off == 0, $"parts: rigid airframe, {off} of {acParts.Count} parts detached");
                    }
                    else Test(broken == 0, $"parts: {broken} of {total} joints broken");
                    break;
                }
                case "gtest":   // gtest <pitch deg> [log]: player's jet to 1,500 m up at 220 m/s, then nose up by that much; logs g and how far each part moves off the root
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var ga = arg.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
                    hud.StartCoroutine(GTest(ac, float.Parse(ga[0], System.Globalization.CultureInfo.InvariantCulture), !(ga.Length > 1 && ga[1] == "log")));
                    break;
                }
                case "pickac":   // pickac <definition name>: clicks the aircraft selection button for that aircraft (exact name, e.g. MiG29SMT)
                {
                    var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
                    bool done = false;
                    foreach (var b in FindObjectsOfType<MonoBehaviour>().Where(m => m.GetType().Name == "AircraftSelectionButton"))
                    {
                        var def = b.GetType().GetField("definition", bf)?.GetValue(b) as UnityEngine.Object;
                        if (def == null || def.name != arg) continue;
                        var btn = b.GetType().GetField("button", bf)?.GetValue(b) as UnityEngine.UI.Button;
                        btn?.onClick.Invoke();
                        Logger.LogInfo($"  picked {def.name}"); done = true; break;
                    }
                    if (!done) Logger.LogWarning("  no aircraft button for " + arg + "; have: " + string.Join(", ", FindObjectsOfType<MonoBehaviour>().Where(m => m.GetType().Name == "AircraftSelectionButton").Select(m => (m.GetType().GetField("definition", bf)?.GetValue(m) as UnityEngine.Object)?.name)));
                    break;
                }
                case "mkgauge":   // mkgauge <object name>: a small cube under the player's cockpit with that name, then NO Gauges' AttachAll
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var parent = ac.cockpit != null ? ((Component)ac.cockpit).transform : ac.transform;
                    var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    Destroy(cube.GetComponent<Collider>());
                    cube.name = arg; cube.transform.SetParent(parent, false); cube.transform.localScale = Vector3.one * 0.05f;
                    var gs = System.Type.GetType("NOGauges.GaugeSystem, NOGauges");
                    var n = gs?.GetMethod("AttachAll")?.Invoke(null, new object[] { ac });
                    Logger.LogInfo($"  made {arg}; AttachAll -> {n}");
                    break;
                }
                case "gauges":   // every NO Gauges element on the player's aircraft: spec, current value, pose
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var gt = System.Type.GetType("NOGauges.Gauge, NOGauges");
                    if (gt == null) { Logger.LogWarning("  NO Gauges not loaded"); break; }
                    foreach (var g in FindObjectsOfType(gt).Cast<Component>())
                    {
                        var mv = (Transform)gt.GetProperty("Moving").GetValue(g);
                        var r = g.GetComponent<Renderer>();
                        Logger.LogInfo($"  {g.name}: {gt.GetProperty("Spec").GetValue(g)} current {gt.GetProperty("Current").GetValue(g)} euler {mv.localEulerAngles:F1} pos {mv.localPosition:F3} renderer {(r != null ? r.enabled.ToString() : "-")}");
                    }
                    break;
                }
                case "state":   // speed, radar alt, throttle, gear of the player's jet
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var inp = ac.GetInputs();
                    Logger.LogInfo($"  speed {ac.speed:F1} m/s, radar alt {ac.radarAlt:F2}, throttle {(inp != null ? inp.throttle : -1f):F2}, gear {ac.gearState}, chute {ChuteOut()}, g {ac.gForce:F2}, pitch {Pitch(ac):F1}");
                    break;
                }
                case "gwatch":   // gwatch <seconds>: the player's jet's lowest and highest g (Aircraft.gForce) each second, and its speed and pitch
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    StartCoroutine(GWatch(ac, float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture)));
                    break;
                }
                case "setgear":   // setgear true|false
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    ac.SetGear(bool.Parse(arg));
                    Logger.LogInfo($"  gear {arg}, state {ac.gearState}");
                    break;
                }
                case "under":   // under <hardpoint>: every enabled renderer of the aircraft whose bounds cover the hardpoint's x/z, with its bottom height relative to the hardpoint (hardpoint frame)
                {
                    var hp = Resources.FindObjectsOfTypeAll<Transform>().FirstOrDefault(x => x.gameObject.scene.IsValid() && x.gameObject.activeInHierarchy && x.name == arg);
                    if (hp == null) { Logger.LogWarning("  no " + arg); break; }
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    foreach (var r in FindObjectsOfType<Renderer>().Where(r => r.enabled && r.gameObject.activeInHierarchy && r.transform.IsChildOf(hp.root) && !r.transform.IsChildOf(hp)))
                    {
                        var mf = r.GetComponent<MeshFilter>(); if (mf == null || mf.sharedMesh == null) continue;
                        var b = mf.sharedMesh.bounds; float minY = float.MaxValue, maxY = float.MinValue, minX = float.MaxValue, maxX = float.MinValue, minZ = float.MaxValue, maxZ = float.MinValue;
                        foreach (var c in new[] { new Vector3(-1, -1, -1), new Vector3(1, -1, -1), new Vector3(-1, 1, -1), new Vector3(1, 1, -1), new Vector3(-1, -1, 1), new Vector3(1, -1, 1), new Vector3(-1, 1, 1), new Vector3(1, 1, 1) })
                        {
                            var p = hp.InverseTransformPoint(r.transform.TransformPoint(b.center + Vector3.Scale(b.extents, c)));
                            minY = Mathf.Min(minY, p.y); maxY = Mathf.Max(maxY, p.y); minX = Mathf.Min(minX, p.x); maxX = Mathf.Max(maxX, p.x); minZ = Mathf.Min(minZ, p.z); maxZ = Mathf.Max(maxZ, p.z);
                        }
                        if (minX > 0.15f || maxX < -0.15f || minZ > 0.5f || maxZ < -0.5f || minY > 0.6f) continue;
                        Logger.LogInfo($"  {arg} / {r.transform.parent?.name}/{r.name}: y {minY:F3}..{maxY:F3} x {minX:F2}..{maxX:F2} z {minZ:F2}..{maxZ:F2}");
                    }
                    break;
                }
                case "hps":   // every hardpoint: forward direction and euler in the aircraft's frame
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    Transform rootT = ac != null ? ac.transform : null;
                    foreach (var t in Resources.FindObjectsOfTypeAll<Transform>().Where(x => x.gameObject.scene.IsValid() && x.name.StartsWith("hardpoint_")).OrderBy(x => x.name))
                    {
                        var r = rootT != null ? rootT : t.root;
                        var rel = Quaternion.Inverse(r.rotation) * t.rotation;
                        Logger.LogInfo($"  {t.name}: fwd {r.InverseTransformDirection(t.forward):F3} up {r.InverseTransformDirection(t.up):F3} euler {rel.eulerAngles:F2} pos {r.InverseTransformPoint(t.position):F3}");
                    }
                    break;
                }
                case "stores":   // each store's mesh under a hardpoint: pitch of its forward axis relative to the aircraft (deg, + = nose up)
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    var root = ac != null ? ac.transform : null;
                    foreach (var hp in Resources.FindObjectsOfTypeAll<Transform>().Where(x => x.gameObject.scene.IsValid() && x.gameObject.activeInHierarchy && x.name.StartsWith("hardpoint_pylon")).OrderBy(x => x.name))
                        foreach (var r in hp.GetComponentsInChildren<MeshRenderer>().Where(r => r.enabled))
                        {
                            var f = (root != null ? root : hp.root).InverseTransformDirection(r.transform.forward);
                            Logger.LogInfo($"  {hp.name}/{r.transform.parent?.name}/{r.name}: pitch {Mathf.Atan2(f.y, f.z) * Mathf.Rad2Deg:F2} yaw {Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg:F2}");
                        }
                    break;
                }
                case "fuel":   // fuel <0..1>: set every tank of the player's aircraft to that fraction through FuelTank.Refuel (it sets, not adds; part masses follow), then log the mass
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    float frac = arg == "full" ? 1f : float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture);
                    int tanks = 0;
                    foreach (var tank in ac.GetFuelTanks()) { tanks++; tank.Refuel(frac); }
                    Logger.LogInfo($"  fuel: {tanks} tanks set to {frac:F2}, fuel level {ac.GetFuelLevel():F2}, rigidbody mass {(ac.rb != null ? ac.rb.mass : 0f):F0} kg (updates next physics step)");
                    break;
                }
                case "mass":   // mass: the player's aircraft's rigidbody mass and fuel level
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    Logger.LogInfo($"  mass {(ac.rb != null ? ac.rb.mass : 0f):F0} kg, fuel level {ac.GetFuelLevel():F2}");
                    break;
                }
                case "bayfit":   // bayfit [margin m]: every B-52 bay rack, loaded (inactive) on the player's B-52's bay hardpoint and measured against the bay (the bombBay mesh's box): one PASS/FAIL line per rack
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    float margin = arg.Length > 0 ? float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture) : 0.05f;
                    var all = ac.GetComponentsInChildren<Transform>(true);
                    var mount = all.FirstOrDefault(t => t.name == "bayMount"); var bay = all.FirstOrDefault(t => t.name == "bombBay");
                    if (mount == null) { Logger.LogWarning("  no bayMount"); break; }
                    Bounds Box(Transform root, Transform frame)   // mesh bounds of everything under root, in frame's space
                    {
                        var b = new Bounds(); bool any = false;
                        foreach (var mf in root.GetComponentsInChildren<MeshFilter>(true))
                        {
                            if (mf.sharedMesh == null) continue;
                            var mr = mf.GetComponent<MeshRenderer>(); if (mr != null && !mr.enabled) continue;   // hidden (a munition's game mesh under its own model)
                            var mb = mf.sharedMesh.bounds;
                            for (int c = 0; c < 8; c++)
                            {
                                var p = frame.InverseTransformPoint(mf.transform.TransformPoint(mb.center + Vector3.Scale(mb.extents, new Vector3((c & 1) == 0 ? -1 : 1, (c & 2) == 0 ? -1 : 1, (c & 4) == 0 ? -1 : 1))));
                                if (!any) { b = new Bounds(p, Vector3.zero); any = true; } else b.Encapsulate(p);
                            }
                        }
                        return b;
                    }
                    var bayBox = bay != null && bay.GetComponentInChildren<MeshFilter>(true) != null ? Box(bay, mount) : new Bounds(Vector3.zero, new Vector3(1.7f, 1.8f, 10.3f));
                    Logger.LogInfo($"  bay box in the hardpoint's frame: min {bayBox.min:F2} max {bayBox.max:F2}{(bay == null ? " (fallback: no bombBay mesh)" : "")}");
                    var racks = Resources.FindObjectsOfTypeAll<WeaponMount>().Where(m => m.name.StartsWith("B52_") && m.name.Contains("_bayx") && m.prefab != null).OrderBy(m => m.name).ToList();
                    foreach (var m in racks)
                    {
                        var holder = new GameObject("bayfit"); holder.SetActive(false);
                        holder.transform.SetParent(mount, false);
                        var rack = Instantiate(m.prefab, holder.transform, false);
                        var rb = Box(rack.transform, mount);
                        Destroy(holder);
                        float over = Mathf.Max(Mathf.Max(bayBox.min.x - rb.min.x, rb.max.x - bayBox.max.x), Mathf.Max(bayBox.min.z - rb.min.z, rb.max.z - bayBox.max.z));
                        float roof = rb.max.y - bayBox.max.y, below = bayBox.min.y - rb.min.y;
                        Test(Mathf.Max(over, roof, below) <= margin,
                             $"bay fit {m.name}: stores min {rb.min:F2} max {rb.max:F2}; past the bay sides/ends {Mathf.Max(over, 0f):F2} m, roof {Mathf.Max(roof, 0f):F2} m, door line {Mathf.Max(below, 0f):F2} m");
                    }
                    break;
                }
                case "hud":   // hud: the B-52's HUD readout state (help card shown yet, card open, flash message, status lines); passes if the help card has shown itself once this session
                {
                    var t = HudType(); if (t == null) { Logger.LogWarning("  no HudReadout"); break; }
                    var bf = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic;
                    bool shown = (bool)t.GetField("cardShownOnce", bf).GetValue(null), open = (bool)t.GetField("cardOpen", bf).GetValue(null);
                    var status = t.GetField("status", bf).GetValue(null) as System.Collections.IDictionary;
                    Logger.LogInfo($"  hud: flash '{t.GetField("flash", bf).GetValue(null)}', status [{string.Join("; ", status.Values.Cast<object>())}], card open {open}");
                    Test(shown, "help card showed itself on the first flight of the session");
                    break;
                }
                case "helpcard":   // helpcard on|off: open or close the B-52's key card as Shift+F1 would (for a screenshot)
                {
                    var t = HudType(); if (t == null) { Logger.LogWarning("  no HudReadout"); break; }
                    t.GetField("cardOpen", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic).SetValue(null, arg != "off");
                    break;
                }
                case "hudwatch":   // hudwatch <seconds> <text>: passes if a B-52 HUD message containing <text> appears within that time (runs alongside the next commands)
                {
                    var a = arg.Split(new[] { ' ' }, 2);
                    StartCoroutine(HudWatch(float.Parse(a[0], System.Globalization.CultureInfo.InvariantCulture), a.Length > 1 ? a[1] : ""));
                    break;
                }
                case "spawnai":   // spawnai <aircraft jsonKey>: the heavy hangar nearest the player (else the nearest hangar) spawns an AI-flown aircraft of that type, as a mission would; "trackai" follows it
                {
                    var hud = SceneSingleton<CombatHUD>.i; var me = hud != null ? hud.aircraft : null;
                    var def = Resources.FindObjectsOfTypeAll<AircraftDefinition>().FirstOrDefault(d => d.jsonKey == arg);
                    if (def == null) { Logger.LogWarning("  no aircraft definition " + arg); break; }
                    var from = me != null ? me.transform.position : Vector3.zero;
                    var hangars = FindObjectsOfType<Hangar>().Where(h => h.attachedUnit != null && h.attachedUnit.definition != null).ToList();
                    var hangar = hangars.Where(h => h.attachedUnit.definition.jsonKey == "hangar_heavy").OrderBy(h => (h.transform.position - from).sqrMagnitude).FirstOrDefault()
                                 ?? hangars.OrderBy(h => (h.transform.position - from).sqrMagnitude).FirstOrDefault();
                    if (hangar == null) { Logger.LogWarning("  no hangar"); break; }
                    var res = hangar.TrySpawnAircraft(null, def, default(LiveryKey), null, null, 0.6f);
                    aiDef = def; aiSince = Time.time;
                    Logger.LogInfo($"  spawnai {def.unitName} from {hangar.attachedUnit.definition.unitName} at {hangar.parentAirbase?.name}: allowed {res.Allowed}, delayed {res.DelayedSpawn}");
                    if (!res.Allowed) StartCoroutine(SpawnAiDirect(hangar, def));   // the hangar refused player-less spawns: do what it does ourselves
                    break;
                }
                case "trackai":   // trackai <seconds>: follow the AI aircraft "spawnai" made (waits up to 60 s for it to roll out of the hangar)
                {
                    StartCoroutine(TrackAi(float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture)));
                    break;
                }
                case "track":   // track <seconds>: log the player's aircraft every 2 s (speed, height, pilot state, distance moved); at the end: did it fly, and how much it bobbed in level flight
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    StartCoroutine(Track(ac, float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture)));
                    break;
                }
                case "hld":   // hld: every HighLiftDevice (flaps/slats) on the player's aircraft: deployed position, speed and alpha settings, with the aircraft's speed
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
                    object F(object o, string n) => o.GetType().GetField(n, bf)?.GetValue(o);
                    foreach (var h in ac.GetComponentsInChildren<HighLiftDevice>(true))
                        Logger.LogInfo($"  hld {h.name}: position {F(h, "position"):0.00}, speed deployed/retracted {F(h, "speedDeployed")}/{F(h, "speedRetracted")} m/s, alphaMin {F(h, "alphaMin")}, alphaFactor {F(h, "alphaFactor")}, area {F(h, "partAreaRetracted")} -> {F(h, "partAreaDeployed")}; aircraft {ac.speed:F1} m/s");
                    break;
                }
                case "cpinv":   // cpinv [radius m, default 4]: every renderer, canvas and text near the pilot's eye, in the aircraft frame: path, layer, on/off, centre, size, and whether its centre is inside the hull
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    float radius = arg.Length > 0 ? float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture) : 4f;
                    var cam = Camera.main; var eye = cam != null ? cam.transform.position : ac.transform.TransformPoint(new Vector3(-0.55f, 0.8f, 24.6f));
                    string Path(Transform t) { var n = t.name; for (int i = 0; i < 3 && t.parent != null; i++) { t = t.parent; n = t.name + "/" + n; } return n; }
                    var hull = ac.GetComponentsInChildren<Collider>(true).Where(c => c.GetComponentInParent<UnitPart>() != null && c.GetComponentInParent<UnitPart>().name == "cockpit" && !c.isTrigger).ToList();
                    bool Inside(Vector3 w)   // a ray from the cabin axis out through the point must meet the cockpit hull beyond it
                    {
                        var l = ac.transform.InverseTransformPoint(w); var axis = ac.transform.TransformPoint(new Vector3(0f, 0.35f, l.z));
                        var d = w - axis; if (d.magnitude < 0.05f) return true;
                        foreach (var c in hull) if (c.Raycast(new Ray(w, d.normalized), out _, 8f)) return true;
                        return false;
                    }
                    var items = new System.Collections.Generic.List<(float dist, string line)>();
                    foreach (var r in Resources.FindObjectsOfTypeAll<Renderer>().Where(r => r.gameObject.scene.IsValid()))
                    {
                        var c = r.bounds.center; float dist = Vector3.Distance(c, eye);
                        if (dist > radius || r.GetComponentInParent<Aircraft>() != ac && r.transform.root != ac.transform.root) continue;
                        var lc = ac.transform.InverseTransformPoint(c);
                        items.Add((dist, $"R {Path(r.transform)} [{r.GetType().Name}] layer {r.gameObject.layer} {(r.gameObject.activeInHierarchy && r.enabled ? "on" : "off")} at {lc:F2} size {r.bounds.size:F2} {(Inside(c) ? "" : "OUTSIDE HULL")}"));
                    }
                    foreach (var cv in Resources.FindObjectsOfTypeAll<Canvas>().Where(x => x.gameObject.scene.IsValid() && x.renderMode == RenderMode.WorldSpace))
                    {
                        var c = cv.transform.position; float dist = Vector3.Distance(c, eye);
                        if (dist > radius) continue;
                        var lc = ac.transform.InverseTransformPoint(c);
                        items.Add((dist, $"C {Path(cv.transform)} layer {cv.gameObject.layer} {(cv.gameObject.activeInHierarchy && cv.enabled ? "on" : "off")} at {lc:F2} scale {cv.transform.lossyScale.x:F4} {(Inside(c) ? "" : "OUTSIDE HULL")}"));
                    }
                    Logger.LogInfo($"  cpinv: eye at {ac.transform.InverseTransformPoint(eye):F2}, {items.Count} items within {radius} m, hull colliders {hull.Count}");
                    foreach (var it in items.OrderBy(x => x.dist)) Logger.LogInfo("  " + it.line);
                    break;
                }
                case "crewvis":   // crewvis on|off: show (or hide again) the crew's bodies and seats on the player's aircraft, which the game hides in cockpit view, for a screenshot
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null || ac.pilots == null) { Logger.LogWarning("  no aircraft"); break; }
                    int n = 0;
                    foreach (var pl in ac.pilots.Where(x => x != null))
                        foreach (var r in pl.GetComponentsInChildren<Renderer>(true)) { r.enabled = arg != "off"; n++; }
                    Logger.LogInfo($"  crew renderers {(arg != "off" ? "shown" : "hidden")}: {n}");
                    break;
                }
                case "expectac":   // expectac <jsonKey>: check the player is flying that aircraft (if the spawn clicks missed, the rest of the scenario would shoot another one)
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    var key = ac != null && ac.definition != null ? ac.definition.jsonKey : "none";
                    Test(key == arg, $"player aircraft is {arg} (got {key})");
                    break;
                }
                case "camstate":   // camstate orbit|cockpit|chase: switch the game's camera, so the aircraft renders as in that view (cockpit view hides the exterior, the others hide the cockpit list)
                {
                    var csm = FindObjectOfType<CameraStateManager>();
                    if (csm == null) { Logger.LogWarning("  no CameraStateManager"); break; }
                    CameraBaseState st = arg == "cockpit" ? csm.cockpitState : arg == "chase" ? (CameraBaseState)csm.chaseState : csm.orbitState;
                    csm.SwitchState(st);
                    Logger.LogInfo($"  camstate {arg}: now {csm.currentState?.GetType().Name}");
                    break;
                }
                case "bayopen":   // bayopen [seconds]: open every bay door on the player's aircraft for that long (default 60 s), for screenshots of the bay
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no player aircraft"); break; }
                    float secs = string.IsNullOrEmpty(arg) ? 60f : float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture);
                    var doors = ac.GetComponentsInChildren<BayDoor>(true);
                    foreach (var d in doors) d.OpenDoor(secs);
                    Logger.LogInfo($"  bayopen: {doors.Length} doors open for {secs:F0} s");
                    break;
                }
                case "forcelod":   // forcelod <level>|off: pin the player's aircraft to one LOD level (0 = full detail, 1 = the distant model), for close-up screenshots
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    var lod = ac != null ? ac.GetComponent<LODGroup>() : null;
                    if (lod == null) { Logger.LogWarning("  no LODGroup on the player's aircraft"); break; }
                    lod.ForceLOD(arg == "off" ? -1 : int.Parse(arg));
                    var lods = lod.GetLODs();
                    Logger.LogInfo($"  forcelod {arg}: {lods.Length} levels ({string.Join(", ", lods.Select(l => $"{l.renderers.Length} renderers from {l.screenRelativeTransitionHeight:P0}"))})");
                    break;
                }
                case "emitfx":   // emitfx <name part> <count>: make the player's particle systems whose object name contains <name part> emit, e.g. the tyre dust, for a screenshot
                {
                    var a = arg.Split(' ');
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var ps = ac.GetComponentsInChildren<ParticleSystem>(true).Where(p => p.name.Contains(a[0])).ToList();
                    foreach (var p in ps) { p.gameObject.SetActive(true); p.Emit(int.Parse(a[1])); }
                    Logger.LogInfo($"  emitfx {a[0]}: {ps.Count} systems ({string.Join(", ", ps.Select(p => p.name + " " + (p.GetComponent<ParticleSystemRenderer>()?.sharedMaterial?.name ?? "NO MATERIAL")))})");
                    break;
                }
                case "cpfill":   // cpfill <k>: give the cockpit interior's paint an emission of k x its own colour (the builder's fill light), to compare levels in screenshots
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    var ci = ac != null ? ac.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "cockpit_int") : null;
                    if (ci == null) { Logger.LogWarning("  no cockpit_int"); break; }
                    float k = float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture);
                    var done = new HashSet<Material>();
                    foreach (var r in ci.GetComponentsInChildren<Renderer>(true))
                        foreach (var m in r.sharedMaterials)
                        {
                            if (m == null || !m.name.StartsWith("B52_CP_") || m.name.StartsWith("B52_CP_MFD") || !done.Add(m)) continue;
                            m.EnableKeyword("_EMISSION");
                            if (m.HasProperty("_BaseMap") && m.GetTexture("_BaseMap") != null) m.SetTexture("_EmissionMap", m.GetTexture("_BaseMap"));
                            m.SetColor("_EmissionColor", (m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : Color.white) * k);
                        }
                    Logger.LogInfo($"  cockpit fill {k:F2} on {done.Count} materials: {string.Join(", ", done.Select(m => m.name))}");
                    break;
                }
                case "tod":   // tod <hours>: set the time of day (0-24) with the game's lighting, sky and reflections updated at once
                {
                    var li = NetworkSceneSingleton<LevelInfo>.i;
                    if (li == null) { Logger.LogWarning("  no LevelInfo"); break; }
                    li.SetTimeOfDay(float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture));
                    Logger.LogInfo($"  time of day {li.timeOfDay:F1} h, ambient light {li.GetAmbientLight():F3}");
                    break;
                }
                case "nvg":   // nvg on|off: switch the game's night vision as its key would (it takes effect on its next Update)
                {
                    var nv = NightVision.i;
                    var vol = nv != null ? HarmonyLib.AccessTools.Field(typeof(NightVision), "postProcessing").GetValue(nv) as Behaviour : null;
                    if (vol == null) { Logger.LogWarning("  no night vision"); break; }
                    bool want = arg.Trim() == "on";
                    var sel = HarmonyLib.AccessTools.Field(typeof(NightVision), "nightVisSelected");
                    sel.SetValue(nv, want);   // as Toggle does, without its block while a menu or the cursor is up
                    Logger.LogInfo($"  night vision {(want ? "on" : "off")} (selected {(bool)sel.GetValue(nv)})");
                    break;
                }
                case "ignition":   // ignition on|off: the engines' switch, as the game's Toggle Engine key (0.35's BootHandler turns it off for a jet spawned on the ground in cockpit view, until the first throttle)
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    bool on = arg.Trim() != "off", was = ac.Ignition;
                    if (was != on) ac.CmdToggleIgnition();
                    // as the key does: the first use of the engines counts as the first throttle, handled. (The start-up
                    // screen otherwise toggles the switch itself at the first throttle, turning engines switched on here off.)
                    if (ac.TryGetPilotPlayerState(out var ps))
                    {
                        var used = typeof(PilotPlayerState).GetField("hasUsedThrottle", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                        var ev = typeof(PilotPlayerState).GetField("OnFirstThrottleUse", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                        if (used != null && !(bool)used.GetValue(ps))
                        {
                            used.SetValue(ps, true);
                            (ev?.GetValue(ps) as System.Action<bool>)?.Invoke(true);
                        }
                    }
                    Logger.LogInfo($"  ignition {(was ? "on" : "off")} -> {(ac.Ignition ? "on" : "off")}");
                    break;
                }
                case "b52live":   // b52live: checks on the player's own B-52 (B52Check.Live: crab reset, engine sound, altimeter) and its fans turning
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    B52Check.Live(ac, Logger, Test);
                    StartCoroutine(FansTurn(ac));
                    break;
                }
                case "crabshow":   // crabshow <deg>: set the crosswind crab on the player's B-52 as the keys would (for a HUD screenshot); crabshow 0 clears it
                {
                    var gear = BepInEx.Bootstrap.Chainloader.PluginInfos.TryGetValue("com.ironman1213.b52systems", out var pi) ? pi.Instance.GetType().Assembly.GetType("B52Systems.GearSystem") : null;
                    gear?.GetField("CrabSelected", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public)
                        ?.SetValue(null, float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture));
                    Logger.LogInfo($"  crab {arg} deg");
                    break;
                }
                case "crew":   // crew [count]: every crew member of the player's aircraft: station (aircraft frame), facing, hit points, dead / ejected; passes if there are that many
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null || ac.pilots == null) { Logger.LogWarning("  no aircraft"); break; }
                    var hpF = typeof(Pilot).GetField("hitPoints", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                    foreach (var pl in ac.pilots.Where(x => x != null))
                    {
                        var at = ac.transform.InverseTransformPoint(pl.transform.position);
                        bool aft = Vector3.Dot(pl.transform.forward, ac.transform.forward) < 0;
                        Logger.LogInfo($"  {pl.name}: at {at:F2}, facing {(aft ? "aft" : "forward")}, hp {(float)hpF.GetValue(pl):F0}, seat {pl.HasEjectionSeat()}, dead {pl.dead}, ejected {pl.ejected}");
                    }
                    if (arg.Length > 0) Test(ac.pilots.Length == int.Parse(arg), $"crew: {ac.pilots.Length} ({string.Join(", ", ac.pilots.Select(x => x.name))}), expected {arg}");
                    break;
                }
                case "tanks":   // tanks: every fuel tank of the player's aircraft: its part, where it sits (aircraft frame, and from the part's pivot), fuel, leak rate, fire
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    foreach (var t in ac.GetFuelTanks()) Logger.LogInfo("  " + TankLine(ac, t));
                    break;
                }
                case "expecttank":   // expecttank <part> leak|fire|dry|sealed: the tank on that part is leaking, burning, empty, or neither leaking nor burning
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var a = arg.Split(' ');
                    var t = ac.GetFuelTanks().FirstOrDefault(x => TankPart(x)?.name == a[0]);
                    if (t == null) { Test(false, $"no tank on {a[0]}"); break; }
                    float leak = TankF(t, "leakRate"); bool fire = TankB(t, "onFire");
                    bool ok = a[1] == "leak" ? leak > 0 : a[1] == "fire" ? fire : a[1] == "dry" ? t.fuelMass <= 0 : leak <= 0 && !fire;
                    Test(ok, $"tank {a[0]} {a[1]}: {TankLine(ac, t)}");
                    break;
                }
                case "fuelwatch":   // fuelwatch <seconds> <part...>: fly that long; passes if fuel came only out of the tanks on the named parts (and the leaking ones)
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var a = arg.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
                    StartCoroutine(FuelWatch(ac, float.Parse(a[0], System.Globalization.CultureInfo.InvariantCulture), new HashSet<string>(a.Skip(1))));
                    break;
                }
                case "ejectwatch":   // ejectwatch <seconds>: eject, then follow each crewman's first 1.5 s in the aircraft frame; passes if the lower deck's two went down through the belly and the rest up
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    StartCoroutine(EjectWatch(ac, float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture)));
                    break;
                }
                case "eject":   // eject: the player's aircraft starts its ejection sequence; passes if the crew's seats leave it within 5 s
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    StartCoroutine(Eject(ac));
                    break;
                }
                case "b52check":   // B-52 mod checks (B52Check.cs): "[TEST] PASS/FAIL" lines
                    B52Check.Run(Logger, Test);
                    break;
                case "loadout":   // loadout <station name part> <mount jsonKey|none>: change one station of the player's loadout (TailGun.cs)
                    TailGun.Loadout(arg, Logger, Test);
                    break;
                case "spawnhostile":   // spawnhostile <jsonKey> <m> <bearing deg, 180 astern> [m/s] [loadout index]: an AI aircraft of the other side (TailGun.cs)
                    TailGun.SpawnHostile(arg, Logger);
                    break;
                case "spawnground":   // spawnground <vehicle jsonKey> <m> <bearing deg>: an enemy vehicle on the ground there, holding position; no key lists those with a radar (TailGun.cs)
                    TailGun.SpawnGround(arg, Logger);
                    break;
                case "jamwatch":   // jamwatch <seconds>: every jamming of an enemy unit in that time (who jammed whom, how hard); passes if a MALD-J jammed a radar
                    StartCoroutine(JamWatch(float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture)));
                    break;
                case "tailgun":   // tailgun [on|off]: the player's tail turret, its station and aim (TailGun.cs)
                    TailGun.Report(arg, Logger, Test);
                    break;
                case "turretwatch":   // turretwatch <seconds>: log the tail turret each second; passes if it took a target and fired (TailGun.cs)
                    StartCoroutine(TailGun.Watch(float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture), Logger, Test));
                    break;
                case "stick":   // stick <pitch> <roll> <yaw> | stick off: hold the game's inputs there (-1..1, pitch + = nose down) until "stick off"; ends a cruise hold
                {
                    var a = arg.Split(' ');
                    float F(int i) => float.Parse(a[i], System.Globalization.CultureInfo.InvariantCulture);
                    if (arg != "off") ++flightGen;   // takes the stick from the cruise hold (it would set it back next frame)
                    StickHold.Held = arg == "off" ? (Vector3?)null : new Vector3(F(0), F(1), F(2));
                    break;
                }
                case "skinshadow":   // skinshadow cast|receive|both|none: which shadows the player's jet's skin casts and receives
                {
                    int count = 0;
                    foreach (var r in FindObjectsOfType<Renderer>())
                    {
                        if (!r.name.StartsWith("MiG29_skin")) continue;
                        r.shadowCastingMode = arg == "cast" || arg == "both" ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
                        r.receiveShadows = arg == "receive" || arg == "both"; count++;
                    }
                    Logger.LogInfo($"  skinshadow {arg}: {count} skin renderers");
                    break;
                }
                case "sun":   // where the sun is: elevation and azimuth relative to the player's jet's nose
                {
                    var sun = FindObjectsOfType<Light>().Where(l => l.type == LightType.Directional).OrderByDescending(l => l.intensity).FirstOrDefault();
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (sun == null) { Logger.LogWarning("  no directional light"); break; }
                    var toSun = -sun.transform.forward;
                    float el = Mathf.Asin(toSun.y) * Mathf.Rad2Deg;
                    float az = ac != null ? Vector3.SignedAngle(Vector3.ProjectOnPlane(ac.transform.forward, Vector3.up), Vector3.ProjectOnPlane(toSun, Vector3.up), Vector3.up) : float.NaN;
                    Logger.LogInfo($"  sun {sun.name}: elevation {el:F1} deg, {az:F0} deg right of the nose, intensity {sun.intensity:F2}, shadows {sun.shadows}");
                    break;
                }
                case "release":   // give the stick and throttle back to the player (run.sh ends every run with it)
                    ++flightGen; StickHold.Held = null; StickHold.Throttle = null;
                    break;
                case "hitray":   // hitray <ox oy oz> <dx dy dz>: the first mesh triangle of the player's jet a ray meets (aircraft frame)
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var a = arg.Split(' ');
                    float F(int i) => float.Parse(a[i], System.Globalization.CultureInfo.InvariantCulture);
                    var o = ac.transform.TransformPoint(new Vector3(F(0), F(1), F(2)));
                    var d = ac.transform.TransformDirection(new Vector3(F(3), F(4), F(5))).normalized;
                    string best = "nothing"; float bestT = float.MaxValue;
                    foreach (var mf in ac.GetComponentsInChildren<MeshFilter>(true))
                    {
                        var mr = mf.GetComponent<MeshRenderer>();
                        if (mf.sharedMesh == null || mr == null || !mr.enabled || !mf.sharedMesh.isReadable) continue;
                        var lo = mf.transform.InverseTransformPoint(o); var ld = mf.transform.InverseTransformDirection(d);
                        var v = mf.sharedMesh.vertices; var tri = mf.sharedMesh.triangles;
                        for (int i = 0; i < tri.Length; i += 3)
                        {
                            Vector3 p0 = v[tri[i]], e1 = v[tri[i + 1]] - p0, e2 = v[tri[i + 2]] - p0, h = Vector3.Cross(ld, e2);
                            float det = Vector3.Dot(e1, h); if (Mathf.Abs(det) < 1e-9f) continue;
                            float inv = 1f / det; var sv = lo - p0; float u = Vector3.Dot(sv, h) * inv; if (u < 0 || u > 1) continue;
                            var q = Vector3.Cross(sv, e1); float w = Vector3.Dot(ld, q) * inv; if (w < 0 || u + w > 1) continue;
                            float tt = Vector3.Dot(e2, q) * inv;
                            if (tt > 0.01f && tt < bestT)
                            {
                                bestT = tt;
                                var hp = ac.transform.InverseTransformPoint(mf.transform.TransformPoint(lo + ld * tt));
                                string path = mf.name; for (var pt = mf.transform.parent; pt != null && pt != ac.transform; pt = pt.parent) path = pt.name + "/" + path;
                                best = $"{path} (mesh {mf.sharedMesh.name}, tri {i / 3}, mat {mr.sharedMaterial?.name}) at {hp:F2}, {tt:F2} m";
                            }
                        }
                    }
                    Logger.LogInfo($"  hitray: {best}");
                    break;
                }
                case "rayall":   // rayall <ox oy oz> <tx ty tz>: every mesh triangle of the player's jet on the ray from o towards t (aircraft frame), in order: object, material, front or back face, distance
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var a = arg.Split(' ');
                    float F(int i) => float.Parse(a[i], System.Globalization.CultureInfo.InvariantCulture);
                    var o = ac.transform.TransformPoint(new Vector3(F(0), F(1), F(2)));
                    var d = (ac.transform.TransformPoint(new Vector3(F(3), F(4), F(5))) - o).normalized;
                    var hits = new List<(float t, string s)>();
                    foreach (var mf in ac.GetComponentsInChildren<MeshFilter>(true))
                    {
                        var mr = mf.GetComponent<MeshRenderer>();
                        var mesh = mf.sharedMesh;
                        if (mesh == null || mr == null || !mr.enabled || !mr.gameObject.activeInHierarchy || !mesh.isReadable) continue;
                        var lo = mf.transform.InverseTransformPoint(o); var ld = mf.transform.InverseTransformDirection(d);
                        var v = mesh.vertices;
                        for (int sm = 0; sm < mesh.subMeshCount; sm++)
                        {
                            var tri = mesh.GetTriangles(sm);
                            var mat = sm < mr.sharedMaterials.Length && mr.sharedMaterials[sm] != null ? mr.sharedMaterials[sm].name : "?";
                            for (int i = 0; i < tri.Length; i += 3)
                            {
                                Vector3 p0 = v[tri[i]], e1 = v[tri[i + 1]] - p0, e2 = v[tri[i + 2]] - p0, h = Vector3.Cross(ld, e2);
                                float det = Vector3.Dot(e1, h); if (Mathf.Abs(det) < 1e-9f) continue;
                                float inv = 1f / det; var sv = lo - p0; float u = Vector3.Dot(sv, h) * inv; if (u < 0 || u > 1) continue;
                                var q = Vector3.Cross(sv, e1); float w = Vector3.Dot(ld, q) * inv; if (w < 0 || u + w > 1) continue;
                                float tt = Vector3.Dot(e2, q) * inv; if (tt <= 0.01f) continue;
                                bool front = Vector3.Dot(Vector3.Cross(e1, e2), ld) < 0;
                                var hp = ac.transform.InverseTransformPoint(mf.transform.TransformPoint(lo + ld * tt));
                                string path = mf.name; for (var pt = mf.transform.parent; pt != null && pt != ac.transform; pt = pt.parent) path = pt.name + "/" + path;
                                hits.Add((tt * mf.transform.lossyScale.x, $"{path} [{mat}] {(front ? "front" : "back")} at {hp:F2}"));
                            }
                        }
                    }
                    Logger.LogInfo($"  rayall to ({a[3]} {a[4]} {a[5]}): {hits.Count} hits");
                    foreach (var hh in hits.OrderBy(x => x.t).Take(8)) Logger.LogInfo($"    {hh.t:F2} m: {hh.s}");
                    break;
                }
                case "mwatch":   // mwatch <seconds>: follow every missile or bomb released in that time (munition, mass, speed, height every 2 s, how it ends); passes if one flew
                {
                    StartCoroutine(MissileWatch(float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture)));
                    break;
                }
                case "salvo":   // salvo <station> <trigger pulls> [interval s]: select that weapon station and pull the trigger; checks something left
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null || ac.weaponManager == null) { Logger.LogWarning("  no aircraft or weapon manager"); break; }
                    var a = arg.Split(' ');
                    int st = int.Parse(a[0]), pulls = int.Parse(a[1]);
                    float every = a.Length > 2 ? float.Parse(a[2], System.Globalization.CultureInfo.InvariantCulture) : 0.5f;
                    StartCoroutine(Salvo(ac, st, pulls, every));
                    break;
                }
                case "expect":   // expect chute|nochute: whether a brake chute (MiG-29's or B-52's) is out now
                    Test(ChuteOut() == (arg == "chute"), $"brake chute {(arg == "chute" ? "deployed" : "stowed")}");
                    break;
                case "say":   // say <text>: a marker line for tests/ingame/run.sh
                    Logger.LogInfo($"[TEST] {arg}");
                    break;
                case "quit":   // quit the game (end of an unattended test run)
                    Logger.LogInfo("[TEST] quitting");
                    Application.Quit();
                    break;
                case "wait":
                    next = Time.unscaledTime + float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture);
                    break;
                case "runway":   // runway: put the player's jet on the nearest takeoff runway's start, facing down it, at rest
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    Airbase.Runway best = null; float bd = float.MaxValue;
                    foreach (var ab in FindObjectsOfType<Airbase>())
                        if (ab.runways != null) foreach (var rw in ab.runways)
                            if (rw != null && rw.Takeoff && rw.Start != null && rw.End != null) { float d = (rw.Start.position - ac.transform.position).sqrMagnitude; if (d < bd) { bd = d; best = rw; } }
                    if (best == null) { Logger.LogWarning("  no runway"); break; }
                    var dir = best.End.position - best.Start.position; float len = dir.magnitude; dir.y = 0f; dir.Normalize();
                    var at = best.Start.position + dir * 60f;
                    var pivot = ac.transform.position;
                    // keep the jet's height over the ground (its root sits well above the wheels)
                    float Ground(Vector3 from, float range)   // distance down to the first collider that is not part of this jet
                    {
                        var hits = Physics.RaycastAll(from, Vector3.down, range, ~0, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance);
                        foreach (var h in hits) { var up = h.collider.GetComponentInParent<UnitPart>(); if (up == null || up.parentUnit != ac) return h.distance; }
                        return -1f;
                    }
                    // in the air (after a takeoff), reuse the height this jet had standing on the ground
                    float g0 = Ground(pivot + Vector3.up * 0.5f, 50f), h0 = g0 > 0f && g0 < 6f ? g0 - 0.5f : (runwayAc == ac && runwayH0 > 0f ? runwayH0 : 2f);
                    // its attitude: standing, as it stands; flying (nose up, banked), the attitude it had standing, else level.
                    // Set down at its standing height with the nose 5 deg up, it dropped onto its front trucks and the jolt
                    // broke the cockpit off.
                    var tilt = Quaternion.Inverse(Quaternion.LookRotation(Vector3.ProjectOnPlane(ac.transform.forward, Vector3.up).normalized, Vector3.up)) * ac.transform.rotation;
                    if (g0 > 0f && g0 < 6f) { runwayAc = ac; runwayH0 = h0; runwayTilt = tilt; }
                    else tilt = runwayAc == ac ? runwayTilt : Quaternion.identity;
                    var rot = Quaternion.LookRotation(dir, Vector3.up) * tilt * Quaternion.Inverse(ac.transform.rotation);
                    float g1 = Ground(at + Vector3.up * 30f, 100f); if (g1 > 0f) at = at + Vector3.up * (30f - g1);
                    at += Vector3.up * (h0 + 0.05f);
                    foreach (var rb in FindObjectsOfType<UnitPart>().Where(q => q.parentUnit == ac).Select(q => q.rb).Where(r => r != null).Distinct())
                    {
                        var np = at + rot * (rb.position - pivot);
                        rb.isKinematic = false; rb.velocity = Vector3.zero; rb.angularVelocity = Vector3.zero;
                        rb.position = np; rb.rotation = rot * rb.rotation; rb.transform.SetPositionAndRotation(np, rb.rotation);
                    }
                    // the pilot and aircraft compute g from the change in velocity: stopping a flying jet must not read as a crash
                    var vbf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
                    var pvp = typeof(Pilot).GetField("velocityPrev", vbf);
                    foreach (var pl in ac.pilots) if (pl != null) pvp?.SetValue(pl, Vector3.zero);
                    typeof(Aircraft).GetField("velocityPrev", vbf)?.SetValue(ac, Vector3.zero);
                    StartCoroutine(Idle(++flightGen));   // stop any flight step and leave the jet at idle
                    Logger.LogInfo($"  runway: {len:F0} m long, at start + 60 m, heading {Quaternion.LookRotation(dir).eulerAngles.y:F0}");
                    break;
                }
                case "takeoff":   // takeoff <throttle 0..1> <rotate km/h> [pull 0..1, nose up; default 0.6]: full run down the runway, rotate, 10 s climb-out, logs the takeoff numbers
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var a = arg.Split(' ');
                    float F(int i) => float.Parse(a[i], System.Globalization.CultureInfo.InvariantCulture);
                    StartCoroutine(Takeoff(ac, F(0), F(1), a.Length > 2 ? F(2) : 0.6f));
                    break;
                }
                case "taxiout":   // taxiout <throttle 0..1> <metres> [timeout s, default 120]: roll straight ahead (out of a hangar door) with the stick centred until that far from the start, then idle and brakes; passes if the ground under the aircraft stayed paved (hangar floor, apron, taxiway) all the way and nothing broke
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var a = arg.Split(' ');
                    float F(int i) => float.Parse(a[i], System.Globalization.CultureInfo.InvariantCulture);
                    StartCoroutine(TaxiOut(ac, F(0), F(1), a.Length > 2 ? F(2) : 120f));
                    break;
                }
                case "land":   // land <approach km/h> <distance m> [player|fullaft] [flare height m]: from the runway (after "runway"), out onto a 3 deg final that far back with gear and flaps down, the glide path flown by a simple pitch, speed and wings-level hold, then the flare: "player" pulls for a gentle sink, "fullaft" holds full nose-up stick (pitch authority). Logs the flare and the touchdown sink, then idle, brakes and the chute.
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var a = arg.Split(' ');
                    float F(int i) => float.Parse(a[i], System.Globalization.CultureInfo.InvariantCulture);
                    StartCoroutine(Land(ac, F(0), F(1), a.Length > 2 ? a[2] : "player", a.Length > 3 ? F(3) : 15f));
                    break;
                }
                case "rollout":   // rollout <km/h>: on the runway, roll at that speed, then idle and full brakes; logs the stopping distance
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    StartCoroutine(Rollout(ac, float.Parse(arg, System.Globalization.CultureInfo.InvariantCulture)));
                    break;
                }
                case "spawnac":   // spawnac <jsonKey> <count> <distance m>: AI aircraft of that type in a ring ahead of the player, same height, flying
                {
                    var hud = SceneSingleton<CombatHUD>.i; var ac = hud != null ? hud.aircraft : null;
                    if (ac == null) { Logger.LogWarning("  no aircraft"); break; }
                    var a = arg.Split(' ');
                    var def = Resources.FindObjectsOfTypeAll<AircraftDefinition>().FirstOrDefault(d => d.jsonKey == a[0]);
                    if (def == null) { Logger.LogWarning("  no aircraft definition " + a[0] + "; have: " + string.Join(", ", Resources.FindObjectsOfTypeAll<AircraftDefinition>().Select(d => d.jsonKey))); break; }
                    int n = int.Parse(a[1]); float dist = float.Parse(a[2], System.Globalization.CultureInfo.InvariantCulture);
                    var prm = def.aircraftParameters;
                    var loadout = prm.StandardLoadouts != null && prm.StandardLoadouts.Length > 0 ? prm.StandardLoadouts[0].loadout : prm.DefaultPlayerLoadout;
                    var fwd = Vector3.ProjectOnPlane(ac.transform.forward, Vector3.up).normalized;
                    var sp = NetworkSceneSingleton<Spawner>.i;
                    for (int i = 0; i < n; i++)
                    {
                        float ang = (i - (n - 1) / 2f) * 12f;
                        var pos = ac.transform.position + Quaternion.Euler(0f, ang, 0f) * fwd * dist + Vector3.up * (40f + 15f * i);
                        sp.SpawnAircraft(null, def.unitPrefab, loadout, 0.6f, default(LiveryKey), pos.ToGlobalPosition(), Quaternion.LookRotation(fwd), fwd * 200f, null, ac.NetworkHQ, $"perf_{a[0]}_{i}", 0.5f, 0.5f);
                    }
                    Logger.LogInfo($"  spawned {n} x {a[0]} at {dist} m");
                    break;
                }
                case "shot":
                    ScreenCapture.CaptureScreenshot(Path.Combine(Paths.BepInExRootPath, arg));
                    break;
            }
        }

        void Test(bool ok, string what)   // a check line for tests/ingame/run.sh
        {
            if (ok) Logger.LogInfo($"[TEST] PASS {what}"); else Logger.LogWarning($"[TEST] FAIL {what}");
        }

        // A deployed chute: the MiG-29's, or the B-52's (B52Systems.DragChute names its canopy B52_DragChute; a released
        // one keeps the name while it settles, so it must have no ChuteDrop to count).
        static bool ChuteOut() =>
            GameObject.Find("MiG29_brake_chute") != null
            || FindObjectsOfType<MeshRenderer>().Any(r => r.name == "B52_DragChute" && r.GetComponents<MonoBehaviour>().All(m => m.GetType().Name != "ChuteDrop"));

        System.Collections.IEnumerator JamWatch(float seconds)
        {
            var me = FindObjectsOfType<Aircraft>().FirstOrDefault(a => a.Player != null);
            var hooked = new System.Collections.Generic.List<(Unit u, System.Action<Unit.JamEventArgs> h)>();
            var hits = new System.Collections.Generic.Dictionary<string, (int n, float max)>();
            float t0 = Time.time, nextLog = 0f;
            while (Time.time - t0 < seconds)
            {
                foreach (var u in FindObjectsOfType<Unit>())
                {
                    if (u == null || me == null || u.NetworkHQ == null || u.NetworkHQ == me.NetworkHQ || u.radar == null || hooked.Any(x => x.u == u)) continue;
                    var unit = u;
                    System.Action<Unit.JamEventArgs> h = e =>
                    {
                        string k = $"{unit.name} by {(e.jammingUnit != null && e.jammingUnit.definition != null ? e.jammingUnit.definition.jsonKey : "?")}";
                        hits.TryGetValue(k, out var v); hits[k] = (v.n + 1, Mathf.Max(v.max, e.jamAmount));
                    };
                    unit.onJam += h; hooked.Add((unit, h));
                    Logger.LogInfo($"  jamwatch: watching {unit.name} (radar, emitting {unit.HasRadarEmission()})");
                }
                if (Time.time > nextLog)
                {
                    nextLog = Time.time + 5f;
                    foreach (var (u, _) in hooked) if (u) Logger.LogInfo($"  jamwatch {Time.time - t0:F0} s: {u.name} emitting {u.HasRadarEmission()}, " +
                        $"{(me ? Vector3.Distance(u.transform.position, me.transform.position) / 1000f : 0f):F1} km from the B-52");
                }
                yield return null;
            }
            foreach (var (u, h) in hooked) if (u) u.onJam -= h;
            foreach (var kv in hits) Logger.LogInfo($"  jamwatch: {kv.Key}: {kv.Value.n} times, up to {kv.Value.max:F2}");
            Test(hits.Keys.Any(k => k.EndsWith("B52_ADM160C")), hits.Count == 0 ? "jamwatch: no enemy radar was jammed" :
                 $"jamwatch: {string.Join("; ", hits.Select(kv => $"{kv.Key} x{kv.Value.n}"))}");
        }

        System.Collections.IEnumerator MissileWatch(float seconds)
        {
            var seen = new System.Collections.Generic.Dictionary<Missile, (float t0, float maxSpeed, string last)>();
            var existing = new System.Collections.Generic.HashSet<Missile>(FindObjectsOfType<Missile>());
            float t0 = Time.time, nextLog = 0f;
            while (Time.time - t0 < seconds)
            {
                foreach (var m in FindObjectsOfType<Missile>())
                {
                    if (existing.Contains(m) || m.definition == null) continue;
                    if (!seen.ContainsKey(m))
                    {
                        seen[m] = (Time.time, 0f, "");
                        Logger.LogInfo($"  mwatch: released {m.definition.jsonKey} ({m.definition.unitName}), {m.rb.mass:F1} kg, scale {m.transform.lossyScale.x:F2}");
                    }
                    var s = seen[m];
                    float v = m.rb.velocity.magnitude;
                    seen[m] = (s.t0, Mathf.Max(s.maxSpeed, v), $"{Time.time - s.t0:F0} s: {v:F0} m/s, {m.rb.mass:F1} kg, alt {m.transform.position.GlobalY():F0} m, {(Physics.Raycast(m.transform.position + Vector3.up * 2f, Vector3.down, out var gh, 20000f, PhysicsLayers.StaticsMask) ? (m.transform.position.y - Mathf.Max(gh.point.y, Datum.LocalSeaY)).ToString("F0") : "?")} m above ground{(m.disabled ? ", disabled" : "")}");
                }
                if (Time.time > nextLog)
                {
                    nextLog = Time.time + 2f;
                    foreach (var kv in seen) if (kv.Key) Logger.LogInfo($"  mwatch {kv.Key.definition.jsonKey}: {kv.Value.last}");
                }
                yield return null;
            }
            foreach (var kv in seen)
                Logger.LogInfo($"  mwatch end {(kv.Key ? kv.Key.definition.jsonKey : "(gone)")}: top speed {kv.Value.maxSpeed:F0} m/s, last {kv.Value.last}{(kv.Key ? "" : ", gone")}");
            Test(seen.Count > 0 && seen.Values.Any(s => s.maxSpeed > 50f), $"mwatch: {seen.Count} released and flew");
        }

        System.Collections.IEnumerator Salvo(Aircraft ac, int station, int pulls, float every)
        {
            if (station >= ac.weaponStations.Count) { Test(false, $"salvo: no station {station} ({ac.weaponStations.Count} stations)"); yield break; }
            ac.weaponManager.SetActiveStation((byte)station);
            var ws = ac.weaponStations[station];
            string name = ws.WeaponInfo != null ? ws.WeaponInfo.weaponName : "?";
            int before = ws.Ammo;
            Logger.LogInfo($"  salvo: station {station} {name}, {before} rounds, {pulls} pulls every {every:F1} s");
            for (int i = 0; i < pulls && ac != null && !ac.disabled; i++)
            {
                ac.weaponManager.Fire();
                yield return new WaitForSeconds(every);
            }
            yield return new WaitForSeconds(1f);
            int after = ac != null ? ws.Ammo : before;
            Test(after < before, $"salvo: {name} released {before - after} of {before}");
        }

        static Aircraft runwayAc; static float runwayH0;   // the "runway" command's last on-ground root height
        static Quaternion runwayTilt = Quaternion.identity; // and the attitude it stood at (pitch and roll, relative to its heading)

        static float Pitch(Aircraft ac) { var f = ac.transform.forward; return Mathf.Asin(Mathf.Clamp(f.y, -1f, 1f)) * Mathf.Rad2Deg; }

        static System.Type HudType() =>
            BepInEx.Bootstrap.Chainloader.PluginInfos.TryGetValue("com.ironman1213.b52systems", out var pi) ? pi.Instance.GetType().Assembly.GetType("B52Systems.HudReadout") : null;

        System.Collections.IEnumerator HudWatch(float seconds, string text)
        {
            var f = HudType()?.GetField("flash", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
            float t0 = Time.time; string seen = null, last = null;
            while (f != null && Time.time - t0 < seconds)
            {
                var now = f.GetValue(null) as string;
                if (now != last) { last = now; if (now != null) Logger.LogInfo($"  hud message: '{now}' at {Time.time - t0:F1} s"); }
                if (now != null && now.Contains(text)) { seen = now; break; }
                yield return null;
            }
            Test(seen != null, $"HUD message '{text}' " + (seen != null ? $"shown after {Time.time - t0:F1} s" : $"not shown in {seconds:F0} s"));
        }

        // Open the hangar's doors with its own routine, wait for them, then spawn the AI aircraft at its spawn point through
        // the spawner (as Hangar.SpawnAircraft does).
        System.Collections.IEnumerator SpawnAiDirect(Hangar hangar, AircraftDefinition def)
        {
            var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            typeof(Hangar).GetMethod("OpenDoors", bf)?.Invoke(hangar, null);
            Logger.LogInfo("  spawnai: opening the hangar doors");
            yield return new WaitForSeconds(22f);
            var sp = typeof(Hangar).GetField("spawnTransform", bf)?.GetValue(hangar) as Transform;
            if (sp == null) { Logger.LogWarning("  no spawn point"); yield break; }
            var pos = sp.position + Vector3.up * def.spawnOffset.y + sp.forward * def.spawnOffset.z;
            var ai = NetworkSceneSingleton<Spawner>.i.SpawnAircraft(null, def.unitPrefab, null, 0.6f, default(LiveryKey), pos.ToGlobalPosition(),
                        sp.rotation * Quaternion.Euler(def.restRotation), Vector3.zero, hangar, hangar.attachedUnit.NetworkHQ, null, 1f, 0.5f);
            if (ai != null) ai.Networkloadout = ai.weaponManager.SelectAIAircraftWeapons(hangar.parentAirbase);
            Logger.LogInfo($"  spawnai: spawned at the hangar's spawn point with the doors open: {(ai != null ? ai.name : "failed")}");
        }

        static AircraftDefinition aiDef; static float aiSince;
        System.Collections.IEnumerator TrackAi(float seconds)
        {
            var hud = SceneSingleton<CombatHUD>.i; var me = hud != null ? hud.aircraft : null;
            Aircraft ai = null; float t0 = Time.time;
            while (ai == null && Time.time - t0 < 60f)
            {
                ai = FindObjectsOfType<Aircraft>().Where(a => a != me && a.definition == aiDef && !a.disabled).OrderByDescending(a => a.GetInstanceID()).FirstOrDefault();
                if (ai == null) yield return new WaitForSeconds(1f);
            }
            if (ai == null) { Test(false, "AI aircraft: none spawned within 60 s"); yield break; }
            Logger.LogInfo($"  trackai: found {ai.definition.unitName} after {Time.time - t0:F0} s");
            foreach (var rb in ai.GetComponentsInChildren<Rigidbody>(true))   // log what it bumps into while it taxis
                if (!rb.GetComponent<ContactLog>()) rb.gameObject.AddComponent<ContactLog>().Init(ai, Logger);
            yield return Track(ai, seconds);
        }

        System.Collections.IEnumerator Track(Aircraft ac, float seconds)
        {
            var start = ac.GlobalPosition(); float t0 = Time.time, maxAgl = 0f, maxDist = 0f, touchSink = -1f;
            bool airborne = false, landed = false; string lastState = "";
            var vs = new System.Collections.Generic.List<float>();
            while (Time.time - t0 < seconds && ac != null && !ac.disabled)
            {
                var pilot = ac.pilots != null ? ac.pilots.FirstOrDefault(x => x != null) : null;
                lastState = pilot?.GetCurrentState()?.ToString() ?? "";
                if (ac.radarAlt > 150f) airborne = true;
                // touchdown: back on the ground after the flight; the sink rate there, and later taxiing = landed
                if (airborne && touchSink < 0f && ac.radarAlt < 1.5f && ac.rb != null) { touchSink = -ac.rb.velocity.y; Logger.LogInfo($"  track: touched down at {ac.speed * 3.6f:F0} km/h, sinking {touchSink:F1} m/s"); }
                if (touchSink >= 0f && lastState.ToLower().Contains("taxi") && ac.speed < 15f) landed = true;
                float dist = Vector3.ProjectOnPlane(ac.GlobalPosition() - start, Vector3.up).magnitude, vy = ac.rb != null ? ac.rb.velocity.y : 0f;
                maxAgl = Mathf.Max(maxAgl, ac.radarAlt); maxDist = Mathf.Max(maxDist, dist);
                if (ac.radarAlt > 300f) vs.Add(vy);
                Logger.LogInfo($"  track t {Time.time - t0:F0} s: {pilot?.GetCurrentState()}, {ac.speed * 3.6f:F0} km/h, radar alt {ac.radarAlt:F0} m, climb {vy:F1} m/s, pitch {Pitch(ac):F1}, {dist:F0} m from start, gear {ac.gearState}");
                yield return new WaitForSeconds(2f);
            }
            float mean = vs.Count > 0 ? vs.Average() : 0f, sd = vs.Count > 1 ? Mathf.Sqrt(vs.Sum(v => (v - mean) * (v - mean)) / (vs.Count - 1)) : 0f;
            Logger.LogInfo($"  track summary: max radar alt {maxAgl:F0} m, moved {maxDist:F0} m, vertical speed above 300 m: mean {mean:F1} m/s, spread {sd:F1} m/s over {vs.Count} samples");
            // An AI aircraft that lands and taxis in is parked and its crew gets out (AIPilotTaxiState.Disembark): it counts
            // as disabled then, but that is the end of a good flight, not a crash
            Test(maxAgl > 150f && (landed || (ac != null && !ac.disabled)), $"AI flight: took off and climbed to {maxAgl:F0} m (moved {maxDist:F0} m)" +
                 (landed ? ", landed and taxied in" : ac != null && !ac.disabled ? ", still flying" : $", then lost ({lastState})"));
            if (touchSink >= 0f) Test(landed && touchSink < 3f, $"AI landing: touched down sinking {touchSink:F1} m/s, {(landed ? "taxied in" : "did not taxi in")}");
        }

        System.Collections.IEnumerator FansTurn(Aircraft ac)
        {
            // game 0.35 starts the engines from cold on the ground: the fans only turn once they light (N1 over 1 %)
            if (!ac.GetComponentsInChildren<Turbofan>(true).Any(f => f.GetRPM() > 1f)) { Logger.LogInfo("  engine fans: engines not lit yet, not checked"); yield break; }
            var fans = ac.GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("fan_pod")).ToList();
            // summed frame by frame: at full power they make exactly 4 turns a second, so a second apart they are back
            // where they were
            var prev = fans.Select(t => t.localRotation).ToList();
            var swept = new float[fans.Count];
            for (float t0 = Time.time; Time.time - t0 < 1f; )
            {
                yield return null;
                for (int i = 0; i < fans.Count; i++)
                    if (fans[i] != null) { swept[i] += Quaternion.Angle(prev[i], fans[i].localRotation); prev[i] = fans[i].localRotation; }
            }
            int turned = swept.Count(a => a > 30f);
            Test(fans.Count > 0 && turned == fans.Count, $"engine fans: {turned} of {fans.Count} turned in a second ({swept.DefaultIfEmpty().Average() / 360f:F1} turns)");
        }

        static readonly System.Reflection.BindingFlags Priv = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        static UnitPart TankPart(FuelTank t) => typeof(FuelTank).GetField("part", Priv).GetValue(t) as UnitPart;
        static float TankF(FuelTank t, string f) => (float)typeof(FuelTank).GetField(f, Priv).GetValue(t);
        static bool TankB(FuelTank t, string f) => (bool)typeof(FuelTank).GetField(f, Priv).GetValue(t);

        static string TankLine(Aircraft ac, FuelTank t)
        {
            var p = TankPart(t);
            var at = ac.transform.InverseTransformPoint(t.transform.position);
            var fromPivot = p != null ? at - ac.transform.InverseTransformPoint(p.transform.position) : Vector3.zero;
            return $"{(p != null ? p.name : "?")}: {t.fuelMass:F0} / {t.GetCapacity():F0} kg at {at:F2} ({fromPivot:F2} from the pivot), " +
                   $"leak {TankF(t, "leakRate"):F1} kg/s, fire {TankB(t, "onFire")}, ruptured {TankB(t, "ruptured")}, part hp {(p != null ? p.hitPoints : 0):F0}";
        }

        System.Collections.IEnumerator FuelWatch(Aircraft ac, float seconds, HashSet<string> feeding)
        {
            var tanks = ac.GetFuelTanks().ToList();
            var before = tanks.Select(t => t.fuelMass).ToArray();
            yield return new WaitForSeconds(seconds);
            var wrong = new List<string>(); float used = 0;
            for (int i = 0; i < tanks.Count; i++)
            {
                var name = TankPart(tanks[i])?.name ?? "?";
                float d = before[i] - tanks[i].fuelMass; used += d;
                Logger.LogInfo($"  {name}: {before[i]:F0} -> {tanks[i].fuelMass:F0} kg ({d:F1})");
                if (d > 0.5f && !feeding.Contains(name) && TankF(tanks[i], "leakRate") <= 0) wrong.Add(name);
            }
            Test(wrong.Count == 0 && used > 0, $"fuel: {used:F0} kg used in {seconds:F0} s, from [{string.Join(" ", feeding)}] only; also drawn from: [{string.Join(" ", wrong)}]");
        }

        System.Collections.IEnumerator EjectWatch(Aircraft ac, float seconds)
        {
            var lower = new HashSet<string> { "RadarNav", "Navigator" };
            var names = ac.pilots.Select(p => p.name).ToArray();
            var start = new Dictionary<PilotDismounted, (Vector3 at, float t)>();
            var minY = new Dictionary<int, float>(); var maxY = new Dictionary<int, float>();
            var belly = new Dictionary<int, bool>();
            var cmf = ac.cockpit != null ? ac.cockpit.GetComponent<MeshFilter>() : null;
            float bellyY = cmf != null && cmf.sharedMesh != null && cmf.sharedMesh.isReadable
                ? cmf.sharedMesh.vertices.Min(v => ac.transform.InverseTransformPoint(cmf.transform.TransformPoint(v)).y) : -2.6f;
            Logger.LogInfo($"  cockpit belly at {bellyY:F2} m (aircraft frame)");
            ac.StartEjectionSequence();
            float t0 = Time.time;
            while (Time.time - t0 < seconds)
            {
                yield return new WaitForFixedUpdate();
                foreach (var pd in FindObjectsOfType<PilotDismounted>())
                {
                    if (pd.parentUnit != ac.persistentID) continue;
                    int n = pd.pilotNumber.Index;
                    var at = ac.transform.InverseTransformPoint(pd.transform.position);
                    if (!start.ContainsKey(pd)) { start[pd] = (at, Time.time); minY[n] = maxY[n] = 0; Logger.LogInfo($"  {names[n]} leaves at {at:F2}"); }
                    if (Time.time - start[pd].t > 1.5f) continue;
                    float dy = at.y - start[pd].at.y;
                    minY[n] = Mathf.Min(minY[n], dy); maxY[n] = Mathf.Max(maxY[n], dy);
                    if (at.y < bellyY) belly[n] = true;   // the crewman's origin is below the cockpit's lowest skin
                }
            }
            bool ok = start.Count == names.Length;
            for (int n = 0; n < names.Length; n++)
            {
                if (!minY.ContainsKey(n)) { Logger.LogInfo($"  {names[n]}: did not leave"); ok = false; continue; }
                bool down = lower.Contains(names[n]);
                bool good = down ? minY[n] < -2f && belly.ContainsKey(n) : maxY[n] > 1.5f;
                Logger.LogInfo($"  {names[n]}: first 1.5 s from {minY[n]:F2} to {maxY[n]:F2} m (aircraft up), {(down ? "down" : "up")}{(down ? $", clear of the belly {belly.ContainsKey(n)}" : "")}: {(good ? "ok" : "WRONG")}");
                ok &= good;
            }
            Test(ok, $"ejection: {start.Count} of {names.Length} crew left, lower deck down through the belly, the rest up");
        }

        System.Collections.IEnumerator Eject(Aircraft ac)
        {
            int seats0 = FindObjectsOfType<EjectionSeat>().Length;
            ac.StartEjectionSequence();
            float t0 = Time.time; int seats = seats0;
            while (Time.time - t0 < 5f) { yield return new WaitForSeconds(0.25f); seats = FindObjectsOfType<EjectionSeat>().Length; if (seats > seats0) break; }
            Test(seats > seats0, $"eject: {seats - seats0} ejection seat(s) left the aircraft in {Time.time - t0:F1} s");
        }

        System.Collections.IEnumerator TaxiOut(Aircraft ac, float throttle, float metres, float timeout)
        {
            int gen = ++flightGen;
            var inp = ac.GetInputs(); var start = ac.GlobalPosition(); float t0 = Time.time, nextTrace = 0f, dist = 0f;
            var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
            var parts = FindObjectsOfType<UnitPart>().Where(q => q.parentUnit == ac).ToList();
            int Intact() => parts.Count(q => q != null && q.GetType().GetField("joints", bf)?.GetValue(q) is System.Array js
                                            && js.Cast<object>().All(j => j.GetType().GetField("joint", bf)?.GetValue(j) as Joint != null));
            int intact0 = Intact(); bool reached = false;
            string firstUnpaved = null, lastSurface = "?"; float nextProbe = 0f;
            bool Under(out string what)   // the first surface below the aircraft that isn't the aircraft itself
            {
                what = "nothing";
                foreach (var h in Physics.RaycastAll(ac.transform.position + Vector3.up * 3f, Vector3.down, 40f, ~(1 << 2), QueryTriggerInteraction.Ignore).OrderBy(h => h.distance))
                {
                    if (h.collider.GetComponentInParent<Aircraft>() == ac) continue;
                    var unit = h.collider.GetComponentInParent<Unit>();
                    what = unit != null ? $"{h.collider.name} ({unit.definition?.unitName})" : h.collider.name;
                    return h.collider.sharedMaterial != GameAssets.i.terrainMaterial;
                }
                return false;
            }
            while (Time.time - t0 < timeout)
            {
                yield return null;
                if (ac == null || ac.disabled) { StickHold.Held = null; StickHold.Throttle = null; Test(false, $"taxiout: the aircraft was destroyed at {Time.time - t0:F1} s"); yield break; }
                if (inp == null) { inp = ac.GetInputs(); continue; }
                StickHold.Held = Vector3.zero; StickHold.Throttle = throttle; inp.brake = 0f;
                dist = Vector3.ProjectOnPlane(ac.GlobalPosition() - start, Vector3.up).magnitude;
                if (Time.time >= nextTrace) { nextTrace = Time.time + 2f; Logger.LogInfo($"  taxi t {Time.time - t0:F0} s: {ac.speed * 3.6f:F0} km/h, {dist:F0} m, radar alt {ac.radarAlt:F2}, parts intact {Intact()}/{intact0}"); }
                if (Time.time >= nextProbe)
                {
                    nextProbe = Time.time + 0.25f;
                    bool paved = Under(out var what);
                    if (what != lastSurface) { Logger.LogInfo($"  taxi {dist:F0} m: now on {what} ({(paved ? "paved" : "terrain")})"); lastSurface = what; }
                    if (!paved && firstUnpaved == null) firstUnpaved = $"{what} at {dist:F0} m";
                }
                if (dist >= metres) { reached = true; break; }
            }
            StickHold.Throttle = 0f; if (inp != null) inp.brake = 1f;
            yield return new WaitForSeconds(6f);
            if (inp != null) inp.brake = 0f;
            if (gen == flightGen) { StickHold.Held = null; StickHold.Throttle = null; }
            Test(reached && firstUnpaved == null && ac != null && Intact() == intact0,
                 $"taxiout: {dist:F0} of {metres:F0} m, " + (firstUnpaved == null ? "paved all the way" : $"left the paving: {firstUnpaved}") + $", parts intact {(ac != null ? Intact() : 0)}/{intact0}");
        }

        // ", wing 4.5 m: lift 1500 kN + 300 kN ground effect, weight 1765 kN" from B52Systems.GroundEffect, if it's on the jet
        static string GroundEffectTrace(Aircraft ac)
        {
            var ge = ac.GetComponents<MonoBehaviour>().FirstOrDefault(c => c != null && c.GetType().Name == "GroundEffect");
            if (ge == null) return "";
            var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
            float F(string n) => (float)ge.GetType().GetField(n, bf).GetValue(ge);
            return $", wing {F("Height"):F1} m: lift {F("Lift") / 1000f:F0} kN + {F("Extra") / 1000f:F0} kN ground effect, weight {ac.rb.mass * 9.81f / 1000f:F0} kN";
        }

        System.Collections.IEnumerator Takeoff(Aircraft ac, float throttle, float rotateKmh, float pitchIn)
        {
            int gen = ++flightGen;
            var inp = ac.GetInputs(); var start = ac.GlobalPosition(); float t0 = Time.time, p0 = Pitch(ac);
            bool rotating = false, noseUp = false, liftedOff = false; float alt0 = ac.radarAlt, nextTrace = 0f;
            var track = Vector3.ProjectOnPlane(ac.transform.forward, Vector3.up).normalized;
            var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
            var parts = FindObjectsOfType<UnitPart>().Where(q => q.parentUnit == ac).ToList();
            int Intact() => parts.Count(q => q != null && q.GetType().GetField("joints", bf)?.GetValue(q) is System.Array js
                                            && js.Cast<object>().All(j => j.GetType().GetField("joint", bf)?.GetValue(j) as Joint != null));
            int intact0 = Intact();
            void Trace(string why)   // one line of the run: along/across the runway axis, heading off the axis, attitude, height, inputs, parts
            {
                var d = ac.GlobalPosition() - start; var f = Vector3.ProjectOnPlane(ac.transform.forward, Vector3.up).normalized;
                Logger.LogInfo($"  {why} t {Time.time - t0:F1} s: {ac.speed * 3.6f:F0} km/h, along {Vector3.Dot(d, track):F0} m, across {Vector3.Cross(track, d).y:F1} m, "
                             + $"heading off {Vector3.SignedAngle(track, f, Vector3.up):F1}, pitch {Pitch(ac) - p0:F1}, roll {Vector3.SignedAngle(Vector3.ProjectOnPlane(ac.transform.up, ac.transform.forward), Vector3.ProjectOnPlane(Vector3.up, ac.transform.forward), ac.transform.forward):F1}, "
                             + $"radar alt {ac.radarAlt:F2}, pitch in {(inp != null ? inp.pitch : 0f):F2}, parts intact {Intact()}/{intact0}, gear {ac.gearState}{GroundEffectTrace(ac)}");
            }
            Logger.LogInfo($"  takeoff: throttle {throttle}, rotate at {rotateKmh} km/h; nose attitude at rest {p0:F2} deg, radar alt {alt0:F2}");
            while (Time.time - t0 < 90f)
            {
                yield return null;
                if (inp == null) inp = ac.GetInputs();
                if (ac == null || ac.disabled) { StickHold.Held = null; StickHold.Throttle = null; Test(false, $"takeoff: the aircraft was destroyed at {Time.time - t0:F1} s"); yield break; }
                if (inp == null) continue;
                if (Time.time >= nextTrace) { nextTrace = Time.time + 1f; Trace("roll"); }
                float kmh = ac.speed * 3.6f, dist = Vector3.ProjectOnPlane(ac.GlobalPosition() - start, Vector3.up).magnitude;
                StickHold.Throttle = throttle; inp.brake = 0f;
                if (!rotating && kmh >= rotateKmh) { rotating = true; Logger.LogInfo($"  rotate: {kmh:F0} km/h at {dist:F0} m, {Time.time - t0:F1} s"); }
                // rotate to 10 deg, easing off over the last 4 (the game's pitch input is + nose down)
                StickHold.Held = new Vector3(rotating ? -pitchIn * Mathf.Clamp01((10f - (Pitch(ac) - p0)) / 4f) : 0f, 0f, 0f);
                if (rotating && !noseUp && Pitch(ac) - p0 > 2f) { noseUp = true; Logger.LogInfo($"  nose up 2 deg: {kmh:F0} km/h at {dist:F0} m"); }
                if (ac.radarAlt - alt0 > 1.5f)
                {
                    liftedOff = true; Trace("lift-off");
                    Test(Pitch(ac) - p0 > 0f && Intact() == intact0, $"takeoff: lift-off at {kmh:F0} km/h after {dist:F0} m, {Time.time - t0:F1} s, nose up {Pitch(ac) - p0:F1} deg");
                    break;
                }
            }
            if (!liftedOff) { StickHold.Held = null; StickHold.Throttle = null; Test(false, $"takeoff: no lift-off in {Time.time - t0:F0} s"); yield break; }
            // climb out: hold 10 deg nose up, gear up at 50 m, for 10 s, then level the inputs and leave the jet flying
            float t1 = Time.time; bool gearUp = false;
            while (Time.time - t1 < 10f && ac != null && !ac.disabled && inp != null)
            {
                yield return null;
                StickHold.Held = new Vector3(-Mathf.Clamp((10f - Pitch(ac)) * 0.12f, -0.6f, 0.6f), 0f, 0f);
                if (!gearUp && ac.radarAlt > 30f) { gearUp = true; ac.SetGear(false); }
                if (Time.time >= nextTrace) { nextTrace = Time.time + 1f; Trace("climb"); }
            }
            if (ac == null || ac.disabled) { StickHold.Held = null; StickHold.Throttle = null; Test(false, "climb-out: the aircraft was destroyed"); }
            else
            {
                Trace("done"); Test(ac.radarAlt > 60f && Intact() == intact0, $"climb-out: {ac.radarAlt:F0} m up at {ac.speed * 3.6f:F0} km/h after 10 s, gear {ac.gearState}");
                StartCoroutine(Cruise(ac, gen));
            }
        }

        // Stick back to the player, throttle to idle (held for a moment so the player's own throttle is left there too).
        System.Collections.IEnumerator Idle(int gen)
        {
            StickHold.Held = null; StickHold.Throttle = 0f;
            yield return new WaitForSeconds(0.5f);
            if (gen == flightGen) StickHold.Throttle = null;
        }

        // Between test steps the jet flies on: wings as they are, the nose 5 deg up, 85 % throttle, until the next flight step starts.
        int flightGen;
        Material paintMat;
        readonly Dictionary<Renderer, Material[]> painted = new Dictionary<Renderer, Material[]>();
        System.Collections.IEnumerator Cruise(Aircraft ac, int gen)
        {
            StickHold.Throttle = 0.85f;
            while (gen == flightGen && ac != null && !ac.disabled)
            {
                // Hold 5 deg nose up, damped by the pitch rate (without it the hold porpoises once the B-52 picks up
                // speed, pulling 3 g and more at the top of each swing).
                float noseUpRate = ac.rb ? -Vector3.Dot(ac.rb.angularVelocity, ac.transform.right) * Mathf.Rad2Deg : 0f;
                // Wings level too (roll + is right, as "stick 0 -1 0" rolls left): left alone, the B-52 slowly banks
                // and the pitch hold pulls it round a 2 g turn.
                float bankRight = ac.rb ? -Mathf.Asin(Mathf.Clamp(ac.transform.right.y, -1f, 1f)) * Mathf.Rad2Deg : 0f;
                float rollRateRight = ac.rb ? -Vector3.Dot(ac.rb.angularVelocity, ac.transform.forward) * Mathf.Rad2Deg : 0f;
                float roll = -Mathf.Clamp(bankRight * 0.04f + rollRateRight * 0.05f, -0.5f, 0.5f);
                StickHold.Held = new Vector3(-Mathf.Clamp((5f - Pitch(ac)) * 0.1f - noseUpRate * 0.15f, -0.5f, 0.5f), roll, 0f);
                yield return null;
            }
            if (gen == flightGen) { StickHold.Held = null; StickHold.Throttle = null; }
        }

        System.Collections.IEnumerator GWatch(Aircraft ac, float seconds)
        {
            float end = Time.time + seconds, lo = 99f, hi = -99f, next = Time.time + 1f, worst = 1f;
            while (Time.time < end && ac != null)
            {
                yield return new WaitForFixedUpdate();
                lo = Mathf.Min(lo, ac.gForce); hi = Mathf.Max(hi, ac.gForce);
                if (Time.time >= next)
                {
                    Logger.LogInfo($"  g {lo:F2} to {hi:F2}, {ac.speed:F0} m/s, pitch {Pitch(ac):F1}, bank {-Mathf.Asin(Mathf.Clamp(ac.transform.right.y, -1f, 1f)) * Mathf.Rad2Deg:F0} right, alt {ac.radarAlt:F0}");
                    worst = Mathf.Max(worst, hi); lo = 99f; hi = -99f; next += 1f;
                }
            }
            Logger.LogInfo($"  gwatch: highest {worst:F2} g");
        }

        static float PitchHold(float target, float pitch, float q, ref float trim)
        {
            float e = target - pitch;                                        // + : nose wanted higher
            trim = Mathf.Clamp(trim - 0.04f * e * Time.fixedDeltaTime, -1f, 1f);
            return Mathf.Clamp(trim - 0.12f * e + 0.06f * q, -1f, 1f);
        }

        System.Collections.IEnumerator Land(Aircraft ac, float kmh, float dist, string mode, float flareH)
        {
            int gen = ++flightGen;
            var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
            const float Glide = 3f;
            // the touchdown point 300 m down the runway from where the jet stands, along its heading
            var axis = Vector3.ProjectOnPlane(ac.transform.forward, Vector3.up).normalized;
            // a GlobalPosition: moving 4 km shifts the game's floating origin, and a scene position would go stale
            var td = ac.GlobalPosition() + axis * 300f; float alt0 = ac.radarAlt;
            var parts = FindObjectsOfType<UnitPart>().Where(q => q.parentUnit == ac).ToList();
            int Intact() => parts.Count(q => q != null && q.GetType().GetField("joints", bf)?.GetValue(q) is System.Array js
                                            && js.Cast<object>().All(j => j.GetType().GetField("joint", bf)?.GetValue(j) as Joint != null));
            int intact0 = Intact();
            float v = kmh / 3.6f;
            var vel = (axis * Mathf.Cos(Glide * Mathf.Deg2Rad) - Vector3.up * Mathf.Sin(Glide * Mathf.Deg2Rad)) * v;
            var shift = -axis * (dist + 300f) + Vector3.up * (dist * Mathf.Tan(Glide * Mathf.Deg2Rad));
            foreach (var rb in parts.Select(q => q.rb).Where(r => r != null).Distinct())
            { rb.isKinematic = false; rb.transform.position += shift; rb.position = rb.transform.position; rb.velocity = vel; rb.angularVelocity = Vector3.zero; }
            var vp = typeof(Pilot).GetField("velocityPrev", bf);
            foreach (var pl in ac.pilots) if (pl != null) vp?.SetValue(pl, vel);
            typeof(Aircraft).GetField("velocityPrev", bf)?.SetValue(ac, vel);
            ac.SetGear(true);
            var inp = ac.GetInputs();
            float t0 = Time.time, thrI = 0.55f, nextLog = 0f, minVy = 0f, flareT = -1f, flareVy = 0f, maxPitch = -90f, maxAoa = -90f, minStick = 1f;
            bool flaring = false, down = false, armed = false; float pullEnd = -1f, pullS = -1f, pullPitch = 0f; float tdVy = 0f, tdKt = 0f, tdPitch = 0f, tdAoa = 0f;
            var vyHist = new Queue<float>(); float prevPitch = Pitch(ac), q = 0f, trim = -0.2f;
            Logger.LogInfo($"  land: {kmh} km/h ({kmh / 1.852f:F0} kt) from {dist:F0} m on a {Glide} deg path, flare '{mode}' from {flareH} m; on-ground radar alt {alt0:F2}");
            while (Time.time - t0 < 240f && gen == flightGen)
            {
                yield return new WaitForFixedUpdate();
                if (ac == null || ac.disabled) { StickHold.Held = null; StickHold.Throttle = null; Test(false, $"land ({mode}): the aircraft was destroyed at {Time.time - t0:F1} s"); yield break; }
                if (inp == null) { inp = ac.GetInputs(); if (inp == null) continue; }
                var rv = ac.rb.velocity; float vy = rv.y, spd = rv.magnitude;
                float gamma = Mathf.Asin(Mathf.Clamp(vy / Mathf.Max(spd, 1f), -1f, 1f)) * Mathf.Rad2Deg, pitch = Pitch(ac), aoa = pitch - gamma;
                q = Mathf.Lerp(q, (pitch - prevPitch) / Time.fixedDeltaTime, 0.3f); prevPitch = pitch;   // pitch rate, deg/s, smoothed
                float bank = -Mathf.Asin(Mathf.Clamp(ac.transform.right.y, -1f, 1f)) * Mathf.Rad2Deg;   // + right wing down
                Vector3 rel = ac.GlobalPosition() - td; float along = Vector3.Dot(rel, axis), across = Vector3.Cross(axis, rel).y;
                float d = Mathf.Max(-along, 0f), h = ac.radarAlt - alt0;   // the wheels' height (radar alt less its on-ground value)
                var trk = rv; trk.y = 0f; float hdgErr = trk.sqrMagnitude > 1f ? Vector3.SignedAngle(axis, trk, Vector3.up) : 0f;
                // wings level on the centreline: bank toward it (at most 8 deg), roll stick for the bank
                float bankWant = Mathf.Clamp(-0.03f * across - 1.2f * hdgErr, -8f, 8f);
                float roll = Mathf.Clamp(0.06f * (bankWant - bank), -0.5f, 0.5f);
                vyHist.Enqueue(vy); while (vyHist.Count > 10) vyHist.Dequeue();
                if (!armed && h > 10f && Time.time - t0 > 1f) armed = true;   // the radar altitude reads its on-ground value for a moment after the move
                if (armed && !down && h < 0.4f)
                {
                    down = true; tdVy = vyHist.Min(); tdKt = spd * 3.6f / 1.852f; tdPitch = pitch; tdAoa = aoa;
                    Logger.LogInfo($"  touchdown t {Time.time - t0:F1} s: sink {-tdVy:F2} m/s, {tdKt:F0} kt, pitch {pitch:F1}, AoA {aoa:F1}, {along:F0} m from the aim point, {across:F1} m off the centreline");
                    flareT = Time.time;
                }
                if (down)
                {
                    StickHold.Held = new Vector3(0f, roll, 0f); StickHold.Throttle = 0f; inp.brake = 1f;
                    if (Time.time - flareT > 25f || spd < 3f) break;
                    continue;
                }
                float stick, thr;
                if (armed && !flaring && h < flareH) { flaring = true; flareT = Time.time; flareVy = vy; Logger.LogInfo($"  flare at {h:F1} m: sink {-vy:F2} m/s, {spd * 3.6f / 1.852f:F0} kt, pitch {pitch:F1}, AoA {aoa:F1}"); }
                if (flaring)
                {
                    thr = 0f;
                    // "fullaft": full nose-up stick until the sink is gone (the authority: how soon, how far the nose came up), then a player's flare
                    if (mode == "fullaft" && vy < 0f && pullEnd < 0f) stick = -1f;
                    else
                    {
                        // a player's flare: aim for a sink that eases from the approach's to 0.7 m/s at the wheels
                        float want = -Mathf.Lerp(0.7f, -flareVy, Mathf.Clamp01((h - 1f) / (flareH - 1f)));
                        float gWantF = Mathf.Asin(Mathf.Clamp(want / Mathf.Max(spd, 1f), -1f, 1f)) * Mathf.Rad2Deg;
                        stick = PitchHold(gWantF + aoa + 0.8f * (want - vy), pitch, q, ref trim);
                    }
                    if (mode == "fullaft" && pullEnd < 0f && vy >= 0f) { pullEnd = Time.time; pullS = Time.time - flareT; pullPitch = pitch; trim = -0.25f; Logger.LogInfo($"  full nose-up: sink gone {Time.time - flareT:F1} s after the pull, {h:F1} m up, pitch {pitch:F1}, AoA {aoa:F1}, {spd * 3.6f / 1.852f:F0} kt"); flareVy = -0.7f; }
                    maxPitch = Mathf.Max(maxPitch, pitch); maxAoa = Mathf.Max(maxAoa, aoa); minStick = Mathf.Min(minStick, stick);
                }
                else
                {
                    // on the glide path: flight path angle toward -3 deg plus a correction for the height error, speed on the throttle
                    float err = rel.y - d * Mathf.Tan(Glide * Mathf.Deg2Rad);   // the path from the touchdown point, not the terrain under it
                    float gWant = Mathf.Clamp(-Glide - 0.04f * err, -5f, 0f);
                    stick = PitchHold(gWant + aoa, pitch, q, ref trim);
                    thrI = Mathf.Clamp01(thrI + 0.002f * (v - spd));
                    thr = Mathf.Clamp01(thrI + 0.08f * (v - spd));
                }
                StickHold.Held = new Vector3(stick, roll, 0f); StickHold.Throttle = thr; inp.brake = 0f;
                if (Time.time >= nextLog)
                {
                    nextLog = Time.time + (flaring ? 0.25f : 2f);
                    Logger.LogInfo($"  {(flaring ? "flare" : "final")} t {Time.time - t0:F1}: {d:F0} m out, h {h:F1}, above td {rel.y:F0} (path {d * Mathf.Tan(Glide * Mathf.Deg2Rad):F0}), sink {-vy:F2}, {spd * 3.6f / 1.852f:F0} kt, "
                                 + $"pitch {pitch:F1}, AoA {aoa:F1}, gamma {gamma:F1}, bank {bank:F0}, off {across:F0} m, stick {stick:F2} (trim {trim:F2}) thr {thr:F2}, gear {ac.gearState}");
                }
            }
            StickHold.Held = null; StickHold.Throttle = null; if (inp != null) inp.brake = 0f;
            int intact = Intact();
            if (!down) { Test(false, $"land ({mode}): no touchdown"); yield break; }
            Logger.LogInfo($"  flare ({mode}): highest pitch {maxPitch:F1}, highest AoA {maxAoa:F1}, most stick {-minStick:F2} nose up; parts intact {intact}/{intact0}");
            // "fullaft" is judged on the pull (the sink gone within 3 s, the nose up 6 deg or more); its touchdown, after a
            // balloon, is logged but not judged
            if (mode == "fullaft")
                Test(pullS > 0f && pullS <= 3f && pullPitch >= 6f && intact == intact0 && !ac.disabled,
                     $"land (fullaft): full nose-up stick took the sink off in {pullS:F1} s with the nose {pullPitch:F1} deg up; parts intact {intact}/{intact0}");
            else Test(-tdVy <= 1.8f && intact == intact0 && !ac.disabled,
                 $"land ({mode}): touchdown sink {-tdVy:F2} m/s at {tdKt:F0} kt, pitch {tdPitch:F1}, AoA {tdAoa:F1}; parts intact {intact}/{intact0}");
        }

        System.Collections.IEnumerator Rollout(Aircraft ac, float kmh)
        {
            var bodies = FindObjectsOfType<UnitPart>().Where(q => q.parentUnit == ac).Select(q => q.rb).Where(r => r != null).Distinct().ToList();
            var fwd = Vector3.ProjectOnPlane(ac.transform.forward, Vector3.up).normalized;
            foreach (var rb in bodies) rb.velocity = fwd * kmh / 3.6f;
            var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
            typeof(Aircraft).GetField("velocityPrev", bf)?.SetValue(ac, fwd * kmh / 3.6f);
            var pvp = typeof(Pilot).GetField("velocityPrev", bf);
            foreach (var pl in ac.pilots) if (pl != null) pvp?.SetValue(pl, fwd * kmh / 3.6f);
            ++flightGen;
            var inp = ac.GetInputs(); var start = ac.GlobalPosition(); float t0 = Time.time, minPitch = 0f, p0 = Pitch(ac);
            while (Time.time - t0 < 60f)
            {
                yield return null;
                if (inp == null) inp = ac.GetInputs();
                StickHold.Held = Vector3.zero; StickHold.Throttle = 0f;
                if (inp != null) inp.brake = 1f;
                minPitch = Mathf.Min(minPitch, Pitch(ac) - p0);
                if (ac.speed < 1f && Time.time - t0 > 1f) break;
            }
            float dist = Vector3.ProjectOnPlane(ac.GlobalPosition() - start, Vector3.up).magnitude;
            Logger.LogInfo($"  rollout from {kmh} km/h: stopped in {dist:F0} m, {Time.time - t0:F1} s; nose dipped {-minPitch:F2} deg under braking");
            Test(ac != null && !ac.disabled && ac.speed < 1f, $"rollout from {kmh} km/h: stopped in {dist:F0} m, {Time.time - t0:F1} s");
            if (inp != null) inp.brake = 0f;
            StickHold.Held = null; StickHold.Throttle = null;
        }
System.Collections.IEnumerator GTest(Aircraft ac, float pitch, bool check = true)
        {
            int gen = ++flightGen; StickHold.Held = Vector3.zero;
            var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
            var fwd = ac.transform.forward; fwd.y = 0f; fwd.Normalize();
            List<Rigidbody> Bodies() => FindObjectsOfType<UnitPart>().Where(p => p.parentUnit == ac).Select(p => p.rb).Where(r => r != null).Distinct().ToList();
            foreach (var rb in Bodies()) { rb.isKinematic = false; rb.transform.position += Vector3.up * 1500f; rb.position = rb.transform.position; rb.velocity = fwd * 220f; rb.angularVelocity = Vector3.zero; }
            var vp = typeof(Pilot).GetField("velocityPrev", bf);
            foreach (var pl in ac.pilots) if (pl != null) vp?.SetValue(pl, fwd * 220f);
            typeof(Aircraft).GetField("velocityPrev", bf)?.SetValue(ac, fwd * 220f);
            for (int i = 0; i < 50; i++) yield return new WaitForFixedUpdate();   // settle at 1 g
            var root = ac.rb;
            var parts = FindObjectsOfType<UnitPart>().Where(p => p.parentUnit == ac && p.rb != null && p.rb != root).ToList();
            var rest = parts.ToDictionary(p => p, p => root.transform.InverseTransformPoint(p.transform.position));
            // nose up about the root: rigid, so the parts keep their relative poses
            var q = Quaternion.AngleAxis(-pitch, ac.transform.right);
            var pivot = root.position;
            foreach (var rb in Bodies()) { rb.position = pivot + q * (rb.position - pivot); rb.rotation = q * rb.rotation; rb.transform.SetPositionAndRotation(rb.position, rb.rotation); }
            float maxG = 0f; var worst = parts.ToDictionary(p => p, p => 0f);
            var gs = new List<float>();
            for (int i = 0; i < 100; i++)
            {
                yield return new WaitForFixedUpdate();
                maxG = Mathf.Max(maxG, ac.gForce);
                if (i >= 10) gs.Add(ac.gForce);   // after the jolt of the instant tilt
                foreach (var p in parts) if (p != null && p.rb != null) worst[p] = Mathf.Max(worst[p], (root.transform.InverseTransformPoint(p.transform.position) - rest[p]).magnitude);
            }
            // The tilt is instant, so the first steps carry a jolt well above the pull it sets up (4.9 g peak for a 3.3 g
            // pull); the median after it is the sustained g, and is what's checked.
            gs.Sort(); float holdG = gs.Count > 0 ? gs[gs.Count / 2] : 0f;
            Logger.LogInfo($"  gtest {pitch} deg: sustained g {holdG:F2} (median after the first 10 steps), peak {maxG:F1}, iterations {root.solverIterations}/{root.solverVelocityIterations}");
            if (check) Test(holdG > 2.5f && holdG < 5f, $"g-test {pitch} deg pull: sustained {holdG:F2} g, peak {maxG:F1} g (2.5 to 5 g expected)");
            if (ac != null && !ac.disabled) StartCoroutine(Cruise(ac, gen));
            foreach (var kv in worst.OrderByDescending(kv => kv.Value).Take(10)) Logger.LogInfo($"    {kv.Key.name}: {kv.Value * 100f:F1} cm");
        }

    }

    /// <summary>Logs collisions between a tracked aircraft and anything that isn't part of it (trackai).</summary>
    internal class ContactLog : MonoBehaviour
    {
        private Aircraft ac; private BepInEx.Logging.ManualLogSource log; private float lastT = -10f; private string lastWhat;
        public void Init(Aircraft a, BepInEx.Logging.ManualLogSource l) { ac = a; log = l; }
        private void OnCollisionEnter(Collision c)
        {
            if (ac == null || c.contactCount == 0) return;
            var other = c.collider; if (other == null || other.GetComponentInParent<Aircraft>() == ac) return;
            var cp = c.GetContact(0); var own = cp.thisCollider;
            string path = other.name; for (var t = other.transform.parent; t != null && path.Length < 160; t = t.parent) path = t.name + "/" + path;
            string what = (own ? own.name : "?") + " -> " + path;
            if (what == lastWhat && Time.time - lastT < 1f) return;
            lastWhat = what; lastT = Time.time;
            var lp = ac.transform.InverseTransformPoint(cp.point);
            log.LogInfo($"  contact: {what} (layer {LayerMask.LayerToName(other.gameObject.layer)}), impulse {c.impulse.magnitude:F0} N.s, at aircraft ({lp.x:F1}, {lp.y:F1}, {lp.z:F1}), {ac.speed:F1} m/s");
        }
    }
}
