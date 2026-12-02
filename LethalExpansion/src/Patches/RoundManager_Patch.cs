using HarmonyLib;
using System;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using LethalExpansion.Utils;
using DunGen;
using UnityEngine.SceneManagement;
using UnityEngine.AI;
using Unity.AI.Navigation;
using System.Collections;
using System.Threading.Tasks;
using System.Threading;

namespace LethalExpansion.Patches
{
    [HarmonyPatch(typeof(RoundManager))]
    public class RoundManager_Patch
    {
        // v81 fork: the original replaced the whole method with its v45 copy (which on v81 would skip cruisers, belt bags
        // and the newer drop call). Now the game's own method runs; with PreventScrapWipeWhenAllPlayersDie on, it is
        // simply told that not everyone died, which is the only thing that makes it wipe the ship's scrap.
        private static bool hidAllPlayersDead = false;
        [HarmonyPatch(nameof(RoundManager.DespawnPropsAtEndOfRound))]
        [HarmonyPrefix]
        public static void DespawnPropsAtEndOfRound_Prefix(RoundManager __instance)
        {
            hidAllPlayersDead = false;
            if (__instance.IsServer && StartOfRound.Instance != null && StartOfRound.Instance.allPlayersDead
                && ConfigManager.Instance.FindItemValue<bool>("PreventScrapWipeWhenAllPlayersDie"))
            {
                StartOfRound.Instance.allPlayersDead = false;
                hidAllPlayersDead = true;
            }
        }
        [HarmonyPatch(nameof(RoundManager.DespawnPropsAtEndOfRound))]
        [HarmonyFinalizer]
        public static void DespawnPropsAtEndOfRound_Finalizer()
        {
            if (hidAllPlayersDead && StartOfRound.Instance != null)
            {
                StartOfRound.Instance.allPlayersDead = true;
            }
            hidAllPlayersDead = false;
        }
        [HarmonyPatch(nameof(RoundManager.SpawnMapObjects))]
        [HarmonyPrefix]
        public static bool SpawnMapObjects_Prefix(RoundManager __instance)
        {
            //avoid an error when loading a moon with missing data
            if (__instance.currentLevel.spawnableMapObjects == null || __instance.currentLevel.indoorMapHazards == null)
            {
                return false;
            }
            return true;
        }
        [HarmonyPatch(nameof(RoundManager.PlotOutEnemiesForNextHour))]
        [HarmonyPrefix]
        public static bool PlotOutEnemiesForNextHour_Prefix(RoundManager __instance)
        {
            //avoid an error when loading a moon with missing data
            if (__instance.currentLevel.enemySpawnChanceThroughoutDay == null)
            {
                return false;
            }
            return true;
        }
        [HarmonyPatch(nameof(RoundManager.SpawnEnemiesOutside))]
        [HarmonyPrefix]
        public static bool SpawnEnemiesOutside_Prefix(RoundManager __instance)
        {
            //avoid an error when loading a moon with missing data
            if (__instance.currentLevel.outsideEnemySpawnChanceThroughDay == null)
            {
                return false;
            }
            return true;
        }
        [HarmonyPatch(nameof(RoundManager.SpawnDaytimeEnemiesOutside))]
        [HarmonyPrefix]
        public static bool SpawnDaytimeEnemiesOutside_Prefix(RoundManager __instance)
        {
            //avoid an error when loading a moon with missing data
            if (__instance.currentLevel.daytimeEnemySpawnChanceThroughDay == null)
            {
                return false;
            }
            return true;
        }
        private static bool zeroQuotaWorkaround = false;
        [HarmonyPatch("AdvanceHourAndSpawnNewBatchOfEnemies")]
        [HarmonyPrefix]
        public static bool AdvanceHourAndSpawnNewBatchOfEnemies_Prefix(RoundManager __instance)
        {
            //fix a divide by 0 issue when quota is 0
            if (TimeOfDay.Instance.profitQuota == 0)
            {
                TimeOfDay.Instance.profitQuota = 1;
                zeroQuotaWorkaround = true;
            }
            else
            {
                zeroQuotaWorkaround = false;
            }
            return true;
        }
        [HarmonyPatch("AdvanceHourAndSpawnNewBatchOfEnemies")]
        [HarmonyPostfix]
        public static void AdvanceHourAndSpawnNewBatchOfEnemies_Postfix(RoundManager __instance)
        {
            //reverb the quota to 0 after division, see AdvanceHourAndSpawnNewBatchOfEnemies_Prefix
            if (zeroQuotaWorkaround)
            {
                TimeOfDay.Instance.profitQuota = 0;
                zeroQuotaWorkaround = false;
            }
        }
        [HarmonyPatch(nameof(RoundManager.LoadNewLevel))]
        [HarmonyPrefix]
        public static bool LoadNewLevel_Prefix(RoundManager __instance, int randomSeed, SelectableLevel newLevel)
        {
            if (!ConfigManager.Instance.FindItemValue<bool>("LegacyMoonLoading") && !LethalExpansion.dungeonGeneratorReady)
            {
                LethalExpansion.Log.LogInfo("Waiting for Generator...");
                CheckDungeonGeneratorReady(__instance, randomSeed, newLevel).GetAwaiter();
                return false;
            }
            return true;
        }
        private static async Task CheckDungeonGeneratorReady(RoundManager __instance, int randomSeed, SelectableLevel newLevel)
        {
            const int maxIterations = 40;
            int currentIteration = 0;

            while (currentIteration < maxIterations)
            {
                if (LethalExpansion.dungeonGeneratorReady)
                {
                    break;
                }

                await Task.Delay(250);
                currentIteration++;
            }
            RoundManager.Instance.LoadNewLevel(randomSeed, newLevel);
        }
        // v81 fork: the original replaced the whole of GenerateNewFloor with its v45 copy. On v81 that skipped the
        // game's newer work there (current interior type, tile bounds, culling depth, level ambience), so now the
        // game's own method runs and only LethalExpansion's additions are kept: the seed check below, and the
        // per-moon fire exit amount, set in RuntimeDungeon_Patch just before the interior is generated.
        [HarmonyPatch(nameof(RoundManager.GenerateNewFloor))]
        [HarmonyPrefix]
        public static void GenerateNewFloor_Prefix(RoundManager __instance)
        {
            if (!__instance.hasInitializedLevelRandomSeed)
            {
                __instance.hasInitializedLevelRandomSeed = true;
                __instance.InitializeRandomNumberGenerators();
            }
        }
    }

    [HarmonyPatch(typeof(RuntimeDungeon))]
    public class RuntimeDungeon_Patch
    {
        private const int FireExitPropID = 1231;
        // the game's own fire exit counts, so a moon's override doesn't stay on the shared interior for the next moons
        private static readonly Dictionary<DunGen.Graph.DungeonFlow, IntRange> originalFireExits = new Dictionary<DunGen.Graph.DungeonFlow, IntRange>();

        [HarmonyPatch(nameof(RuntimeDungeon.Generate))]
        [HarmonyPrefix]
        public static void Generate_Prefix(RuntimeDungeon __instance)
        {
            RoundManager round = RoundManager.Instance;
            if (round == null || __instance != round.dungeonGenerator || round.currentLevel == null) return;
            DunGen.Graph.DungeonFlow flow = __instance.Generator?.DungeonFlow;
            DunGen.Graph.DungeonFlow.GlobalPropSettings fireExits = flow?.GlobalProps?.FirstOrDefault(p => p.ID == FireExitPropID);
            if (fireExits == null) return;
            int overwrite = round.currentLevel.GetFireExitAmountOverwrite();
            if (overwrite != 0)
            {
                if (!originalFireExits.ContainsKey(flow)) originalFireExits[flow] = fireExits.Count;
                fireExits.Count = new IntRange(overwrite, overwrite);
            }
            else if (originalFireExits.TryGetValue(flow, out IntRange original))
            {
                fireExits.Count = original;
                originalFireExits.Remove(flow);
            }
        }
    }
}
