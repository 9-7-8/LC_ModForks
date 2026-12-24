using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace VileVendingAtCompany
{
    /// <summary>Our own add-on for the Vile Vending Machine v81 Fork (not a fork). The owner's words (2026-12-23): "None of my players
    /// engage with it during runs because dying on a run sucks, but dying on gordion is funny".
    /// With Enabled on:
    /// - Never on a moon. Each moon's enemy lists give the machine rarity 0 when the moon loads (put back if Enabled is turned off),
    ///   and any machine that still spawns on a moon (another mod's spawn) is despawned by the host before it places itself.
    /// - One at the Company. Each time the ship lands at the Company (scene CompanyBuilding), the host spawns exactly one through the
    ///   game's own RoundManager.SpawnEnemyGameObject (a normal network spawn, so every player has it) and places it with the
    ///   machine's own placement test: its back against a wall, its body and front clear (its own colliders, as it does by a door),
    ///   on the floor, near the selling desk but not by it, away from the ship and from doors and other things players use. A
    ///   second machine at the Company is despawned. The one placed is despawned when the ship leaves.
    /// Host only; the machine itself (and its own settings) is unchanged. The vending machine's code is reached by reflection.</summary>
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency(VvmGuid)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "nine78.vilevendingatcompany", Name = "Vile Vending At The Company", Version = "0.1.0";
        internal const string VvmGuid = "LethalCompanyVileVendingMachine";
        internal const string CompanyScene = "CompanyBuilding";

        internal static ManualLogSource Log;
        internal static ConfigEntry<bool> Enabled;
        internal static ConfigEntry<string> Position;
        static Plugin me;

        static EnemyType vvm;
        static FieldInfo backF, frontF, centreF, floorF;
        static MethodInfo success, colliding;
        static Type sideType, doorSideType;
        static NetworkObject ours;
        static bool landedHere;
        static readonly Dictionary<SpawnableEnemyWithRarity, int> zeroed = new Dictionary<SpawnableEnemyWithRarity, int>();

        void Awake()
        {
            me = this;
            Log = Logger;
            Enabled = Config.Bind("General", "Enabled", true,
                "The Vile Vending Machine never spawns on moons; instead the host places exactly one at the Company each time the ship lands there (gone when the ship leaves). Off = the vending machine spawns as its own settings say.");
            Position = Config.Bind("General", "Position", "",
                "Empty = found by itself near the selling desk. Or a fixed spot at the Company: \"x, y, z, facing\" (metres and degrees; the log shows the spot it found, in this form).");
            try
            {
                var server = AccessTools.TypeByName("LethalCompanyVileVendingMachine.VileVendingMachineServer") ?? throw new TypeLoadException("VileVendingMachineServer");
                var plugin = AccessTools.TypeByName("LethalCompanyVileVendingMachine.VileVendingMachinePlugin") ?? throw new TypeLoadException("VileVendingMachinePlugin");
                vvm = AccessTools.Field(plugin, "_vileVendingMachineEnemyType")?.GetValue(null) as EnemyType ?? throw new MissingFieldException("VileVendingMachinePlugin", "_vileVendingMachineEnemyType");
                backF = Need(server, "backCollider"); frontF = Need(server, "frontCollider"); centreF = Need(server, "centreCollider"); floorF = Need(server, "floorCollider");
                colliding = AccessTools.Method(server, "IsColliderColliding") ?? throw new MissingMethodException(server.Name, "IsColliderColliding");
                success = AccessTools.Method(server, "PlacementSuccess") ?? throw new MissingMethodException(server.Name, "PlacementSuccess");
                var ps = success.GetParameters();
                sideType = ps[1].ParameterType; doorSideType = ps[2].ParameterType;
                var place = AccessTools.Method(server, "PlaceVendingMachine") ?? throw new MissingMethodException(server.Name, "PlaceVendingMachine");
                var h = new Harmony(Guid);
                h.Patch(place, prefix: new HarmonyMethod(typeof(Plugin), nameof(PlacePrefix)));
                h.Patch(AccessTools.Method(typeof(RoundManager), nameof(RoundManager.LoadNewLevel)), prefix: new HarmonyMethod(typeof(Plugin), nameof(LevelPrefix)));
                h.Patch(AccessTools.Method(typeof(StartOfRound), "ShipLeave"), postfix: new HarmonyMethod(typeof(Plugin), nameof(ShipLeavePostfix)));
                var go = new GameObject("VileVendingAtCompany") { hideFlags = HideFlags.HideAndDontSave };
                DontDestroyOnLoad(go);
                go.AddComponent<Runner>();
                Log.LogInfo($"{Name} {Version} loaded{(Enabled.Value ? "" : "; it's off in the settings")}");
            }
            catch (Exception e) { Log.LogError($"{Name} couldn't be set up, so the Vile Vending Machine spawns as before: {e}"); }
        }

        static FieldInfo Need(Type t, string name) => AccessTools.Field(t, name) ?? throw new MissingFieldException(t.Name, name);

        static bool IsCompany(SelectableLevel l) => l != null && l.sceneName == CompanyScene;
        static bool AtCompany => StartOfRound.Instance != null && IsCompany(StartOfRound.Instance.currentLevel);
        static bool IsServer => NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer;

        // ---------------- never on moons ----------------
        static void LevelPrefix(SelectableLevel newLevel)
        {
            try
            {
                if (!Enabled.Value)
                {
                    foreach (var kv in zeroed) if (kv.Key != null) kv.Key.rarity = kv.Value;
                    zeroed.Clear();
                    return;
                }
                if (newLevel == null || IsCompany(newLevel)) return;
                foreach (var list in new[] { newLevel.Enemies, newLevel.OutsideEnemies, newLevel.DaytimeEnemies })
                    if (list != null)
                        foreach (var s in list)
                            if (s != null && s.enemyType == vvm && s.rarity > 0) { zeroed[s] = s.rarity; s.rarity = 0; }
            }
            catch (Exception e) { Log.LogWarning("Couldn't take the vending machine off this moon's spawn list (a spawned one is still removed): " + e.Message); }
        }

        /// <summary>The machine's own placement (host, from its Start): ours at the Company is placed by us; any other is removed.</summary>
        static bool PlacePrefix(MonoBehaviour __instance, Action callback, ref IEnumerator __result)
        {
            if (!Enabled.Value || __instance == null) return true;
            if (AtCompany && ours != null && __instance.gameObject == ours.gameObject) { __result = PlaceAtCompany(__instance, callback); return false; }
            __result = Remove(__instance, AtCompany ? "a second one at the Company" : "on a moon");
            return false;
        }

        static IEnumerator Remove(MonoBehaviour m, string why)
        {
            yield return null;
            if (m == null) yield break;
            var net = m.GetComponent<NetworkObject>();
            if (net == null || !net.IsSpawned) yield break;
            try
            {
                if (RoundManager.Instance != null) RoundManager.Instance.DespawnEnemyOnServer(net); else net.Despawn(true);
                Log.LogInfo($"Removed a Vile Vending Machine ({why}): it only appears at the Company.");
            }
            catch (Exception e) { Log.LogWarning($"Couldn't remove a Vile Vending Machine ({why}): {e.Message}"); }
        }

        static void ShipLeavePostfix()
        {
            if (!IsServer || ours == null) return;
            try { if (ours.IsSpawned && RoundManager.Instance != null) RoundManager.Instance.DespawnEnemyOnServer(ours); }
            catch (Exception e) { Log.LogWarning("Couldn't remove the Company's vending machine as the ship left: " + e.Message); }
            ours = null;
        }

        // ---------------- one at the Company ----------------
        class Runner : MonoBehaviour
        {
            void Update()
            {
                var sor = StartOfRound.Instance;
                if (sor == null || !IsServer) return;
                bool here = sor.shipHasLanded && !sor.inShipPhase && !sor.shipIsLeaving && IsCompany(sor.currentLevel);
                if (!here) { landedHere = false; return; }
                if (landedHere || !Enabled.Value) return;
                landedHere = true;
                if (ours != null && ours.IsSpawned) return;
                StartCoroutine(Spawn());
            }
        }

        static IEnumerator Spawn()
        {
            yield return new WaitForSeconds(2f);
            if (!AtCompany || RoundManager.Instance == null || !IsServer) yield break;
            var desk = UnityEngine.Object.FindObjectOfType<DepositItemsDesk>();
            var at = desk != null ? desk.transform.position : StartOfRound.Instance.elevatorTransform.position + Vector3.up * 20f;
            try
            {
                var r = RoundManager.Instance.SpawnEnemyGameObject(at, 0f, -1, vvm);
                if (!r.TryGet(out ours)) Log.LogWarning("The Company's vending machine didn't spawn.");
            }
            catch (Exception e) { Log.LogWarning("Couldn't spawn the Company's vending machine: " + e.Message); ours = null; }
        }

        static IEnumerator PlaceAtCompany(MonoBehaviour m, Action callback)
        {
            yield return new WaitForFixedUpdate();
            if (m == null) yield break;
            bool found;
            Vector3 pos = default; Quaternion rot = default;
            try { found = Fixed(out pos, out rot) || Find(m, out pos, out rot); }
            catch (Exception e) { Log.LogWarning("Looking for a spot at the Company went wrong: " + e.Message); found = false; }
            if (!found)
            {
                Log.LogWarning("No spot for the vending machine at the Company (set General/Position to place it by hand); none this time.");
                yield return Remove(m, "no spot at the Company");
                yield break;
            }
            m.transform.SetPositionAndRotation(pos, rot);
            Log.LogInfo($"Vile Vending Machine placed at the Company: \"{pos.x.ToString("0.00", CultureInfo.InvariantCulture)}, {pos.y.ToString("0.00", CultureInfo.InvariantCulture)}, {pos.z.ToString("0.00", CultureInfo.InvariantCulture)}, {rot.eulerAngles.y.ToString("0", CultureInfo.InvariantCulture)}\" (General/Position takes this form).");
            var done = success.Invoke(m, new object[] { -1, Enum.ToObject(sideType, 0), Enum.ToObject(doorSideType, 0), callback }) as IEnumerator;
            if (done != null) yield return m.StartCoroutine(done);
        }

        static bool Fixed(out Vector3 pos, out Quaternion rot)
        {
            pos = default; rot = default;
            var parts = (Position.Value ?? "").Split(',').Select(s => s.Trim()).Where(s => s != "").ToArray();
            if (parts.Length != 4) { if (parts.Length > 0) Log.LogWarning("General/Position needs \"x, y, z, facing\"; finding a spot instead."); return false; }
            var n = new float[4];
            for (int i = 0; i < 4; i++)
                if (!float.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out n[i])) { Log.LogWarning("General/Position isn't four numbers; finding a spot instead."); return false; }
            pos = new Vector3(n[0], n[1], n[2]); rot = Quaternion.Euler(0f, n[3], 0f);
            return true;
        }

        /// <summary>A spot near the selling desk with a wall behind, tested with the machine's own colliders (back on the wall, body
        /// and front clear), as it tests a spot beside a door.</summary>
        static bool Find(MonoBehaviour m, out Vector3 pos, out Quaternion rot)
        {
            pos = default; rot = default;
            var sor = StartOfRound.Instance;
            int mask = sor.collidersAndRoomMaskAndDefault;
            var desk = UnityEngine.Object.FindObjectOfType<DepositItemsDesk>();
            if (desk == null) return false;
            var deskBox = desk.triggerCollider != null ? desk.triggerCollider.bounds : new Bounds(desk.transform.position, Vector3.one);
            var d = deskBox.center;
            var ship = sor.elevatorTransform.position;
            var busy = UnityEngine.Object.FindObjectsOfType<InteractTrigger>().Select(t => t.transform.position)
                .Concat(UnityEngine.Object.FindObjectsOfType<DoorLock>().Select(x => x.transform.position))
                .Concat(UnityEngine.Object.FindObjectsOfType<EntranceTeleport>().Select(x => x.transform.position)).ToList();
            var back = (Collider)backF.GetValue(m); var front = (Collider)frontF.GetValue(m); var centre = (Collider)centreF.GetValue(m);
            var floorCol = (Component)floorF.GetValue(m);
            float floorOffset = floorCol != null ? floorCol.transform.localPosition.y : 0f;
            bool Hits(Collider c) => c != null && (bool)colliding.Invoke(m, new object[] { c, (LayerMask)mask });
            var t = m.transform;
            var start = (t.position, t.rotation);
            float best = float.MaxValue;
            for (float r = 5f; r <= 20f; r += 1.5f)
                for (int a = 0; a < 24; a++)
                {
                    float ang = a * 15f * Mathf.Deg2Rad;
                    var p = d + new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * r;
                    if (!Physics.Raycast(new Vector3(p.x, d.y + 3f, p.z), Vector3.down, out var floor, 10f, mask, QueryTriggerInteraction.Ignore) || floor.normal.y < 0.9f) continue;
                    var f = floor.point;
                    if (Mathf.Abs(f.y - d.y) > 4f) continue;
                    if (Flat(f - ship).magnitude < 15f || (sor.shipBounds != null && sor.shipBounds.bounds.Contains(f))) continue;   // the ship
                    if ((deskBox.ClosestPoint(f) - f).magnitude < 5f) continue;                                                     // the sell counter
                    if (busy.Any(b => (b - f).magnitude < 3.5f)) continue;                                                           // doors, buttons
                    // the nearest wall within 2 m
                    var o = f + Vector3.up;
                    RaycastHit wall = default; float wd = float.MaxValue;
                    for (int k = 0; k < 16; k++)
                    {
                        var dir = Quaternion.Euler(0f, k * 22.5f, 0f) * Vector3.forward;
                        if (Physics.Raycast(o, dir, out var w, 2f, mask, QueryTriggerInteraction.Ignore) && Mathf.Abs(w.normal.y) < 0.3f && w.distance < wd) { wd = w.distance; wall = w; }
                    }
                    if (wd == float.MaxValue) continue;
                    var face = Flat(wall.normal).normalized;
                    if (face.sqrMagnitude < 0.5f) continue;
                    var q = Quaternion.LookRotation(face);
                    var at = new Vector3(wall.point.x, f.y + floorOffset, wall.point.z) - face * 0.1f;
                    bool ok = false;
                    for (int k = 0; k < 100 && !ok; k++)
                    {
                        at += face * 0.02f;
                        t.SetPositionAndRotation(at, q);
                        Physics.SyncTransforms();
                        ok = Hits(back) && !Hits(front) && !Hits(centre);
                    }
                    if (!ok) continue;
                    bool seen = !Physics.Linecast(o, d, mask, QueryTriggerInteraction.Ignore);
                    float score = Mathf.Abs(r - 9f) + Mathf.Abs(f.y - deskBox.min.y) * 2f + (seen ? 0f : 6f);
                    if (score < best) { best = score; pos = at; rot = q; }
                }
            t.SetPositionAndRotation(start.position, start.rotation);
            Physics.SyncTransforms();
            return best < float.MaxValue;
        }

        static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
    }
}
