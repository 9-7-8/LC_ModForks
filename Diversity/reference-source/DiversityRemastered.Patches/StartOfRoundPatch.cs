using System.Collections.Generic;
using System.Linq;
using DiversityRemastered.Items;
using DiversityRemastered.Misc;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(StartOfRound))]
internal class StartOfRoundPatch
{
	private static float interval;

	[HarmonyPatch(typeof(StartOfRound), "Awake")]
	[HarmonyPrefix]
	private static void AwakePre(StartOfRound __instance)
	{
		if ((Object)(object)StartOfRoundRevamp.Instance == (Object)null)
		{
			((Component)__instance).gameObject.AddComponent<StartOfRoundRevamp>();
			Diversity.mls.LogDebug((object)("Added StartOfRoundRevamp to: " + ((Object)((Component)__instance).gameObject).name));
		}
		((Component)__instance).gameObject.AddComponent<DiversityAIManager>();
		Diversity.mls.LogDebug((object)"Added DiversityAIManager!");
		DiversitySoundManager component = ((Component)__instance).gameObject.GetComponent<DiversitySoundManager>();
		DiversityAssets diversityAssets = ((Component)__instance).gameObject.AddComponent<DiversityAssets>();
		if (!((Object)(object)component))
		{
			component = ((Component)__instance).gameObject.AddComponent<DiversitySoundManager>();
		}
		if (!((Object)(object)diversityAssets))
		{
			diversityAssets = ((Component)__instance).gameObject.AddComponent<DiversityAssets>();
		}
		diversityAssets.soundAudioClipArray = new DiversityAssets.SoundAudioClip[4];
		diversityAssets.randomSoundAudioClipArray = new DiversityAssets.RandomSoundAudioClip[26];
		DiversityAssets.SoundAudioClip soundAudioClip = new DiversityAssets.SoundAudioClip();
		soundAudioClip.soundType = DiversitySoundManager.SoundType.SteamLeak;
		soundAudioClip.audioClip = ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/bracken/rooms/audio/steam.ogg");
		DiversityAssets.SoundAudioClip soundAudioClip2 = new DiversityAssets.SoundAudioClip();
		soundAudioClip2.soundType = DiversitySoundManager.SoundType.LightOn;
		soundAudioClip2.audioClip = ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/bracken/rooms/audio/lighton.ogg");
		DiversityAssets.SoundAudioClip soundAudioClip3 = new DiversityAssets.SoundAudioClip();
		soundAudioClip3.soundType = DiversitySoundManager.SoundType.LightBuzz;
		soundAudioClip3.audioClip = ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/bracken/rooms/audio/lightbuzz.ogg");
		DiversityAssets.SoundAudioClip soundAudioClip4 = new DiversityAssets.SoundAudioClip();
		soundAudioClip4.soundType = DiversitySoundManager.SoundType.HeartBeat;
		soundAudioClip4.audioClip = ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/player/audio/heartbeat.ogg");
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips = (AudioClip[])(object)new AudioClip[1] { ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/bracken/ambience.ogg") };
		randomSoundAudioClip.soundType = DiversitySoundManager.SoundType.Ambience;
		randomSoundAudioClip.audioClips = audioClips;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip2 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips2 = (AudioClip[])(object)new AudioClip[1] { ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/bracken/brakenScream.mp3") };
		randomSoundAudioClip2.soundType = DiversitySoundManager.SoundType.BrackenScream;
		randomSoundAudioClip2.audioClips = audioClips2;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip3 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips3 = (AudioClip[])(object)new AudioClip[1] { ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/bracken/you're next.mp3") };
		randomSoundAudioClip3.soundType = DiversitySoundManager.SoundType.BrackenSpeech;
		randomSoundAudioClip3.audioClips = audioClips3;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip4 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips4 = (AudioClip[])(object)new AudioClip[17]
		{
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/girl/voice/voice_Insert 1.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/girl/voice/voice_Insert 2.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/girl/voice/voice_Insert 3.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/girl/voice/voice_Insert 4.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/girl/voice/voice_Insert 5.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/girl/voice/voice_Insert 6.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/girl/voice/voice_Insert 7.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/girl/voice/voice_Insert 8.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/girl/voice/voice_Insert 9.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/girl/voice/voice_Insert 10.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/girl/voice/voice_Insert 11.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/girl/voice/voice_Insert 12.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/girl/voice/voice_Insert 14.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/girl/voice/voice_Insert 15.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/girl/voice/voice_Insert 16.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/girl/voice/voice_Insert 17.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/girl/voice/voice_Insert 18.wav")
		};
		randomSoundAudioClip4.soundType = DiversitySoundManager.SoundType.DressGirlSpeech;
		randomSoundAudioClip4.audioClips = audioClips4;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip5 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips5 = (AudioClip[])(object)new AudioClip[4]
		{
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/walker/audios/footsteps/step1.ogg"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/walker/audios/footsteps/step2.ogg"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/walker/audios/footsteps/step3.ogg"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/walker/audios/footsteps/step4.ogg")
		};
		randomSoundAudioClip5.soundType = DiversitySoundManager.SoundType.WalkerFootStep;
		randomSoundAudioClip5.audioClips = audioClips5;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip6 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips6 = (AudioClip[])(object)new AudioClip[2]
		{
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/walker/audios/DoorBash/DoorSlam1.ogg"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/walker/audios/DoorBash/DoorSlam2.ogg")
		};
		randomSoundAudioClip6.soundType = DiversitySoundManager.SoundType.DoorSlam;
		randomSoundAudioClip6.audioClips = audioClips6;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip7 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips7 = (AudioClip[])(object)new AudioClip[2]
		{
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Speaker/Welcome_1.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Speaker/Welcome_2.wav")
		};
		randomSoundAudioClip7.soundType = DiversitySoundManager.SoundType.SpeakerWelcome;
		randomSoundAudioClip7.audioClips = audioClips7;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip8 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips8 = (AudioClip[])(object)new AudioClip[3]
		{
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Speaker/Terminal_Error_With_Laugh.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Speaker/Terminal_Error_No_Laugh.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Speaker/Terminal_Error_2.wav")
		};
		randomSoundAudioClip8.soundType = DiversitySoundManager.SoundType.SpeakerTerminal;
		randomSoundAudioClip8.audioClips = audioClips8;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip9 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips9 = (AudioClip[])(object)new AudioClip[1] { ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Speaker/Dog_Spawn_Or_When_Close_to_Ship.wav") };
		randomSoundAudioClip9.soundType = DiversitySoundManager.SoundType.SpeakerDogs;
		randomSoundAudioClip9.audioClips = audioClips9;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip10 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips10 = (AudioClip[])(object)new AudioClip[2]
		{
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Speaker/Attempt_To_Shut_Off_Speaker.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Speaker/Turning_Off_Speaker_2.wav")
		};
		randomSoundAudioClip10.soundType = DiversitySoundManager.SoundType.SpeakerShutOff;
		randomSoundAudioClip10.audioClips = audioClips10;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip11 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips11 = (AudioClip[])(object)new AudioClip[2]
		{
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Speaker/Eject_1.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Speaker/Eject_2.wav")
		};
		randomSoundAudioClip11.soundType = DiversitySoundManager.SoundType.SpeakerEject;
		randomSoundAudioClip11.audioClips = audioClips11;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip12 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips12 = (AudioClip[])(object)new AudioClip[2]
		{
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Speaker/Loading_Back_In_After_An_Eject.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Speaker/Return_From_Eject_2.wav")
		};
		randomSoundAudioClip12.soundType = DiversitySoundManager.SoundType.SpeakerReturn;
		randomSoundAudioClip12.audioClips = audioClips12;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip13 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips13 = (AudioClip[])(object)new AudioClip[2]
		{
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Speaker/0_Days_Left.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Speaker/0_Days_Left_2.wav")
		};
		randomSoundAudioClip13.soundType = DiversitySoundManager.SoundType.SpeakerDays;
		randomSoundAudioClip13.audioClips = audioClips13;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip14 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips14 = (AudioClip[])(object)new AudioClip[2]
		{
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Speaker/Reaching_Quota.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Speaker/Reaching_Quota_2.wav")
		};
		randomSoundAudioClip14.soundType = DiversitySoundManager.SoundType.SpeakerQuota;
		randomSoundAudioClip14.audioClips = audioClips14;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip15 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips15 = (AudioClip[])(object)new AudioClip[2]
		{
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Speaker/Reaching_Quota_Again.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Speaker/Reaching_Quota_Again_2.wav")
		};
		randomSoundAudioClip15.soundType = DiversitySoundManager.SoundType.SpeakerQuotaAgain;
		randomSoundAudioClip15.audioClips = audioClips15;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip16 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips16 = (AudioClip[])(object)new AudioClip[1] { ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/WatcherScream.wav") };
		randomSoundAudioClip16.soundType = DiversitySoundManager.SoundType.WatcherScream;
		randomSoundAudioClip16.audioClips = audioClips16;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip17 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips17 = (AudioClip[])(object)new AudioClip[1] { ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/WatcehrScreech.wav") };
		randomSoundAudioClip17.soundType = DiversitySoundManager.SoundType.WatcherScreech;
		randomSoundAudioClip17.audioClips = audioClips17;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip18 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips18 = (AudioClip[])(object)new AudioClip[3]
		{
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/get_hurt_1.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/get_hurt_2.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/get_hurt_3.wav")
		};
		randomSoundAudioClip18.soundType = DiversitySoundManager.SoundType.WatcherScreamHit;
		randomSoundAudioClip18.audioClips = audioClips18;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip19 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips19 = (AudioClip[])(object)new AudioClip[3]
		{
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/scream1.ogg"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/scream2.ogg"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/scream3.ogg")
		};
		randomSoundAudioClip19.soundType = DiversitySoundManager.SoundType.HumanScream;
		randomSoundAudioClip19.audioClips = audioClips19;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip20 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips20 = (AudioClip[])(object)new AudioClip[2]
		{
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/banging1.wav"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/banging2.wav")
		};
		randomSoundAudioClip20.soundType = DiversitySoundManager.SoundType.VentBanging;
		randomSoundAudioClip20.audioClips = audioClips20;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip21 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips21 = (AudioClip[])(object)new AudioClip[3]
		{
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/blood splat1.ogg"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/blood splat2.ogg"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/blood splat3.ogg")
		};
		randomSoundAudioClip21.soundType = DiversitySoundManager.SoundType.BloodSplat;
		randomSoundAudioClip21.audioClips = audioClips21;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip22 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips22 = (AudioClip[])(object)new AudioClip[3]
		{
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/slam1.ogg"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/slam2.ogg"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/slam3.ogg")
		};
		randomSoundAudioClip22.soundType = DiversitySoundManager.SoundType.GroundSlam;
		randomSoundAudioClip22.audioClips = audioClips22;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip23 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips23 = (AudioClip[])(object)new AudioClip[1] { ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/stab.ogg") };
		randomSoundAudioClip23.soundType = DiversitySoundManager.SoundType.Stab;
		randomSoundAudioClip23.audioClips = audioClips23;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip24 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips24 = (AudioClip[])(object)new AudioClip[3]
		{
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/vent.ogg"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/vent2.ogg"),
			ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Watcher/Audios/vent3.ogg")
		};
		randomSoundAudioClip24.soundType = DiversitySoundManager.SoundType.VentHit;
		randomSoundAudioClip24.audioClips = audioClips24;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip25 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips25 = (AudioClip[])(object)new AudioClip[4]
		{
			ContentLoader.extraAssets.LoadAsset<AudioClip>("Assets/custom/diversity/extras/audios/low_eerie1.ogg"),
			ContentLoader.extraAssets.LoadAsset<AudioClip>("Assets/custom/diversity/extras/audios/low_eerie2.ogg"),
			ContentLoader.extraAssets.LoadAsset<AudioClip>("Assets/custom/diversity/extras/audios/low_eerie3.ogg"),
			ContentLoader.extraAssets.LoadAsset<AudioClip>("Assets/custom/diversity/extras/audios/low_eerie4.ogg")
		};
		randomSoundAudioClip25.soundType = DiversitySoundManager.SoundType.LowEerie;
		randomSoundAudioClip25.audioClips = audioClips25;
		DiversityAssets.RandomSoundAudioClip randomSoundAudioClip26 = new DiversityAssets.RandomSoundAudioClip();
		AudioClip[] audioClips26 = (AudioClip[])(object)new AudioClip[4]
		{
			ContentLoader.extraAssets.LoadAsset<AudioClip>("Assets/custom/diversity/extras/audios/eerie1.ogg"),
			ContentLoader.extraAssets.LoadAsset<AudioClip>("Assets/custom/diversity/extras/audios/eerie2.ogg"),
			ContentLoader.extraAssets.LoadAsset<AudioClip>("Assets/custom/diversity/extras/audios/eerie3.ogg"),
			ContentLoader.extraAssets.LoadAsset<AudioClip>("Assets/custom/diversity/extras/audios/eerie4.ogg")
		};
		randomSoundAudioClip26.soundType = DiversitySoundManager.SoundType.Eerie;
		randomSoundAudioClip26.audioClips = audioClips26;
		diversityAssets.soundAudioClipArray[0] = soundAudioClip;
		diversityAssets.soundAudioClipArray[1] = soundAudioClip2;
		diversityAssets.soundAudioClipArray[2] = soundAudioClip3;
		diversityAssets.soundAudioClipArray[3] = soundAudioClip4;
		diversityAssets.randomSoundAudioClipArray[0] = randomSoundAudioClip;
		diversityAssets.randomSoundAudioClipArray[1] = randomSoundAudioClip2;
		diversityAssets.randomSoundAudioClipArray[2] = randomSoundAudioClip3;
		diversityAssets.randomSoundAudioClipArray[3] = randomSoundAudioClip4;
		diversityAssets.randomSoundAudioClipArray[4] = randomSoundAudioClip6;
		diversityAssets.randomSoundAudioClipArray[5] = randomSoundAudioClip5;
		diversityAssets.randomSoundAudioClipArray[6] = randomSoundAudioClip7;
		diversityAssets.randomSoundAudioClipArray[7] = randomSoundAudioClip8;
		diversityAssets.randomSoundAudioClipArray[8] = randomSoundAudioClip9;
		diversityAssets.randomSoundAudioClipArray[9] = randomSoundAudioClip10;
		diversityAssets.randomSoundAudioClipArray[10] = randomSoundAudioClip11;
		diversityAssets.randomSoundAudioClipArray[11] = randomSoundAudioClip12;
		diversityAssets.randomSoundAudioClipArray[12] = randomSoundAudioClip13;
		diversityAssets.randomSoundAudioClipArray[13] = randomSoundAudioClip14;
		diversityAssets.randomSoundAudioClipArray[14] = randomSoundAudioClip15;
		diversityAssets.randomSoundAudioClipArray[15] = randomSoundAudioClip16;
		diversityAssets.randomSoundAudioClipArray[16] = randomSoundAudioClip18;
		diversityAssets.randomSoundAudioClipArray[17] = randomSoundAudioClip19;
		diversityAssets.randomSoundAudioClipArray[18] = randomSoundAudioClip17;
		diversityAssets.randomSoundAudioClipArray[19] = randomSoundAudioClip21;
		diversityAssets.randomSoundAudioClipArray[20] = randomSoundAudioClip22;
		diversityAssets.randomSoundAudioClipArray[21] = randomSoundAudioClip23;
		diversityAssets.randomSoundAudioClipArray[22] = randomSoundAudioClip20;
		diversityAssets.randomSoundAudioClipArray[23] = randomSoundAudioClip24;
		diversityAssets.randomSoundAudioClipArray[24] = randomSoundAudioClip25;
		diversityAssets.randomSoundAudioClipArray[25] = randomSoundAudioClip26;
	}

	[HarmonyPatch(typeof(StartOfRound), "Awake")]
	[HarmonyPostfix]
	private static void AwakePost(StartOfRound __instance)
	{
		Unlockables.ApplyUnlockables();
	}

	[HarmonyPatch(typeof(StartOfRound), "Start")]
	[HarmonyPrefix]
	private static void Start(StartOfRound __instance)
	{
		DiversityManager.SetupGame();
	}

	[HarmonyPatch(typeof(StartOfRound), "Start")]
	[HarmonyPostfix]
	private static void StartPostFix(StartOfRound __instance)
	{
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		Diversity.mls.LogDebug((object)("Am I the host? : " + NetworkManager.Singleton.IsHost));
		if (!NetworkManager.Singleton.IsHost)
		{
			return;
		}
		foreach (UnlockableItem item in Unlockables.RegisteredItems)
		{
			Diversity.mls.LogDebug((object)("Does " + item.unlockableName + " have a NetObj? : " + (object)item.prefabObject.GetComponentInChildren<NetworkObject>() != null));
			Diversity.mls.LogDebug((object)("Is " + item.unlockableName + " already spawned? : " + Object.FindObjectsOfType<PlaceableShipObject>().Any((PlaceableShipObject x) => x.unlockableID == StartOfRound.Instance.unlockablesList.unlockables.FindIndex((UnlockableItem val2) => val2.unlockableName == item.unlockableName))));
			if (((Object)(object)item.prefabObject.GetComponentInChildren<NetworkObject>()) && !Object.FindObjectsOfType<PlaceableShipObject>().Any((PlaceableShipObject x) => x.unlockableID == StartOfRound.Instance.unlockablesList.unlockables.FindIndex((UnlockableItem val2) => val2.unlockableName == item.unlockableName)))
			{
				Diversity.mls.LogDebug((object)("Trying to spawn " + item.unlockableName + "."));
				GameObject val = Object.Instantiate<GameObject>(item.prefabObject, ((Component)StartOfRound.Instance.shipAnimator).gameObject.transform);
				NetworkObject componentInChildren = val.GetComponentInChildren<NetworkObject>();
				AutoParentToShip componentInChildren2 = val.GetComponentInChildren<AutoParentToShip>();
				string unlockableName = item.unlockableName;
				string text = unlockableName;
				if (text == "Floppy Reader")
				{
					componentInChildren2.positionOffset = new Vector3(-1.27f, -0.032f, -5f);
					componentInChildren2.rotationOffset = new Vector3(0f, 180f, 0f);
				}
				if (NetworkManager.Singleton.IsHost)
				{
					componentInChildren.Spawn(false);
					__instance.SpawnedShipUnlockables.Add(val.GetComponentInChildren<PlaceableShipObject>().unlockableID, val);
				}
				Diversity.mls.LogDebug((object)(item.unlockableName + " has been spawned!"));
				Diversity.mls.LogDebug((object)(item.unlockableName + " main mesh state : " + ((Renderer)((Component)val.GetComponentInChildren<PlaceableShipObject>().mainMesh).GetComponent<MeshRenderer>()).enabled));
			}
			else
			{
				Diversity.mls.LogDebug((object)(item.unlockableName + " already been spawned!"));
			}
		}
	}

	[HarmonyPatch(typeof(StartOfRound), "ResetShipFurniture")]
	[HarmonyPostfix]
	private static void ResetShipFurniture(StartOfRound __instance)
	{
		DiversityManager.ResetUnlockables();
	}

	[HarmonyPatch(typeof(StartOfRound), "ResetShip")]
	[HarmonyPrefix]
	private static void ResetShip(StartOfRound __instance)
	{
		if (Configuration.speaker.Value)
		{
			Random.InitState(__instance.randomMapSeed);
			__instance.shipIntroSpeechSFX = DiversitySoundManager.GetRandomAudioClipByType(DiversitySoundManager.SoundType.SpeakerReturn);
			Random.InitState(__instance.randomMapSeed);
			__instance.zeroDaysLeftAlertSFX = DiversitySoundManager.GetRandomAudioClipByType(DiversitySoundManager.SoundType.SpeakerDays);
			Random.InitState(__instance.randomMapSeed);
			__instance.firedVoiceSFX = DiversitySoundManager.GetRandomAudioClipByType(DiversitySoundManager.SoundType.SpeakerEject);
		}
	}

	[HarmonyPatch(typeof(StartOfRound), "ResetShip")]
	[HarmonyPostfix]
	private static void ResetShipPost(StartOfRound __instance)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (!NetworkManager.Singleton.IsHost)
		{
			return;
		}
		FloppyDisk[] array = Object.FindObjectsOfType<FloppyDisk>();
		foreach (FloppyDisk floppyDisk in array)
		{
			NetworkObject component = ((Component)floppyDisk).gameObject.GetComponent<NetworkObject>();
			if (((Object)(object)component))
			{
				if (component.IsSpawned)
				{
					component.Despawn(true);
				}
				else
				{
					Object.Destroy((Object)(object)((Component)floppyDisk).gameObject);
				}
				Diversity.mls.LogDebug((object)("Destroying: " + ((Object)((Component)floppyDisk).gameObject).name));
			}
		}
		DiversityManager.SpawnDisk("Never Stopping", new Vector3(8.4f, 1.162f, -5.35f), insideShip: true, localPos: true, forceSpawn: true);
	}

	[HarmonyPatch(typeof(StartOfRound), "Update")]
	[HarmonyPrefix]
	private static void Update(StartOfRound __instance)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		interval += Time.deltaTime;
		if (!(interval >= 1f) || DiversityManager.dogsLinePLayed || (Object)(object)__instance.shipAnimator == (Object)null)
		{
			return;
		}
		Vector3 position = ((Component)__instance.shipAnimator).gameObject.transform.position;
		foreach (MouthDogAI item in DiversityManager.currentDogs.ToList())
		{
			if (!((Object)(object)item) || (Object)(object)item == (Object)null)
			{
				break;
			}
			float num = Vector3.Distance(position, ((Component)item).transform.position);
			if (num <= 35f && !StartOfRound.Instance.speakerAudioSource.isPlaying && Configuration.speaker.Value)
			{
				Random.InitState(__instance.randomMapSeed);
				StartOfRound.Instance.speakerAudioSource.PlayOneShot(DiversitySoundManager.GetRandomAudioClipByType(DiversitySoundManager.SoundType.SpeakerDogs));
				RoundManager.Instance.PlayAudibleNoise(((Component)StartOfRound.Instance.speakerAudioSource).transform.position, 40f, 0.9f, 0, StartOfRound.Instance.hangarDoorsClosed, 0);
				DiversityManager.dogsLinePLayed = true;
			}
		}
	}

	[HarmonyPatch(typeof(StartOfRound), "EndOfGame")]
	[HarmonyPostfix]
	private static void EndOfGame(StartOfRound __instance)
	{
		DiversityManager.ResetRound();
	}

	[HarmonyPatch(typeof(StartOfRound), "DisableShipSpeakerLocalClient")]
	[HarmonyPostfix]
	private static void DisableShipSpeakerLocalClient(StartOfRound __instance)
	{
		DiversityManager.DisableSpeaker(__instance.speakerAudioSource);
	}

	[HarmonyPatch(typeof(QuickMenuManager), "Debug_SetEnemyDropdownOptions")]
	[HarmonyPrefix]
	private static void Debug_SetEnemyDropdownOptions(QuickMenuManager __instance)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		EnemyType walker = ContentLoader.MainAssets.LoadAsset<EnemyType>("Assets/custom/diversity/walker/WalkerType.asset");
		SelectableLevel testAllEnemiesLevel = __instance.testAllEnemiesLevel;
		SpawnableEnemyWithRarity val = testAllEnemiesLevel.Enemies.FirstOrDefault();
		if (val == null)
		{
			Diversity.mls.LogError((object)"Failed to get first enemy for debug list!");
			return;
		}
		List<SpawnableEnemyWithRarity> enemies = testAllEnemiesLevel.Enemies;
		if (enemies.All((SpawnableEnemyWithRarity x) => (Object)(object)x.enemyType != (Object)(object)walker))
		{
			enemies.Add(new SpawnableEnemyWithRarity(walker, val.rarity));
			Diversity.mls.LogDebug((object)("Added " + walker.enemyName + " to debug list"));
		}
	}
}
