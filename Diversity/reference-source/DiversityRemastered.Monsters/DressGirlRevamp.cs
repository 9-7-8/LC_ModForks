using System.Collections.Generic;
using GameNetcodeStuff;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Monsters;

public class DressGirlRevamp : NetworkBehaviour
{
	public List<AudioClip> audios = new List<AudioClip>();

	public DressGirlAI mainScript = null;

	public float timeElapsed = 0f;

	private void Start()
	{
		AudioClip[] audioClips = DiversityAssets.Instance.randomSoundAudioClipArray[3].audioClips;
		foreach (AudioClip item in audioClips)
		{
			audios.Add(item);
		}
		mainScript = ((Component)this).GetComponent<DressGirlAI>();
	}

	private void Update()
	{
		timeElapsed += Time.deltaTime;
		TryWalkieTalkie(mainScript.hauntingPlayer);
	}

	public void TryWalkieTalkie(PlayerControllerB player)
	{
		if (!(timeElapsed >= Random.Range(45f, 180f) * Configuration.walkieTalkieFrequency.Value))
		{
			return;
		}
		timeElapsed = 0f;
		if ((Object)(object)player == (Object)null)
		{
			return;
		}
		GrabbableObject[] itemSlots = player.ItemSlots;
		GrabbableObject[] array = itemSlots;
		foreach (GrabbableObject val in array)
		{
			if (!((Object)(object)val != (Object)null))
			{
				continue;
			}
			WalkieTalkie component = ((Component)val).gameObject.GetComponent<WalkieTalkie>();
			if (((Object)(object)component) && ((GrabbableObject)component).isBeingUsed)
			{
				AudioClip val2 = audios[Random.Range(0, audios.Count)];
				if (!((Object)(object)val2))
				{
					break;
				}
				component.target.PlayOneShot(val2);
				Diversity.mls.LogDebug((object)"DressGirl Transmiting audio.");
			}
		}
	}

	[ServerRpc(RequireOwnership = false)]
	public void SpawnDiskServerRpc()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			if ((int)base.__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				ServerRpcParams val2 = default(ServerRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(1312020120u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 1312020120u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				SpawnDiskClientRpc();
			}
		}
	}

	[ClientRpc]
	public void SpawnDiskClientRpc()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			if ((int)base.__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				ClientRpcParams val2 = default(ClientRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(1205070267u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 1205070267u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				SpawnDisk();
			}
		}
	}

	public void SpawnDisk()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (NetworkManager.Singleton.IsHost)
		{
			DiversityManager.SpawnDisk("Sub-100", ((Component)this).transform.position);
		}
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
		((NetworkBehaviour)this).__registerRpc(1312020120u, new RpcReceiveHandler(__rpc_handler_1312020120), "SpawnDiskServerRpc");
		((NetworkBehaviour)this).__registerRpc(1205070267u, new RpcReceiveHandler(__rpc_handler_1205070267), "SpawnDiskClientRpc");
		((NetworkBehaviour)this).__initializeRpcs();
	}

	private static void __rpc_handler_1312020120(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((DressGirlRevamp)(object)target).SpawnDiskServerRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1205070267(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((DressGirlRevamp)(object)target).SpawnDiskClientRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	public override string __getTypeName()
	{
		return "DressGirlRevamp";
	}
}
