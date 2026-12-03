// Diversity v81 Patch: fixes added with Harmony once the fixed Diversity has loaded.
// Copyright (C) 2026 9-7-8. SPDX-License-Identifier: GPL-3.0-or-later (this patch's own code only; Diversity is
// IntegrityChaos's, under CC BY-NC-SA 4.0, and isn't included).
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;

namespace DiversityV81Patch
{
    /// <summary>Runtime fixes: a guard on Diversity's save hook, and letting players join a host with Diversity.</summary>
    public static partial class Fixes
    {
        static PropertyInfo singleton;
        static bool guarded;

        /// <summary>Diversity's prefix on GameNetworkManager.SaveGame reads NetworkManager.Singleton, which is already gone
        /// when the game quits; the exception then skipped the game's own save on quit. Diversity's part is skipped in that
        /// case only. Applied to the fixed copy once it has loaded, so Harmony only ever reads code that's valid on v81.</summary>
        public static void GuardSaveOnQuit(Assembly diversity, Harmony harmony, ManualLogSource log)
        {
            if (guarded) return;
            try
            {
                var target = diversity.GetType("DiversityRemastered.Patches.GameNetworkManagerPatch")?.GetMethod("SaveGame", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static);
                if (target == null) { log.LogWarning("Diversity's save hook wasn't found; the quit-save guard is off."); return; }
                harmony.Patch(target, prefix: new HarmonyMethod(typeof(Fixes), nameof(SaveGuard)));
                guarded = true;
            }
            catch (Exception e) { log.LogWarning("Couldn't add the quit-save guard: " + e.Message); }
        }

        static bool SaveGuard()
        {
            singleton ??= AccessTools.TypeByName("Unity.Netcode.NetworkManager")?.GetProperty("Singleton", BindingFlags.Public | BindingFlags.Static);
            object nm = singleton?.GetValue(null);
            return nm is UnityEngine.Object o ? o != null : nm != null;   // false = skip Diversity's part; the game's save still runs
        }

        static bool joinFixed, joinLogged;
        static FieldInfo syncList;
        static PropertyInfo isSpawned, isSceneObject;

        /// <summary>Diversity puts four posters in the ship (DiversityManager.SetupGame). Their prefabs carry a NetworkObject that is
        /// never spawned; each game makes its own posters. When a player joins, v81's Netcode sends every NetworkObject below a
        /// spawned one, spawned or not (SceneEventData.SortParentedNetworkObjects), and an unspawned one throws
        /// "Nullable object must have a value" (its IsSceneObject was never set). The joining player is then refused, every time:
        /// nobody could join a host with Diversity. Found by an automated two-client LAN check on 2026-12-02.
        /// The fix drops, from the list sent to the joining player, only the objects that would throw: never spawned and with no
        /// scene flag. Nothing else in the list changes, and the posters stay as they are in each game.</summary>
        public static void LetClientsJoin(Harmony harmony, ManualLogSource log)
        {
            if (joinFixed) return;
            try
            {
                var sed = AccessTools.TypeByName("Unity.Netcode.SceneEventData");
                var no = AccessTools.TypeByName("Unity.Netcode.NetworkObject");
                var target = sed == null ? null : AccessTools.Method(sed, "AddSpawnedNetworkObjects");
                syncList = sed == null ? null : AccessTools.Field(sed, "m_NetworkObjectsSync");
                isSpawned = no == null ? null : AccessTools.Property(no, "IsSpawned");
                isSceneObject = no == null ? null : AccessTools.Property(no, "IsSceneObject");
                if (target == null || syncList == null || isSpawned == null || isSceneObject == null)
                { log.LogWarning("Netcode's join code wasn't found as expected; the join fix is off."); return; }
                harmony.Patch(target, postfix: new HarmonyMethod(typeof(Fixes), nameof(DropUnspawned)));
                joinFixed = true;
            }
            catch (Exception e) { log.LogWarning("Couldn't add the join fix: " + e.Message); }
        }

        static void DropUnspawned(object __instance)
        {
            if (!(syncList.GetValue(__instance) is System.Collections.IList list)) return;
            var dropped = new List<string>();
            for (int i = list.Count - 1; i >= 0; i--)
            {
                var o = list[i] as UnityEngine.Component;
                if (o == null || (bool)isSpawned.GetValue(o) || isSceneObject.GetValue(o) != null) continue;
                dropped.Add(o.name);
                list.RemoveAt(i);
            }
            if (dropped.Count > 0 && !joinLogged)
            {
                joinLogged = true;
                Patcher.Log.LogInfo($"Not sending {dropped.Count} never-spawned network objects to the joining player (Diversity's ship posters): {string.Join(", ", dropped)}");
            }
        }
    }
}
