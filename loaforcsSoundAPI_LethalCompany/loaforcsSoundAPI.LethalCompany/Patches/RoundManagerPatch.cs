using HarmonyLib;
using loaforcsSoundAPI.LethalCompany.Conditions;
using loaforcsSoundAPI.LethalCompany.Reporting;
using loaforcsSoundAPI.Reporting;
using loaforcsSoundAPI.Core.Util.Extensions;
using loaforcsSoundAPI.LethalCompany.Conditions.Dungeon;

namespace loaforcsSoundAPI.LethalCompany.Patches;

[HarmonyPatch(typeof(RoundManager))]
static class RoundManagerPatch {
	[HarmonyPatch(nameof(RoundManager.GenerateNewFloor)), HarmonyPostfix, HarmonyWrapSafe]
	static void Reporting(RoundManager __instance) {
		if(SoundReportHandler.CurrentReport == null) return;
		// v81 fork: null-safe (the generator or the level can be missing)
		var flow = __instance.dungeonGenerator ? __instance.dungeonGenerator.Generator?.DungeonFlow : null;
		if (flow) LethalCompanySoundReport.foundDungeonTypes.AddUnique(flow.name);
		if (StartOfRound.Instance && StartOfRound.Instance.currentLevel)
			LethalCompanySoundReport.foundMoonNames.AddUnique(StartOfRound.Instance.currentLevel.name);
	}

	[HarmonyPatch(nameof(RoundManager.Awake)), HarmonyPostfix, HarmonyWrapSafe]
	static void ListenForPowerChanges(RoundManager __instance) {
		if (__instance.onPowerSwitch == null) return;
		__instance.onPowerSwitch.AddListener(power => {
			DungeonPowerStateCondition.CurrentPowerState = power;
		});
	}
}