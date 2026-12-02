using System.Collections;
using System.Linq;
using DiversityRemastered.Player;
using GameNetcodeStuff;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;
using Object = UnityEngine.Object;
using UnityEngine.Events;

namespace DiversityRemastered.Monsters;

public class BrakenRevamp : NetworkBehaviour
{
	public int angerLevel = 0;

	public bool kidnapped = false;

	private bool isAngered = false;

	public float interval = 0f;

	public FlowermanAI braken;

	private void Start()
	{
		braken = ((Component)this).gameObject.GetComponent<FlowermanAI>();
	}

	public void CheckLights()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		foreach (Animator item in DiversityManager.brackenLights.ToList())
		{
			if ((Object)(object)item == (Object)null)
			{
				break;
			}
			float num = Vector3.Distance(((Component)item).transform.position, ((Component)this).transform.position);
			bool flag = false;
			foreach (Animator item2 in DiversityManager.affectedLights.ToList())
			{
				if ((Object)(object)item2 == (Object)null)
				{
					return;
				}
				if ((Object)(object)item2 == (Object)(object)item)
				{
					flag = true;
				}
			}
			if (num <= Configuration.brakenRange.Value && !flag && item.GetBool("on"))
			{
				DiversityManager.affectedLights.Add(item);
				((MonoBehaviour)this).StartCoroutine(FlickerLight(item));
			}
		}
	}

	public void CheckRadars()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		foreach (RadarBoosterItem item in DiversityManager.radarBoosters.ToList())
		{
			float num = Vector3.Distance(((Component)item).transform.position, ((Component)this).transform.position);
			if (num <= Configuration.brakenRange.Value && item.radarEnabled)
			{
				item.EnableRadarBooster(false);
			}
		}
	}

	public void CheckPlayers()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		foreach (PlayerControllerB item in StartOfRound.Instance.allPlayerScripts.ToList())
		{
			if ((Object)(object)item == (Object)null || item.isPlayerDead || !item.isPlayerControlled)
			{
				break;
			}
			float num = Vector3.Distance(((Component)item).transform.position, ((Component)this).transform.position);
			PlayerRevamp component = ((Component)item).gameObject.GetComponent<PlayerRevamp>();
			if (num <= Configuration.brakenRange.Value)
			{
				if (((Object)(object)component))
				{
					component.isHaunted = true;
					component.hauntProximity = (Configuration.brakenRange.Value - num) / Configuration.brakenRange.Value * 2f;
				}
			}
			else if (((Object)(object)component))
			{
				component.isHaunted = false;
				component.hauntProximity = 0f;
			}
		}
	}

	[ServerRpc(RequireOwnership = false)]
	public void ResetAnimationServerRpc()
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
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(639041220u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 639041220u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				ResetAnimationClientRpc();
			}
		}
	}

	[ClientRpc]
	public void ResetAnimationClientRpc()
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
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(1419520071u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 1419520071u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				ResetAnimation();
			}
		}
	}

	public void ResetAnimation()
	{
		((MonoBehaviour)this).StartCoroutine(ResetAnimationCoroutine());
	}

	public IEnumerator ResetAnimationCoroutine()
	{
		yield return (object)new WaitForSeconds(2f);
		((Component)this).gameObject.GetComponent<FlowermanAI>().FinishKillAnimation(false);
	}

	public void CheckInterval()
	{
		float value = Random.value;
		if (value < (float)Configuration.breakerChance.Value / 100f)
		{
			RoundManager.Instance.TurnBreakerSwitchesOff();
			if (!((NetworkBehaviour)RoundManager.Instance).IsServer)
			{
				((UnityEvent<bool>)(object)RoundManager.Instance.onPowerSwitch).Invoke(false);
				RoundManager.Instance.TurnOnAllLights(false);
			}
		}
	}

	public void CheckAnger(PlayerControllerB player)
	{
		if (angerLevel < DiversityManager.angerMax && angerLevel > 0)
		{
			FlickerLightsServerRpc();
		}
		else
		{
			if (angerLevel != DiversityManager.angerMax || isAngered)
			{
				return;
			}
			MaxAngerServerRpc();
			if (!((Object)(object)braken))
			{
				return;
			}
			if (Configuration.chaseTriggerer.Value && (Object)(object)player != (Object)null)
			{
				((EnemyAI)braken).SetMovingTowardsTargetPlayer(player);
				if (!braken.inKillAnimation && (Object)(object)((EnemyAI)braken).targetPlayer != (Object)(object)GameNetworkManager.Instance.localPlayerController)
				{
					((EnemyAI)braken).ChangeOwnershipOfEnemy(player.actualClientId);
				}
			}
			braken.EnterAngerModeClientRpc(Configuration.brakenAngerTime.Value);
			braken.EnterAngerModeServerRpc(Configuration.brakenAngerTime.Value);
		}
	}

	public void TransmitWalkie(AudioClip clip)
	{
		WalkieTalkie[] walkies = Object.FindObjectsOfType<WalkieTalkie>();
		((MonoBehaviour)this).StartCoroutine(DelayVoice(walkies, clip));
	}

	public IEnumerator DelayVoice(WalkieTalkie[] walkies, AudioClip clip)
	{
		foreach (WalkieTalkie walkie in walkies)
		{
			if (angerLevel == DiversityManager.angerMax && ((GrabbableObject)walkie).isBeingUsed)
			{
				yield return (object)new WaitForSeconds(2f);
				walkie.target.PlayOneShot(clip);
				Diversity.mls.LogDebug((object)"Bracken Transmiting audio.");
			}
		}
	}

	public IEnumerator PlayScream(AudioSource audio)
	{
		((Behaviour)audio).enabled = true;
		yield return (object)new WaitForSeconds(0.5f);
		CaveDwellerAI[] ais = Object.FindObjectsOfType<CaveDwellerAI>();
		CaveDwellerAI[] array = ais;
		foreach (CaveDwellerAI ai in array)
		{
			if (((NetworkBehaviour)ai).IsOwner)
			{
				ai.SetBabyCryingServerRpc(true);
			}
			else
			{
				ai.SetBabyCryingClientRpc(true);
			}
		}
		yield return (object)new WaitForSeconds(6.5f);
		((Behaviour)audio).enabled = false;
	}

	[ServerRpc(RequireOwnership = false)]
	public void MaxAngerServerRpc()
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
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(3499368715u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 3499368715u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				MaxAngerClientRpc();
			}
		}
	}

	[ClientRpc]
	public void MaxAngerClientRpc()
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
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(3384922133u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 3384922133u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				isAngered = true;
				((MonoBehaviour)this).StartCoroutine(MaxAnger());
			}
		}
	}

	public IEnumerator MaxAnger()
	{
		yield return (object)new WaitForSeconds(Random.Range(0.5f, 2f));
		DiversitySoundManager.PlaySound(DiversitySoundManager.SoundType.BrackenScream, random: true, 1f, 0f);
		RoundManager.Instance.powerOffPermanently = true;
		RoundManager.Instance.SwitchPower(false);
		HUDManager.Instance.ShakeCamera((ScreenShakeType)2);
		isAngered = false;
	}

	[ServerRpc(RequireOwnership = false)]
	public void FlickerLightsServerRpc()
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
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(1298863191u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 1298863191u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				FlickerLightsClientRpc();
			}
		}
	}

	[ClientRpc]
	public void FlickerLightsClientRpc()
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
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(60409236u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 60409236u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				((MonoBehaviour)this).StartCoroutine(FlickerAllLights());
			}
		}
	}

	public IEnumerator FlickerAllLights()
	{
		yield return (object)new WaitForSeconds(Random.Range(0.5f, 2f));
		RoundManager.Instance.FlickerLights(false, false);
	}

	public IEnumerator FlickerLight(Animator animator)
	{
		yield return (object)new WaitForSeconds(Random.Range(0.01f, 0.2f));
		if (!RoundManager.Instance.powerOffPermanently)
		{
			animator.SetBool("on", false);
			yield return (object)new WaitForSeconds(Random.Range(0.01f, 0.2f));
			animator.SetBool("on", true);
			yield return (object)new WaitForSeconds(Random.Range(0.01f, 0.2f));
			animator.SetBool("on", false);
			yield return (object)new WaitForSeconds(Random.Range(0.01f, 0.2f));
			animator.SetBool("on", true);
			yield return (object)new WaitForSeconds(Random.Range(0.01f, 0.2f));
			animator.SetBool("on", false);
			yield return (object)new WaitForSeconds(Random.Range(0.01f, 0.2f));
			animator.SetBool("on", true);
			yield return (object)new WaitForSeconds(Random.Range(0.01f, 0.2f));
			animator.SetBool("on", false);
			yield return (object)new WaitForSeconds(Random.Range(60f, 120f));
			DiversityManager.affectedLights.Remove(animator);
			animator.SetBool("on", true);
		}
	}

	private void Update()
	{
		interval += Time.deltaTime;
		if (interval >= 200f)
		{
			interval = 0f;
			CheckInterval();
		}
		if (((Object)(object)braken) && !((EnemyAI)braken).isEnemyDead)
		{
			CheckLights();
			CheckPlayers();
			CheckRadars();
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
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		((NetworkBehaviour)this).__registerRpc(639041220u, new RpcReceiveHandler(__rpc_handler_639041220), "ResetAnimationServerRpc");
		((NetworkBehaviour)this).__registerRpc(1419520071u, new RpcReceiveHandler(__rpc_handler_1419520071), "ResetAnimationClientRpc");
		((NetworkBehaviour)this).__registerRpc(3499368715u, new RpcReceiveHandler(__rpc_handler_3499368715), "MaxAngerServerRpc");
		((NetworkBehaviour)this).__registerRpc(3384922133u, new RpcReceiveHandler(__rpc_handler_3384922133), "MaxAngerClientRpc");
		((NetworkBehaviour)this).__registerRpc(1298863191u, new RpcReceiveHandler(__rpc_handler_1298863191), "FlickerLightsServerRpc");
		((NetworkBehaviour)this).__registerRpc(60409236u, new RpcReceiveHandler(__rpc_handler_60409236), "FlickerLightsClientRpc");
		((NetworkBehaviour)this).__initializeRpcs();
	}

	private static void __rpc_handler_639041220(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((BrakenRevamp)(object)target).ResetAnimationServerRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1419520071(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((BrakenRevamp)(object)target).ResetAnimationClientRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_3499368715(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((BrakenRevamp)(object)target).MaxAngerServerRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_3384922133(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((BrakenRevamp)(object)target).MaxAngerClientRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1298863191(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((BrakenRevamp)(object)target).FlickerLightsServerRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_60409236(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((BrakenRevamp)(object)target).FlickerLightsClientRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	public override string __getTypeName()
	{
		return "BrakenRevamp";
	}
}
