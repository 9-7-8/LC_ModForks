using GameNetcodeStuff;
using HarmonyLib;
using loaforcsSoundAPI.Core;
using loaforcsSoundAPI.LethalCompany.Conditions.Contexts;

namespace loaforcsSoundAPI.LethalCompany.Patches;

[HarmonyPatch(typeof(PlayerControllerB))]
static class PlayerControllerPatch {
	// v81 fork: explicitly a postfix (it had no patch-type attribute), wrapped so one missing audio source can't break player setup
	[HarmonyPatch(nameof(PlayerControllerB.Start)), HarmonyPostfix, HarmonyWrapSafe]
	static void UpdatePlayerContexts(PlayerControllerB __instance) {
		PlayerContext context = new(__instance);
		foreach (UnityEngine.AudioSource source in new[] { __instance.movementAudio, __instance.statusEffectAudio, __instance.waterBubblesAudio })
			if (source) AudioSourceAdditionalData.GetOrCreate(source).CurrentContext = context;
	}
}