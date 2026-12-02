using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DiversityRemastered.Monsters;
using DiversityRemastered.Player;
using GameNetcodeStuff;
using LCCutscene;
using Unity.Netcode;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.Rendering.HighDefinition;

namespace DiversityRemastered.Misc;

public class StartOfRoundRevamp : NetworkBehaviour
{
	public Vector3 lastPosition;

	public static StartOfRoundRevamp Instance { get; private set; }

	public static List<ulong> PlayersFinishedGeneratingBrackenRoom { get; private set; } = new List<ulong>();

	public static List<ulong> PlayersFinishedGeneratingMaze { get; private set; } = new List<ulong>();

	private void Awake()
	{
		if ((Object)(object)Instance == (Object)null)
		{
			Instance = this;
		}
		else
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}

	private void Update()
	{
		DiversityManager.Update();
	}

	[ServerRpc(RequireOwnership = false)]
	public void FinishGeneratingBrackenRoomServerRpc(ulong id)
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
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(847725720u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 847725720u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				FinishGeneratingBrackenRoomClientRpc(id);
			}
		}
	}

	[ClientRpc]
	public void FinishGeneratingBrackenRoomClientRpc(ulong id)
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
			if ((int)base.__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				ClientRpcParams val2 = default(ClientRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(281031036u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 281031036u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				PlayersFinishedGeneratingBrackenRoom.Add(id);
				Diversity.mls.LogDebug((object)"Client finished generating the braken room!");
			}
		}
	}

	[ServerRpc(RequireOwnership = false)]
	public void FinishGeneratingMazeServerRpc(ulong id)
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
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(3860924385u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 3860924385u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				FinishGeneratingMazeClientRpc(id);
			}
		}
	}

	[ClientRpc]
	public void FinishGeneratingMazeClientRpc(ulong id)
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
			if ((int)base.__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				ClientRpcParams val2 = default(ClientRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(3402206172u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 3402206172u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				PlayersFinishedGeneratingMaze.Add(id);
				Diversity.mls.LogDebug((object)"Client finished generating the maze!");
			}
		}
	}

	public void ClearGenerationData()
	{
		PlayersFinishedGeneratingBrackenRoom.Clear();
		PlayersFinishedGeneratingMaze.Clear();
		Diversity.mls.LogDebug((object)"Cleared Generation Data!");
	}

	[ServerRpc(RequireOwnership = false)]
	public void TeleportToStairsServerRpc(ulong id)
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
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(3494171708u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 3494171708u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				TeleportToStairsClientRpc(id);
			}
		}
	}

	[ClientRpc]
	public void TeleportToStairsClientRpc(ulong id)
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
			FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(3516797111u, val2, (RpcDelivery)0);
			BytePacker.WriteValueBitPacked(val, id);
			((NetworkBehaviour)this).__endSendClientRpc(ref val, 3516797111u, val2, (RpcDelivery)0);
		}
		if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
		{
			base.__rpc_exec_stage = (__RpcExecStage)0;
			PlayerControllerB val3 = StartOfRound.Instance.allPlayerScripts[id];
			if ((Object)(object)val3 == (Object)(object)StartOfRound.Instance.localPlayerController && (Object)(object)DiversityManager.manager.player == (Object)null)
			{
				((MonoBehaviour)this).StartCoroutine(TeleportToStairs(val3));
			}
		}
	}

	public IEnumerator TeleportToStairs(PlayerControllerB player)
	{
		StairsManager manager = DiversityManager.manager;
		((Behaviour)manager.cutsceneAnimator).enabled = true;
		Cutscene stairCutscene = new Cutscene(manager.cutsceneTransform, 9f)
		{
			AllowPlayerDeath = true,
			AllowPlayerMovement = false,
			TransitionIn = (Transition)2
		};
		manager.player = player;
		manager.started = true;
		player.TeleportPlayer(manager.startPosition.position, true, -90f, false, true);
		if ((Object)(object)player == (Object)(object)StartOfRound.Instance.localPlayerController)
		{
			CutsceneManager.Instance.PlayScene(stairCutscene);
			((CustomPass)DiversityManager.cameraFSPass).enabled = true;
			DiversityManager.cameraFSPass.fullscreenPassMaterial.SetInt("_Camera", 0);
			manager.cutsceneObject.SetActive(true);
			manager.cutsceneAnimator.SetBool("playing", true);
			yield return (object)new WaitUntil((Func<bool>)(() => CutsceneManager.Instance.cutscenePlaying));
			yield return (object)new WaitUntil((Func<bool>)(() => !CutsceneManager.Instance.cutscenePlaying));
			DiversityManager.cameraFSPass.fullscreenPassMaterial.SetInt("_Camera", 1);
			manager.cutsceneAnimator.SetBool("playing", false);
			manager.cutsceneObject.SetActive(false);
			HUDManager.Instance.HideHUD(true);
			((Component)SoundManager.Instance.ambienceAudio).gameObject.SetActive(false);
			((Component)SoundManager.Instance.ambienceAudioNonDiagetic).gameObject.SetActive(false);
			GameObject helmetContainerModel = ((Component)manager.helmetContainer.transform.Find("ScavengerHelmet")).gameObject;
			helmetContainerModel.SetActive(false);
			PlayerRevamp revamp = ((Component)player).gameObject.GetComponent<PlayerRevamp>();
			if (((Object)(object)revamp))
			{
				revamp.inStairs = true;
			}
		}
		else
		{
			yield return (object)new WaitForSeconds(stairCutscene.Time);
			PlayerRevamp revamp2 = ((Component)player).gameObject.GetComponent<PlayerRevamp>();
			if (((Object)(object)revamp2))
			{
				revamp2.inStairs = true;
			}
		}
	}

	public void Kidnap(ulong id)
	{
		PlayerControllerB player = StartOfRound.Instance.allPlayerScripts[id];
		((MonoBehaviour)this).StartCoroutine(SendHimToTheVoid(player));
	}

	[ServerRpc(RequireOwnership = false)]
	public void KidnapServerRpc(ulong id)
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
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(2627506207u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 2627506207u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				KidnapClientRpc(id);
			}
		}
	}

	[ClientRpc]
	public void KidnapClientRpc(ulong id)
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
			if ((int)base.__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				ClientRpcParams val2 = default(ClientRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(2443946978u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 2443946978u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				Kidnap(id);
			}
		}
	}

	public IEnumerator SendHimToTheVoid(PlayerControllerB player)
	{
		yield return (object)new WaitForSeconds(0.125f);
		Diversity.mls.LogDebug((object)("Kidnapping " + player.playerUsername + "!"));
		if (((NetworkBehaviour)player).IsOwner)
		{
			player.DropAllHeldItemsAndSyncNonexact(); // v81 fork: was DropAllHeldItemsServerRpc
		}
		yield return (object)new WaitForSeconds(1.2f);
		lastPosition = ((Component)player).gameObject.transform.position;
		Transform start = DiversityManager.currentLayout[0].transform.Find("start");
		PlayerRevamp revamp = ((Component)player).gameObject.GetComponent<PlayerRevamp>();
		BrakenRevamp[] array = Object.FindObjectsOfType<BrakenRevamp>();
		foreach (BrakenRevamp brakenRevamp in array)
		{
			brakenRevamp.kidnapped = true;
		}
		if (!((Object)(object)revamp))
		{
			yield break;
		}
		revamp.kidnapped = true;
		if (!((NetworkBehaviour)player).IsOwner)
		{
			yield break;
		}
		player.TeleportPlayer(start.position, false, 0f, false, true);
		if (IngamePlayerSettings.Instance.playerInput.actions.FindAction("Move", false).enabled)
		{
			IngamePlayerSettings.Instance.playerInput.actions.FindAction("Move", false).Disable();
		}
		StartOfRound.Instance.allowLocalPlayerDeath = true;
		if (((NetworkBehaviour)this).IsOwner && Physics.OverlapSphere(((Component)this).transform.position, 5f).Any((Collider x) => ((Component)x).gameObject.layer == LayerMask.NameToLayer("Terrain") || ((Component)x).gameObject.layer == LayerMask.NameToLayer("Rooms")))
		{
			Debug.Log((object)"");
		}
		foreach (GameObject effect in DiversityManager.currentEffects)
		{
			effect.SetActive(false);
		}
		((MonoBehaviour)this).StartCoroutine(StartHall(player, revamp));
		if (player.actualClientId == StartOfRound.Instance.localPlayerController.actualClientId)
		{
			((Behaviour)DiversityManager.ambience).enabled = true;
			TimeOfDay.Instance.DisableAllWeather(false);
		}
	}

	public IEnumerator StartHall(PlayerControllerB player, PlayerRevamp revamp)
	{
		int i = 0;
		WaitForSeconds wait = new WaitForSeconds(0.8f);
		foreach (GameObject hall in DiversityManager.currentLayout)
		{
			Animator anim = hall.GetComponent<Animator>();
			if (((Object)(object)anim))
			{
				anim.SetBool("lights", true);
				Transform light = hall.transform.Find("lights/BulbLight");
				if (((Object)(object)light))
				{
					DiversitySoundManager.PlaySound(DiversitySoundManager.SoundType.LightOn, random: false, 1f, 0f, loop: false, light.position);
				}
				i++;
			}
			if (i == 10)
			{
				revamp.kidnapSequence = false;
				if (!IngamePlayerSettings.Instance.playerInput.actions.FindAction("Move", false).enabled)
				{
					IngamePlayerSettings.Instance.playerInput.actions.FindAction("Move", false).Enable();
				}
				StartOfRound.Instance.allowLocalPlayerDeath = true;
				((MonoBehaviour)this).StartCoroutine(Initiate());
				if (player.actualClientId == StartOfRound.Instance.localPlayerController.actualClientId)
				{
					DiversitySoundManager.PlaySound(DiversitySoundManager.SoundType.BrackenScream, random: true, 1f, 0f);
					HUDManager.Instance.ShakeCamera((ScreenShakeType)2);
					player.JumpToFearLevel(1f, true);
				}
			}
			yield return wait;
		}
	}

	public IEnumerator Initiate()
	{
		yield return (object)new WaitForSeconds(3f);
		DiversityManager.brakenV2.move = true;
	}

	[ServerRpc(RequireOwnership = false)]
	public void Diversity_KillPlayerServerRpc(ulong id)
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
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(388106269u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 388106269u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				Diversity_KillPlayerClientRpc(id);
			}
		}
	}

	[ClientRpc]
	public void Diversity_KillPlayerClientRpc(ulong id)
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
			if ((int)base.__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				ClientRpcParams val2 = default(ClientRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(744183770u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 744183770u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				Diversity_KillPlayer(id);
			}
		}
	}

	public void Diversity_KillPlayer(ulong id)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		PlayerControllerB val = StartOfRound.Instance.allPlayerScripts[id];
		val.KillPlayer(Vector3.zero, true, (CauseOfDeath)0, 0, default(Vector3));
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
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected O, but got Unknown
		((NetworkBehaviour)this).__registerRpc(847725720u, new RpcReceiveHandler(__rpc_handler_847725720), "FinishGeneratingBrackenRoomServerRpc");
		((NetworkBehaviour)this).__registerRpc(281031036u, new RpcReceiveHandler(__rpc_handler_281031036), "FinishGeneratingBrackenRoomClientRpc");
		((NetworkBehaviour)this).__registerRpc(3860924385u, new RpcReceiveHandler(__rpc_handler_3860924385), "FinishGeneratingMazeServerRpc");
		((NetworkBehaviour)this).__registerRpc(3402206172u, new RpcReceiveHandler(__rpc_handler_3402206172), "FinishGeneratingMazeClientRpc");
		((NetworkBehaviour)this).__registerRpc(3494171708u, new RpcReceiveHandler(__rpc_handler_3494171708), "TeleportToStairsServerRpc");
		((NetworkBehaviour)this).__registerRpc(3516797111u, new RpcReceiveHandler(__rpc_handler_3516797111), "TeleportToStairsClientRpc");
		((NetworkBehaviour)this).__registerRpc(2627506207u, new RpcReceiveHandler(__rpc_handler_2627506207), "KidnapServerRpc");
		((NetworkBehaviour)this).__registerRpc(2443946978u, new RpcReceiveHandler(__rpc_handler_2443946978), "KidnapClientRpc");
		((NetworkBehaviour)this).__registerRpc(388106269u, new RpcReceiveHandler(__rpc_handler_388106269), "Diversity_KillPlayerServerRpc");
		((NetworkBehaviour)this).__registerRpc(744183770u, new RpcReceiveHandler(__rpc_handler_744183770), "Diversity_KillPlayerClientRpc");
		((NetworkBehaviour)this).__initializeRpcs();
	}

	private static void __rpc_handler_847725720(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong id = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out id);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((StartOfRoundRevamp)(object)target).FinishGeneratingBrackenRoomServerRpc(id);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_281031036(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong id = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out id);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((StartOfRoundRevamp)(object)target).FinishGeneratingBrackenRoomClientRpc(id);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_3860924385(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong id = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out id);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((StartOfRoundRevamp)(object)target).FinishGeneratingMazeServerRpc(id);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_3402206172(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong id = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out id);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((StartOfRoundRevamp)(object)target).FinishGeneratingMazeClientRpc(id);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_3494171708(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong id = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out id);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((StartOfRoundRevamp)(object)target).TeleportToStairsServerRpc(id);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_3516797111(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong id = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out id);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((StartOfRoundRevamp)(object)target).TeleportToStairsClientRpc(id);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_2627506207(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong id = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out id);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((StartOfRoundRevamp)(object)target).KidnapServerRpc(id);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_2443946978(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong id = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out id);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((StartOfRoundRevamp)(object)target).KidnapClientRpc(id);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_388106269(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong id = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out id);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((StartOfRoundRevamp)(object)target).Diversity_KillPlayerServerRpc(id);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_744183770(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong id = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out id);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((StartOfRoundRevamp)(object)target).Diversity_KillPlayerClientRpc(id);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	public override string __getTypeName()
	{
		return "StartOfRoundRevamp";
	}
}
