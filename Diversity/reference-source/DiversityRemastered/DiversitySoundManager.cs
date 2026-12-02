using System.Collections.Generic;
using GameNetcodeStuff;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;
using Object = UnityEngine.Object;
using UnityEngine.Audio;

namespace DiversityRemastered;

public class DiversitySoundManager : NetworkBehaviour
{
	public enum SoundType
	{
		SteamLeak,
		LightOn,
		LightBuzz,
		Ambience,
		Fracture,
		BrokenBone,
		Hurt,
		BrackenScream,
		BrackenSpeech,
		DressGirlSpeech,
		DressGirlVoices,
		HeartBeat,
		DoorSlam,
		WalkerFootStep,
		WatcherScream,
		WatcherScreech,
		WatcherScreamHit,
		VentBanging,
		VentHit,
		GroundSlam,
		Stab,
		BloodSplat,
		HumanScream,
		SpeakerWelcome,
		SpeakerTerminal,
		SpeakerDogs,
		SpeakerShutOff,
		SpeakerEject,
		SpeakerReturn,
		SpeakerDays,
		SpeakerQuota,
		SpeakerQuotaAgain,
		LowEerie,
		Eerie
	}

	public static GameObject oneShot;

	public static AudioSource oneShotAudio;

	public static GameObject oneShotBypass;

	public static AudioSource oneShotAudioBypass;

	public static AudioSource walkerEerie;

	public List<GameObject> current3Daudios = new List<GameObject>();

	public List<GameObject> currentGirlAudios = new List<GameObject>();

	public static DiversitySoundManager Instance { get; private set; }

	private void Awake()
	{
		if ((Object)(object)Instance == (Object)null)
		{
			Instance = this;
			Object.DontDestroyOnLoad((Object)(object)((Component)this).gameObject);
		}
		else
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}

	[ServerRpc(RequireOwnership = false)]
	public void SpeakerTerminalPlayOneShotSyncServerRpc(int random)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			if ((int)base.__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				ServerRpcParams val2 = default(ServerRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(2301919732u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, random);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 2301919732u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				SpeakerTerminalPlayOneShotSyncClientRpc(random);
			}
		}
	}

	[ClientRpc]
	public void SpeakerTerminalPlayOneShotSyncClientRpc(int random)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		if ((int)base.__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
		{
			ClientRpcParams val2 = default(ClientRpcParams);
			FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(1586849932u, val2, (RpcDelivery)0);
			BytePacker.WriteValueBitPacked(val, random);
			((NetworkBehaviour)this).__endSendClientRpc(ref val, 1586849932u, val2, (RpcDelivery)0);
		}
		if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
		{
			base.__rpc_exec_stage = (__RpcExecStage)0;
			if (random != -1)
			{
				StartOfRound.Instance.speakerAudioSource.PlayOneShot(GetRandomAudioClipByTypeAndId(SoundType.SpeakerTerminal, random));
			}
		}
	}

	public static float PlaySoundFloat(SoundType soundType, bool random, float volume, float pan, bool loop, Vector3 position)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		AudioMixerGroup outputAudioMixerGroup = SoundManager.Instance.diageticMixer.FindMatchingGroups("SFX")[0];
		GameObject val = new GameObject("Sound");
		val.transform.position = position;
		AudioSource val2 = val.AddComponent<AudioSource>();
		val2.spatialBlend = 1f;
		val2.playOnAwake = false;
		val2.dopplerLevel = 0f;
		val2.spread = 70f;
		val2.reverbZoneMix = 1f;
		val2.outputAudioMixerGroup = outputAudioMixerGroup;
		val2.loop = loop;
		val2.panStereo = pan;
		if (random)
		{
			val2.clip = GetRandomAudioClipByType(soundType);
		}
		else
		{
			val2.clip = GetAudioClipByType(soundType);
		}
		val2.rolloffMode = (AudioRolloffMode)1;
		if (soundType == SoundType.LightOn)
		{
			val2.maxDistance = 100f;
		}
		else if (soundType == SoundType.SteamLeak || soundType == SoundType.LightBuzz)
		{
			val2.maxDistance = 32f;
		}
		else
		{
			val2.maxDistance = 32f;
		}
		val2.volume = volume;
		val2.Play();
		if (soundType == SoundType.DressGirlSpeech)
		{
			Instance.currentGirlAudios.Add(val);
		}
		else if (!loop)
		{
			Object.Destroy((Object)(object)val, val2.clip.length);
		}
		else
		{
			Instance.current3Daudios.Add(val);
		}
		return val2.clip.length;
	}

	public static AudioSource PlaySound(SoundType soundType, bool random, float volume, float pan, bool loop, Vector3 position, float range = 32f, float audioOffset = 0f, float destroyDelayOffset = 0f)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		AudioMixerGroup outputAudioMixerGroup = SoundManager.Instance.diageticMixer.FindMatchingGroups("SFX")[0];
		GameObject val = new GameObject("Sound");
		val.transform.position = position;
		AudioSource val2 = val.AddComponent<AudioSource>();
		val2.spatialBlend = 1f;
		val2.playOnAwake = false;
		val2.dopplerLevel = 0f;
		val2.spread = 70f;
		val2.reverbZoneMix = 1f;
		val2.outputAudioMixerGroup = outputAudioMixerGroup;
		val2.loop = loop;
		val2.panStereo = pan;
		if (random)
		{
			val2.clip = GetRandomAudioClipByType(soundType);
		}
		else
		{
			val2.clip = GetAudioClipByType(soundType);
		}
		val2.rolloffMode = (AudioRolloffMode)1;
		if (soundType == SoundType.LightOn)
		{
			val2.maxDistance = 100f;
		}
		else if (soundType == SoundType.SteamLeak || soundType == SoundType.LightBuzz)
		{
			val2.maxDistance = 32f;
		}
		else
		{
			val2.maxDistance = range;
		}
		val2.volume = volume;
		val2.time = audioOffset;
		val2.Play();
		if (soundType == SoundType.DressGirlSpeech)
		{
			Instance.currentGirlAudios.Add(val);
		}
		else if (!loop)
		{
			float num = val2.clip.length - audioOffset + destroyDelayOffset;
			Diversity.mls.LogDebug((object)$"Audio destroy time: {num}");
			Object.Destroy((Object)(object)val, num);
		}
		else
		{
			Instance.current3Daudios.Add(val);
		}
		return val2;
	}

	public static AudioSource PlaySound(SoundType soundType, bool random, float volume, float pan, bool loop, Vector3 position, Transform parent, float range = 32f, float audioOffset = 0f, float destroyDelayOffset = 0f)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		AudioMixerGroup outputAudioMixerGroup = SoundManager.Instance.diageticMixer.FindMatchingGroups("SFX")[0];
		GameObject val = new GameObject("Sound");
		val.transform.position = position;
		AudioSource val2 = val.AddComponent<AudioSource>();
		val2.spatialBlend = 1f;
		val2.playOnAwake = false;
		val2.dopplerLevel = 0f;
		val2.spread = 70f;
		val2.reverbZoneMix = 1f;
		val2.outputAudioMixerGroup = outputAudioMixerGroup;
		val2.loop = loop;
		val2.panStereo = pan;
		if (random)
		{
			val2.clip = GetRandomAudioClipByType(soundType);
		}
		else
		{
			val2.clip = GetAudioClipByType(soundType);
		}
		val2.rolloffMode = (AudioRolloffMode)1;
		if (soundType == SoundType.LightOn)
		{
			val2.maxDistance = 100f;
		}
		else if (soundType == SoundType.SteamLeak || soundType == SoundType.LightBuzz)
		{
			val2.maxDistance = 32f;
		}
		else
		{
			val2.maxDistance = range;
		}
		val2.volume = volume;
		val2.time = audioOffset;
		val2.Play();
		if (soundType == SoundType.DressGirlSpeech)
		{
			Instance.currentGirlAudios.Add(val);
		}
		else if (!loop)
		{
			float num = val2.clip.length - audioOffset + destroyDelayOffset;
			Diversity.mls.LogDebug((object)$"Audio destroy time: {num}");
			Object.Destroy((Object)(object)val, num);
		}
		else
		{
			Instance.current3Daudios.Add(val);
		}
		val.transform.SetParent(parent, true);
		return val2;
	}

	public static AudioSource PlaySound(SoundType soundType, bool random, float volume, float pan)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		AudioMixerGroup outputAudioMixerGroup = SoundManager.Instance.diageticMixer.FindMatchingGroups("SFX")[0];
		if ((Object)(object)oneShot == (Object)null)
		{
			oneShot = new GameObject("OneShotSound");
			oneShotAudio = oneShot.AddComponent<AudioSource>();
		}
		oneShotAudio.outputAudioMixerGroup = outputAudioMixerGroup;
		oneShotAudio.panStereo = pan;
		if (random)
		{
			oneShotAudio.PlayOneShot(GetRandomAudioClipByType(soundType), volume);
		}
		else
		{
			oneShotAudio.PlayOneShot(GetAudioClipByType(soundType), volume);
		}
		return oneShotAudio;
	}

	public static void DeleteAudio(GameObject audio)
	{
		Object.Destroy((Object)(object)audio);
	}

	public static void PlaySoundBypass(SoundType soundType, bool random, float volume, float pan, bool loop, Vector3 position, float spatialBlend = 1f)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject("Sound");
		val.transform.position = position;
		AudioSource val2 = val.AddComponent<AudioSource>();
		val2.spatialBlend = spatialBlend;
		val2.playOnAwake = false;
		val2.dopplerLevel = 0f;
		val2.spread = 70f;
		val2.reverbZoneMix = 1f;
		val2.bypassListenerEffects = true;
		val2.loop = loop;
		val2.panStereo = pan;
		if (random)
		{
			val2.clip = GetRandomAudioClipByType(soundType);
		}
		else
		{
			val2.clip = GetAudioClipByType(soundType);
		}
		val2.rolloffMode = (AudioRolloffMode)1;
		if (soundType == SoundType.LightOn)
		{
			val2.maxDistance = 100f;
		}
		else if (soundType == SoundType.SteamLeak || soundType == SoundType.LightBuzz)
		{
			val2.maxDistance = 32f;
		}
		else
		{
			val2.maxDistance = 32f;
		}
		val2.volume = volume;
		val2.Play();
		switch (soundType)
		{
		case SoundType.DressGirlSpeech:
			Instance.currentGirlAudios.Add(val);
			break;
		default:
			if (soundType != SoundType.LowEerie)
			{
				if (!loop)
				{
					Object.Destroy((Object)(object)val, val2.clip.length);
				}
				else
				{
					Instance.current3Daudios.Add(val);
				}
				break;
			}
			goto case SoundType.Eerie;
		case SoundType.Eerie:
			walkerEerie = val2;
			break;
		}
	}

	public static void PlaySoundBypass(SoundType soundType, bool random, float volume = 1f, float pan = 1f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if ((Object)(object)oneShotBypass == (Object)null)
		{
			oneShotBypass = new GameObject("OneShotSound");
			oneShotAudioBypass = oneShotBypass.AddComponent<AudioSource>();
			oneShotAudioBypass.bypassListenerEffects = true;
		}
		oneShotAudioBypass.panStereo = pan;
		if (random)
		{
			oneShotAudioBypass.PlayOneShot(GetRandomAudioClipByType(soundType), volume);
		}
		else
		{
			oneShotAudioBypass.PlayOneShot(GetAudioClipByType(soundType), volume);
		}
	}

	public static void StopSound(AudioSource audioSource)
	{
		if ((Object)(object)audioSource != (Object)null)
		{
			audioSource.Stop();
		}
	}

	public static void StopSound()
	{
		if ((Object)(object)oneShot != (Object)null)
		{
			oneShotAudio.Stop();
		}
	}

	public static void StopSoundBypass()
	{
		if ((Object)(object)oneShot != (Object)null)
		{
			oneShotAudioBypass.Stop();
		}
	}

	public static Vector3 CheckPosition(PlayerControllerB player)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (((Object)(object)player))
		{
			if (!player.isPlayerDead)
			{
				return ((Component)player.gameplayCamera).transform.position;
			}
			return player.spectateCameraPivot.position;
		}
		return Vector3.zero;
	}

	public static AudioClip GetAudioClipByType(SoundType soundType)
	{
		Diversity.mls.LogInfo((object)DiversityAssets.Instance.soundAudioClipArray);
		DiversityAssets.SoundAudioClip[] soundAudioClipArray = DiversityAssets.Instance.soundAudioClipArray;
		foreach (DiversityAssets.SoundAudioClip soundAudioClip in soundAudioClipArray)
		{
			if (soundAudioClip.soundType == soundType)
			{
				return soundAudioClip.audioClip;
			}
		}
		Diversity.mls.LogError((object)("No audio of type:" + soundType));
		return null;
	}

	public static AudioClip GetRandomAudioClipByType(SoundType soundType)
	{
		DiversityAssets.RandomSoundAudioClip[] randomSoundAudioClipArray = DiversityAssets.Instance.randomSoundAudioClipArray;
		foreach (DiversityAssets.RandomSoundAudioClip randomSoundAudioClip in randomSoundAudioClipArray)
		{
			if (randomSoundAudioClip.soundType == soundType)
			{
				return randomSoundAudioClip.audioClips[Random.Range(0, randomSoundAudioClip.audioClips.Length)];
			}
		}
		Diversity.mls.LogError((object)("No audio of type:" + soundType));
		return null;
	}

	public static int GetRandomAudioClipIdByType(SoundType soundType)
	{
		DiversityAssets.RandomSoundAudioClip[] randomSoundAudioClipArray = DiversityAssets.Instance.randomSoundAudioClipArray;
		foreach (DiversityAssets.RandomSoundAudioClip randomSoundAudioClip in randomSoundAudioClipArray)
		{
			if (randomSoundAudioClip.soundType == soundType)
			{
				return Random.Range(0, randomSoundAudioClip.audioClips.Length);
			}
		}
		Diversity.mls.LogError((object)("No audio of type:" + soundType));
		return -1;
	}

	public static AudioClip GetRandomAudioClipByTypeAndId(SoundType soundType, int id)
	{
		DiversityAssets.RandomSoundAudioClip[] randomSoundAudioClipArray = DiversityAssets.Instance.randomSoundAudioClipArray;
		foreach (DiversityAssets.RandomSoundAudioClip randomSoundAudioClip in randomSoundAudioClipArray)
		{
			if (randomSoundAudioClip.soundType == soundType)
			{
				return randomSoundAudioClip.audioClips[id];
			}
		}
		Diversity.mls.LogError((object)("No audio of type:" + soundType));
		return null;
	}

	public override void __initializeVariables()
	{
		((NetworkBehaviour)this).__initializeVariables();
	}

	public override void __initializeRpcs()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		((NetworkBehaviour)this).__registerRpc(2301919732u, new RpcReceiveHandler(__rpc_handler_2301919732), "SpeakerTerminalPlayOneShotSyncServerRpc");
		((NetworkBehaviour)this).__registerRpc(1586849932u, new RpcReceiveHandler(__rpc_handler_1586849932), "SpeakerTerminalPlayOneShotSyncClientRpc");
		((NetworkBehaviour)this).__initializeRpcs();
	}

	private static void __rpc_handler_2301919732(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			int random = default(int);
			ByteUnpacker.ReadValueBitPacked(reader, out random);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((DiversitySoundManager)(object)target).SpeakerTerminalPlayOneShotSyncServerRpc(random);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1586849932(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			int random = default(int);
			ByteUnpacker.ReadValueBitPacked(reader, out random);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((DiversitySoundManager)(object)target).SpeakerTerminalPlayOneShotSyncClientRpc(random);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	public override string __getTypeName()
	{
		return "DiversitySoundManager";
	}
}
