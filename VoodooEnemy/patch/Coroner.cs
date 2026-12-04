// VoodooEnemy v81 Patch: Coroner support, added with Harmony once the fixed VoodooEnemy has loaded.
// Copyright (C) 2026 9-7-8. SPDX-License-Identifier: GPL-3.0-or-later (this patch's own code only; VoodooEnemy is
// its creator's, has no licence, and isn't included).
using System;
using System.Linq;
using System.Reflection;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using HarmonyLib;

namespace VoodooEnemyV81Patch
{
    /// <summary>Coroner support (soft dependency). VoodooEnemy's ghost teleports the player it touches and deals 20 damage
    /// (VoodooEnemyAI.TeleportPlayerToRandomPos, cause "Unknown"); at 20 health or less that kills them. With Coroner
    /// installed, that death gets its own line on the performance report (the lines ship in
    /// BepInEx/config/EliteMasterEric-Coroner/Strings_en-us_voodooenemy.xml). Without Coroner nothing here does anything.
    /// Coroner is reached by reflection, so this patcher has no reference to it. TeleportPlayerToRandomPos runs on the
    /// touched player's own game (VoodooEnemy only acts on the local player), where KillPlayer acts; Coroner shares the
    /// cause with everyone by its name.</summary>
    static class Coroner
    {
        const string Guid = "com.elitemastereric.coroner";
        const string Key = "DeathEnemyVoodoo";

        static bool hooked;
        static ManualLogSource log;
        [ThreadStatic] static object hitting;   // the player VoodooEnemy is teleporting and hurting right now
        static object cause;                    // Coroner's AdvancedCauseOfDeath for Key, once registered
        static MethodInfo setCause;
        static bool failed;

        internal static void Hook(Assembly voodoo, Harmony harmony, ManualLogSource logSource)
        {
            if (hooked) return;
            log = logSource;
            try
            {
                var teleport = voodoo.GetType("VoodooEnemy.VoodooEnemyAI")?.GetMethod("TeleportPlayerToRandomPos", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                var kill = AccessTools.TypeByName("GameNetcodeStuff.PlayerControllerB")?.GetMethod("KillPlayer", BindingFlags.Public | BindingFlags.Instance);
                if (teleport == null || kill == null) { log.LogWarning("VoodooEnemy's teleport or the game's KillPlayer wasn't found; Coroner won't get Voodoo's death line."); return; }
                harmony.Patch(teleport, prefix: new HarmonyMethod(typeof(Coroner), nameof(StartHit)), finalizer: new HarmonyMethod(typeof(Coroner), nameof(EndHit)));
                harmony.Patch(kill, prefix: new HarmonyMethod(typeof(Coroner), nameof(BeforeKill)));
                hooked = true;
            }
            catch (Exception e) { log.LogWarning("Couldn't add the Coroner support: " + e.Message); }
        }

        static void StartHit(object __0) => hitting = __0;

        static Exception EndHit(Exception __exception) { hitting = null; return __exception; }

        static void BeforeKill(object __instance)
        {
            if (hitting == null || !ReferenceEquals(__instance, hitting) || failed) return;
            if (!Chainloader.PluginInfos.ContainsKey(Guid)) return;
            try
            {
                if (cause == null) Register();
                setCause.Invoke(null, new[] { __instance, cause });
            }
            catch (Exception e) { failed = true; log.LogWarning("Couldn't tell Coroner how the player died: " + e.Message); }
        }

        static void Register()
        {
            var api = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("Coroner.API", false)).FirstOrDefault(t => t != null)
                      ?? throw new InvalidOperationException("Coroner.API not found");
            setCause = api.GetMethods(BindingFlags.Public | BindingFlags.Static)
                .First(m => m.Name == "SetCauseOfDeath" && m.GetParameters()[0].ParameterType.Name == "PlayerControllerB");
            bool known = (bool)api.GetMethod("IsRegistered", new[] { typeof(string) }).Invoke(null, new object[] { Key });
            if (known) throw new InvalidOperationException(Key + " is already registered by another mod");
            cause = api.GetMethod("Register", new[] { typeof(string) }).Invoke(null, new object[] { Key });
        }
    }
}
