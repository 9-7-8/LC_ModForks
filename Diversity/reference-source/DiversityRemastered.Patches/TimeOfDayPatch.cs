using HarmonyLib;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(TimeOfDay))]
internal class TimeOfDayPatch
{
	private static bool firstQuota = true;

	[HarmonyPatch(typeof(TimeOfDay), "SyncNewProfitQuotaClientRpc")]
	[HarmonyPostfix]
	private static void SyncNewProfitQuotaClientRpc()
	{
		if (!Configuration.speaker.Value)
		{
			return;
		}
		if (firstQuota)
		{
			firstQuota = false;
			if (!StartOfRound.Instance.speakerAudioSource.isPlaying)
			{
				StartOfRound.Instance.speakerAudioSource.PlayOneShot(DiversitySoundManager.GetRandomAudioClipByType(DiversitySoundManager.SoundType.SpeakerQuota));
			}
		}
		else if (!StartOfRound.Instance.speakerAudioSource.isPlaying)
		{
			StartOfRound.Instance.speakerAudioSource.PlayOneShot(DiversitySoundManager.GetRandomAudioClipByType(DiversitySoundManager.SoundType.SpeakerQuotaAgain));
		}
	}
}
