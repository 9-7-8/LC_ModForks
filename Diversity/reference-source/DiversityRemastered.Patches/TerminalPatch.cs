using HarmonyLib;
using UnityEngine;
using Random = UnityEngine.Random;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(Terminal))]
internal class TerminalPatch
{
	[HarmonyPatch(typeof(Terminal), "ParsePlayerSentence")]
	[HarmonyPostfix]
	private static void ParsePlayerSentence(ref TerminalNode __result)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (((Object)(object)__result) && !((Object)(object)__result == (Object)null) && __result.displayText != null && __result.displayText.ToLower().Contains("there was no action supplied with the word") && Random.value <= 0.2f && !StartOfRound.Instance.speakerAudioSource.isPlaying && !DiversityManager.speakerDisabled && Configuration.speaker.Value)
		{
			DiversitySoundManager.Instance.SpeakerTerminalPlayOneShotSyncServerRpc(DiversitySoundManager.GetRandomAudioClipIdByType(DiversitySoundManager.SoundType.SpeakerTerminal));
			RoundManager.Instance.PlayAudibleNoise(((Component)StartOfRound.Instance.speakerAudioSource).transform.position, 40f, 0.9f, 0, StartOfRound.Instance.hangarDoorsClosed, 0);
		}
	}
}
