using System;
using System.Collections;
using System.Linq;
using DiversityRemastered.Misc;
using GameNetcodeStuff;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;
using Object = UnityEngine.Object;
using UnityEngine.VFX;

namespace DiversityRemastered.Monsters;

public class WatcherAI : DiversityAI
{
	[Header("Watcher AI")]
	public Transform hand;

	public RuntimeAnimatorController newAnimator;

	public Material tunnelMat;

	public Transform grabPoint;

	public Transform ikTarget;

	public AudioSource breathing;

	public VisualEffect blood;

	public VisualEffect bloodSlam;

	public VisualEffect smoke;

	[HideInInspector]
	public Transform targetPoint;

	private int slamAmount = 2;

	private float slamSpeed = 1f;

	private int currentSlam = 0;

	private bool finishedSlamming = false;

	private bool tryingToGrab = false;

	private bool grabbingPlayer = false;

	private float inactiveTime = 0f;

	private DeadBodyInfo deadBody;

	private EnemyVent currentVent;

	private EnemyVent lastVent;

	private float oldTimer;

	private bool isHidden;

	private bool inAnimation;

	public override void Awake()
	{
		base.Awake();
		breathing.maxDistance = 8f;
		breathing.spread = 25f;
		blood.playRate = 1.5f;
		bloodSlam.playRate = 1.5f;
	}

	public override void Start()
	{
		base.Start();
		isHidden = true;
		if (((NetworkBehaviour)this).IsOwner)
		{
			ChangeCollidersStateServerRpc(state: false);
			ChangeMeshesStateServerRpc(state: false);
		}
		if (isHidden && ((NetworkBehaviour)this).IsOwner)
		{
			LurkForVentServerRpc();
		}
	}

	public override void Update()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		base.Update();
		inactiveTime += Time.deltaTime;
		if ((Object)(object)targetPoint != (Object)null)
		{
			ikTarget.position = targetPoint.position;
		}
		if (inactiveTime >= 60f)
		{
			inactiveTime = 0f;
			if (((NetworkBehaviour)this).IsOwner)
			{
				ResetCurrentVentServerRpc();
			}
		}
		if (IsBusy() && breathing.isPlaying)
		{
			breathing.Pause();
		}
		else if (!IsBusy() && !breathing.isPlaying)
		{
			breathing.Play();
		}
	}

	public override void OnHit(PlayerControllerB player, int damage, AICollisionDetection source)
	{
		base.OnHit(player, damage, source);
		if (!IsBusy() && source.sourceName == "Vent")
		{
			if (Random.value <= 0.1f)
			{
				AngerWatcherServerRpc(player.playerClientId, faster: true);
			}
			else
			{
				HitSoundServerRpc();
				ResetCurrentVentServerRpc();
			}
			if (Random.value <= 0.25f)
			{
				SpawnWatcherDiskServerRpc();
			}
		}
	}

	[ServerRpc(RequireOwnership = false)]
	public void SpawnWatcherDiskServerRpc()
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
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				ServerRpcParams val2 = default(ServerRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(499146439u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 499146439u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				SpawnWatcherDiskClientRpc();
			}
		}
	}

	[ClientRpc]
	public void SpawnWatcherDiskClientRpc()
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
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				ClientRpcParams val2 = default(ClientRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(1528060593u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 1528060593u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				SpawnWatcherDisk();
			}
		}
	}

	public void SpawnWatcherDisk()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (((NetworkBehaviour)this).IsOwner)
		{
			DiversityManager.SpawnDisk("Sub-30", ((Component)this).transform.position - ((Component)this).transform.forward * 0.25f);
		}
	}

	public override void OnPlayerCollide(PlayerControllerB player, AICollisionDetection source)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		base.OnPlayerCollide(player, source);
		if (source.sourceName == "PlayerDetector")
		{
			if (!IsBusy() && ((NetworkBehaviour)this).IsOwner)
			{
				AngerWatcherServerRpc(player.playerClientId, Random.value > 0.5f);
			}
		}
		else if (source.sourceName == "Hand")
		{
			if (((NetworkBehaviour)this).IsOwner && tryingToGrab)
			{
				GrabPlayerServerRpc(player.playerClientId);
			}
			if (!tryingToGrab && ((NetworkBehaviour)player).IsOwner)
			{
				player.DamagePlayer(50, true, true, (CauseOfDeath)1, 0, false, Vector3.down * 10f);
			}
		}
	}

	[ServerRpc(RequireOwnership = false)]
	public void HitSoundServerRpc()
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
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				ServerRpcParams val2 = default(ServerRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(2530818162u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 2530818162u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				HitSoundClientRpc();
			}
		}
	}

	[ClientRpc]
	public void HitSoundClientRpc()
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
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				ClientRpcParams val2 = default(ClientRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(656682u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 656682u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				HitSound();
			}
		}
	}

	public void HitSound()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		inactiveTime = 0f;
		AudioSource val = DiversitySoundManager.PlaySound(DiversitySoundManager.SoundType.WatcherScreamHit, random: true, 1f, 0.5f, loop: false, ((Component)currentVent).transform.position, null, 64f, 0f, 7f);
		AudioReverbFilter val2 = ((Component)val).gameObject.AddComponent<AudioReverbFilter>();
		val2.reverbPreset = (AudioReverbPreset)27;
		val2.dryLevel = 0f;
		val2.room = 0f;
		val2.roomHF = 0f;
		val2.roomLF = 0f;
		val2.decayTime = 5f;
		val2.decayHFRatio = 0.5f;
		val2.reflectionsLevel = -1000f;
		val2.reflectionsDelay = 0f;
		val2.reverbLevel = 0f;
		val2.reverbDelay = 0.04f;
		val2.hfReference = 5000f;
		val2.lfReference = 250f;
		val2.diffusion = 100f;
		val2.density = 100f;
	}

	[ServerRpc(RequireOwnership = false)]
	public void AngerWatcherServerRpc(ulong id, bool faster = false)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				ServerRpcParams val2 = default(ServerRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(495825632u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				val.WriteValueSafe<bool>(ref faster, default(FastBufferWriter.ForPrimitives));
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 495825632u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				AngerWatcherClientRpc(id, faster);
			}
		}
	}

	[ClientRpc]
	public void AngerWatcherClientRpc(ulong id, bool faster = false)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				ClientRpcParams val2 = default(ClientRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(1006055971u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				val.WriteValueSafe<bool>(ref faster, default(FastBufferWriter.ForPrimitives));
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 1006055971u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				AngerWatcher(StartOfRound.Instance.allPlayerScripts[id], faster);
			}
		}
	}

	public void AngerWatcher(PlayerControllerB player, bool faster = false)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (!IsBusy())
		{
			inAnimation = true;
			float num = 0f;
			if (faster)
			{
				num = Random.Range(0.3f, 0.65f);
			}
			inactiveTime = 0f;
			DiversitySoundManager.PlaySound(DiversitySoundManager.SoundType.WatcherScream, random: true, 1f, 0.5f, loop: false, ((Component)currentVent).transform.position, 32f, num);
			if (((NetworkBehaviour)this).IsOwner)
			{
				SetSlamAmountServerRpc(Mathf.RoundToInt((float)Random.Range(2, 4) * Mathf.Clamp(Configuration.watcherSlamMultiplier.Value, 1f, 2f)));
			}
			((MonoBehaviour)this).StartCoroutine(GracePeriod(player, num));
			Diversity.mls.LogDebug((object)$"{enemyName} has been angered by {player.playerUsername}! Faster: {faster} | {num}");
		}
	}

	public IEnumerator GracePeriod(PlayerControllerB player, float offset = 0f)
	{
		yield return (object)new WaitForSeconds(Mathf.Clamp01(0.65f - offset));
		targetPoint = ((Component)player).transform.Find("ScavengerModel/metarig/spine/spine.001/spine.002");
		enemyAnimator.SetTrigger("Open");
		DiversitySoundManager.PlaySound(DiversitySoundManager.SoundType.VentHit, random: true, 1f, 0.5f, loop: false, ((Component)currentVent).transform.position).pitch = Random.Range(0.9f, 1.1f);
		if (Vector3.Distance(((Component)currentVent).transform.position, ((Component)StartOfRound.Instance.localPlayerController).transform.position) < 32f)
		{
			HUDManager.Instance.ShakeCamera((ScreenShakeType)1);
		}
		enemyAnimator.SetTrigger("Grab");
		tryingToGrab = true;
	}

	[ServerRpc]
	public void GrabPlayerServerRpc(ulong id)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Invalid comparison between Unknown and I4
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
		{
			if (((NetworkBehaviour)this).OwnerClientId != networkManager.LocalClientId)
			{
				if ((int)networkManager.LogLevel <= 1)
				{
					Debug.LogError((object)"Only the owner can invoke a ServerRpc that requires ownership!");
				}
				return;
			}
			ServerRpcParams val2 = default(ServerRpcParams);
			FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(1369419648u, val2, (RpcDelivery)0);
			BytePacker.WriteValueBitPacked(val, id);
			((NetworkBehaviour)this).__endSendServerRpc(ref val, 1369419648u, val2, (RpcDelivery)0);
		}
		if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
		{
			((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
			GrabPlayerClientRpc(id);
		}
	}

	[ClientRpc]
	public void GrabPlayerClientRpc(ulong id)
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
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				ClientRpcParams val2 = default(ClientRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(3176516053u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 3176516053u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				GrabPlayer(StartOfRound.Instance.allPlayerScripts[id]);
			}
		}
	}

	public void GrabPlayer(PlayerControllerB player)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (!grabbingPlayer && !((Object)(object)deadBody != (Object)null))
		{
			grabbingPlayer = true;
			tryingToGrab = false;
			Diversity.mls.LogDebug((object)(enemyName + " is grabbing " + player.playerUsername + "!"));
			if (((NetworkBehaviour)player).IsOwner)
			{
				player.KillPlayer(Vector3.zero, true, (CauseOfDeath)6, 0, default(Vector3));
			}
			((MonoBehaviour)this).StartCoroutine(WaitForBody(player));
		}
	}

	public IEnumerator WaitForBody(PlayerControllerB player)
	{
		yield return (object)new WaitUntil((Func<bool>)(() => (Object)(object)player.deadBody != (Object)null));
		Diversity.mls.LogDebug((object)"Dead body found!!");
		deadBody = player.deadBody;
		deadBody.attachedTo = ((Component)grabPoint).transform;
		deadBody.attachedLimb = deadBody.bodyParts[5];
		deadBody.matchPositionExactly = true;
		deadBody.canBeGrabbedBackByPlayers = false;
		deadBody.grabBodyObject.grabbable = false;
		deadBody.grabBodyObject.grabbableToEnemies = false;
		blood.SendEvent("OnPlay");
		Rigidbody[] bodyParts = deadBody.bodyParts;
		foreach (Rigidbody rb in bodyParts)
		{
			((Component)rb).GetComponent<Collider>().excludeLayers = (-1);
		}
		PlayHumanScream();
	}

	public override void DoAiInterval()
	{
		base.DoAiInterval();
		if (isHidden && ((NetworkBehaviour)this).IsOwner)
		{
			LurkForVentServerRpc();
		}
	}

	[ServerRpc]
	public void LurkForVentServerRpc()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Invalid comparison between Unknown and I4
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
		{
			if (((NetworkBehaviour)this).OwnerClientId != networkManager.LocalClientId)
			{
				if ((int)networkManager.LogLevel <= 1)
				{
					Debug.LogError((object)"Only the owner can invoke a ServerRpc that requires ownership!");
				}
				return;
			}
			ServerRpcParams val2 = default(ServerRpcParams);
			FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(4088006559u, val2, (RpcDelivery)0);
			((NetworkBehaviour)this).__endSendServerRpc(ref val, 4088006559u, val2, (RpcDelivery)0);
		}
		if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
		{
			((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
			LurkForVentClientRpc();
		}
	}

	[ClientRpc]
	public void LurkForVentClientRpc()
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
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				ClientRpcParams val2 = default(ClientRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(3689390864u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 3689390864u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				LurkForVent();
			}
		}
	}

	public void LurkForVent()
	{
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		Diversity.mls.LogDebug((object)"Watcher is lurking for a vent!");
		if (!((NetworkBehaviour)this).IsOwner)
		{
			return;
		}
		EnemyVent[] array = RoundManager.Instance.allEnemyVents.Where((EnemyVent x) => !x.occupied && !x.ventIsOpen && (Object)(object)x != (Object)(object)lastVent).ToArray();
		Diversity.mls.LogDebug((object)array.Length);
		if (array.Length == 0)
		{
			return;
		}
		EnemyVent val = null;
		if ((double)Random.value <= 0.65)
		{
			Diversity.mls.LogDebug((object)"Watcher is lurking for a vent close to a player!");
			PlayerControllerB[] array2 = StartOfRound.Instance.allPlayerScripts.Where((PlayerControllerB x) => x.isInsideFactory).ToArray();
			if (array2.Length == 0)
			{
				Diversity.mls.LogDebug((object)"No players inside! Lurking for a random vent instead...");
				val = array[Random.Range(0, array.Length)];
			}
			else
			{
				PlayerControllerB val2 = array2[Random.Range(0, array2.Length)];
				float num = float.MaxValue;
				EnemyVent[] array3 = array;
				foreach (EnemyVent val3 in array3)
				{
					float num3 = Vector3.Distance(((Component)val3).gameObject.transform.position, ((Component)val2).gameObject.transform.position);
					if (num3 < num)
					{
						num = num3;
						val = val3;
					}
				}
			}
		}
		else
		{
			val = array[Random.Range(0, array.Length)];
		}
		if ((Object)(object)val == (Object)null)
		{
			val = array[Random.Range(0, array.Length)];
		}
		if (IsVanillaVent(val))
		{
			FoundVentServerRpc((((Component)val).GetComponent<NetworkObject>()));
		}
	}

	[ServerRpc]
	public void FoundVentServerRpc(NetworkObjectReference netRef)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Invalid comparison between Unknown and I4
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
		{
			if (((NetworkBehaviour)this).OwnerClientId != networkManager.LocalClientId)
			{
				if ((int)networkManager.LogLevel <= 1)
				{
					Debug.LogError((object)"Only the owner can invoke a ServerRpc that requires ownership!");
				}
				return;
			}
			ServerRpcParams val2 = default(ServerRpcParams);
			FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(2539977706u, val2, (RpcDelivery)0);
			val.WriteValueSafe<NetworkObjectReference>(ref netRef, default(FastBufferWriter.ForNetworkSerializable));
			((NetworkBehaviour)this).__endSendServerRpc(ref val, 2539977706u, val2, (RpcDelivery)0);
		}
		if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
		{
			((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
			FoundVentClientRpc(netRef);
		}
	}

	[ClientRpc]
	public void FoundVentClientRpc(NetworkObjectReference netRef)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
		{
			ClientRpcParams val2 = default(ClientRpcParams);
			FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(4105927823u, val2, (RpcDelivery)0);
			val.WriteValueSafe<NetworkObjectReference>(ref netRef, default(FastBufferWriter.ForNetworkSerializable));
			((NetworkBehaviour)this).__endSendClientRpc(ref val, 4105927823u, val2, (RpcDelivery)0);
		}
		if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 || (!networkManager.IsClient && !networkManager.IsHost))
		{
			return;
		}
		((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
		NetworkObject val3 = default(NetworkObject);
		if (netRef.TryGet(out val3, (NetworkManager)null))
		{
			EnemyVent vent = default(EnemyVent);
			if (((Component)val3).TryGetComponent<EnemyVent>(out vent))
			{
				FoundVent(vent);
			}
			else
			{
				Diversity.mls.LogError((object)"Referenced vent not found!");
			}
		}
		else
		{
			Diversity.mls.LogError((object)"Referenced vent not found!");
		}
	}

	public bool IsVanillaVent(EnemyVent vent)
	{
		if ((Object)(object)((Component)vent).transform.Find("Hinge/VentCover") == (Object)null || !((Object)((Component)vent).gameObject).name.Contains("VentEntrance") || (Object)(object)((Component)vent).transform.Find("ventTunnel") == (Object)null || (Object)(object)((Component)vent).transform.Find("VentCoverRim") == (Object)null)
		{
			return false;
		}
		return true;
	}

	public void FoundVent(EnemyVent vent)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		currentVent = vent;
		lastVent = vent;
		oldTimer = currentVent.spawnTime;
		currentVent.occupied = true;
		((Behaviour)currentVent).enabled = false;
		currentVent.spawnTime = float.MaxValue;
		isHidden = false;
		((Component)currentVent).gameObject.SetActive(false);
		if (((NetworkBehaviour)this).IsOwner)
		{
			((Component)this).transform.SetParent(((Component)currentVent).transform, true);
			((Component)this).transform.localPosition = Vector3.zero;
			((Component)this).transform.localRotation = Quaternion.Euler(0f, 90f, -90f);
			((Component)this).transform.SetParent((Transform)null, true);
			SyncTransformServerRpc(((Component)this).transform.position, ((Component)this).transform.rotation);
			ChangeCollidersStateServerRpc(state: true);
			ChangeMeshesStateServerRpc(state: true);
		}
		Diversity.mls.LogDebug((object)"Watcher found a vent!");
	}

	public void SetSpeed()
	{
		enemyAnimator.speed = slamSpeed;
		tryingToGrab = false;
	}

	public void ResetSpeed()
	{
		enemyAnimator.speed = 1f;
	}

	public void Slam()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		DiversitySoundManager.PlaySound(DiversitySoundManager.SoundType.GroundSlam, random: true, 1f, 0.5f, loop: false, hand.position);
		smoke.SendEvent("OnPlay");
		if ((Object)(object)deadBody != (Object)null)
		{
			DiversitySoundManager.PlaySound(DiversitySoundManager.SoundType.BloodSplat, random: true, 1f, 0.5f, loop: false, hand.position);
			bloodSlam.SendEvent("OnPlay");
		}
		float num = Vector3.Distance(hand.position, ((Component)StartOfRound.Instance.localPlayerController).transform.position);
		if (num < 32f)
		{
			HUDManager.Instance.ShakeCamera((ScreenShakeType)1);
		}
		if (num < 4f)
		{
			Vector3 val = hand.position - ((Component)StartOfRound.Instance.localPlayerController).transform.position;
			Vector3 normalized = val.normalized;
			StartOfRound.Instance.localPlayerController.DamagePlayer(Mathf.RoundToInt(8f - num * 2f), true, true, (CauseOfDeath)1, 0, false, normalized * 10f);
		}
		if (!finishedSlamming)
		{
			currentSlam++;
		}
		if (currentSlam >= slamAmount - 1)
		{
			finishedSlamming = true;
			currentSlam = 0;
			enemyAnimator.SetTrigger("Idle");
		}
	}

	[ServerRpc]
	public void SetSlamAmountServerRpc(int slams)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Invalid comparison between Unknown and I4
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
		{
			if (((NetworkBehaviour)this).OwnerClientId != networkManager.LocalClientId)
			{
				if ((int)networkManager.LogLevel <= 1)
				{
					Debug.LogError((object)"Only the owner can invoke a ServerRpc that requires ownership!");
				}
				return;
			}
			ServerRpcParams val2 = default(ServerRpcParams);
			FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(3471276336u, val2, (RpcDelivery)0);
			BytePacker.WriteValueBitPacked(val, slams);
			((NetworkBehaviour)this).__endSendServerRpc(ref val, 3471276336u, val2, (RpcDelivery)0);
		}
		if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
		{
			((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
			SetSlamAmountClientRpc(slams);
		}
	}

	[ClientRpc]
	public void SetSlamAmountClientRpc(int slams)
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
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				ClientRpcParams val2 = default(ClientRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(1062260565u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, slams);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 1062260565u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				SetSlamAmount(slams);
			}
		}
	}

	public void SetSlamAmount(int slams)
	{
		slamAmount = slams;
		slamSpeed = 1f + 0.35f * (float)(slams - 2);
	}

	[ServerRpc(RequireOwnership = false)]
	public void ResetCurrentVentServerRpc()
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
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				ServerRpcParams val2 = default(ServerRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(560006404u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 560006404u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				ResetCurrentVentClientRpc();
			}
		}
	}

	[ClientRpc]
	public void ResetCurrentVentClientRpc()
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
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				ClientRpcParams val2 = default(ClientRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(1286040701u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 1286040701u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				ResetCurrentVent();
			}
		}
	}

	public void ResetCurrentVent()
	{
		if (!IsBusy() && !isHidden && !((Object)(object)currentVent == (Object)null))
		{
			isHidden = true;
			currentVent.occupied = false;
			currentVent.ventIsOpen = false;
			currentVent.spawnTime = oldTimer;
			((Behaviour)currentVent).enabled = true;
			((Component)currentVent).gameObject.SetActive(true);
			currentVent = null;
			if (((NetworkBehaviour)this).IsOwner)
			{
				ChangeCollidersStateServerRpc(state: false);
				ChangeMeshesStateServerRpc(state: false);
			}
		}
	}

	public void CloseVent()
	{
		enemyAnimator.SetTrigger("Close");
	}

	public void PlayHumanScream()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		DiversitySoundManager.PlaySound(DiversitySoundManager.SoundType.Stab, random: true, 1f, 0.5f, loop: false, hand.position, hand);
	}

	public void RandomDelayScream()
	{
		((MonoBehaviour)this).StartCoroutine(DelayedScream());
	}

	[ServerRpc(RequireOwnership = false)]
	public void FinishAnimationServerRpc()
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
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				ServerRpcParams val2 = default(ServerRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(4185082533u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 4185082533u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				FinishAnimationClientRpc();
			}
		}
	}

	[ClientRpc]
	public void FinishAnimationClientRpc()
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
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				ClientRpcParams val2 = default(ClientRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(1816476681u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 1816476681u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				FinishAnimation();
			}
		}
	}

	public void FinishAnimation()
	{
		Diversity.mls.LogDebug((object)(enemyName + " is finishing its animation!"));
		inAnimation = false;
		grabbingPlayer = false;
		finishedSlamming = false;
		if (((Object)(object)deadBody))
		{
			inAnimation = true;
			RandomDelayScream();
			deadBody.DeactivateBody(false);
			deadBody = null;
		}
		Diversity.mls.LogDebug((object)inAnimation);
	}

	public bool IsBusy()
	{
		if (isHidden || inAnimation)
		{
			return true;
		}
		return false;
	}

	public void PlayScreamInAllVents()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		float pitch = Random.Range(0.9f, 1.1f);
		EnemyVent[] allEnemyVents = RoundManager.Instance.allEnemyVents;
		foreach (EnemyVent val in allEnemyVents)
		{
			float num = 0.8f;
			float num2 = num - Mathf.Clamp(Vector3.Distance(((Component)currentVent).transform.position, ((Component)val).transform.position) / 250f, 0f, num);
			if (num2 > 0f)
			{
				AudioSource val2 = DiversitySoundManager.PlaySound(DiversitySoundManager.SoundType.WatcherScreech, random: true, num2, 0.5f, loop: false, ((Component)currentVent).transform.position, 64f);
				val2.pitch = pitch;
				((Component)val2).gameObject.AddComponent<AudioLowPassFilter>().cutoffFrequency = num2 * 23000f;
				((Component)val2).gameObject.AddComponent<AudioReverbFilter>();
			}
		}
		inAnimation = false;
		if (((NetworkBehaviour)this).IsOwner)
		{
			ResetCurrentVentServerRpc();
		}
	}

	private IEnumerator DelayedScream()
	{
		yield return (object)new WaitForSeconds(0.2f);
		DiversitySoundManager.PlaySound(DiversitySoundManager.SoundType.VentBanging, random: true, 1f, 0.5f, loop: false, ((Component)currentVent).transform.position);
		yield return (object)new WaitForSeconds(3f + Random.Range(1f, 2f));
		PlayScreamInAllVents();
		if (((NetworkBehaviour)this).IsOwner)
		{
			ResetCurrentVentServerRpc();
		}
	}

	public override void __initializeVariables()
	{
		base.__initializeVariables();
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
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected O, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected O, but got Unknown
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Expected O, but got Unknown
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Expected O, but got Unknown
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Expected O, but got Unknown
		((NetworkBehaviour)this).__registerRpc(499146439u, new RpcReceiveHandler(__rpc_handler_499146439), "SpawnWatcherDiskServerRpc");
		((NetworkBehaviour)this).__registerRpc(1528060593u, new RpcReceiveHandler(__rpc_handler_1528060593), "SpawnWatcherDiskClientRpc");
		((NetworkBehaviour)this).__registerRpc(2530818162u, new RpcReceiveHandler(__rpc_handler_2530818162), "HitSoundServerRpc");
		((NetworkBehaviour)this).__registerRpc(656682u, new RpcReceiveHandler(__rpc_handler_656682), "HitSoundClientRpc");
		((NetworkBehaviour)this).__registerRpc(495825632u, new RpcReceiveHandler(__rpc_handler_495825632), "AngerWatcherServerRpc");
		((NetworkBehaviour)this).__registerRpc(1006055971u, new RpcReceiveHandler(__rpc_handler_1006055971), "AngerWatcherClientRpc");
		((NetworkBehaviour)this).__registerRpc(1369419648u, new RpcReceiveHandler(__rpc_handler_1369419648), "GrabPlayerServerRpc");
		((NetworkBehaviour)this).__registerRpc(3176516053u, new RpcReceiveHandler(__rpc_handler_3176516053), "GrabPlayerClientRpc");
		((NetworkBehaviour)this).__registerRpc(4088006559u, new RpcReceiveHandler(__rpc_handler_4088006559), "LurkForVentServerRpc");
		((NetworkBehaviour)this).__registerRpc(3689390864u, new RpcReceiveHandler(__rpc_handler_3689390864), "LurkForVentClientRpc");
		((NetworkBehaviour)this).__registerRpc(2539977706u, new RpcReceiveHandler(__rpc_handler_2539977706), "FoundVentServerRpc");
		((NetworkBehaviour)this).__registerRpc(4105927823u, new RpcReceiveHandler(__rpc_handler_4105927823), "FoundVentClientRpc");
		((NetworkBehaviour)this).__registerRpc(3471276336u, new RpcReceiveHandler(__rpc_handler_3471276336), "SetSlamAmountServerRpc");
		((NetworkBehaviour)this).__registerRpc(1062260565u, new RpcReceiveHandler(__rpc_handler_1062260565), "SetSlamAmountClientRpc");
		((NetworkBehaviour)this).__registerRpc(560006404u, new RpcReceiveHandler(__rpc_handler_560006404), "ResetCurrentVentServerRpc");
		((NetworkBehaviour)this).__registerRpc(1286040701u, new RpcReceiveHandler(__rpc_handler_1286040701), "ResetCurrentVentClientRpc");
		((NetworkBehaviour)this).__registerRpc(4185082533u, new RpcReceiveHandler(__rpc_handler_4185082533), "FinishAnimationServerRpc");
		((NetworkBehaviour)this).__registerRpc(1816476681u, new RpcReceiveHandler(__rpc_handler_1816476681), "FinishAnimationClientRpc");
		base.__initializeRpcs();
	}

	private static void __rpc_handler_499146439(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((WatcherAI)(object)target).SpawnWatcherDiskServerRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1528060593(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((WatcherAI)(object)target).SpawnWatcherDiskClientRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_2530818162(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((WatcherAI)(object)target).HitSoundServerRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_656682(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((WatcherAI)(object)target).HitSoundClientRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_495825632(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong id = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out id);
			bool faster = default(bool);
			reader.ReadValueSafe<bool>(out faster, default(FastBufferWriter.ForPrimitives));
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((WatcherAI)(object)target).AngerWatcherServerRpc(id, faster);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1006055971(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong id = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out id);
			bool faster = default(bool);
			reader.ReadValueSafe<bool>(out faster, default(FastBufferWriter.ForPrimitives));
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((WatcherAI)(object)target).AngerWatcherClientRpc(id, faster);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1369419648(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		if (rpcParams.Server.Receive.SenderClientId != target.OwnerClientId)
		{
			if ((int)networkManager.LogLevel <= 1)
			{
				Debug.LogError((object)"Only the owner can invoke a ServerRpc that requires ownership!");
			}
		}
		else
		{
			ulong id = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out id);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((WatcherAI)(object)target).GrabPlayerServerRpc(id);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_3176516053(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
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
			((WatcherAI)(object)target).GrabPlayerClientRpc(id);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_4088006559(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		if (rpcParams.Server.Receive.SenderClientId != target.OwnerClientId)
		{
			if ((int)networkManager.LogLevel <= 1)
			{
				Debug.LogError((object)"Only the owner can invoke a ServerRpc that requires ownership!");
			}
		}
		else
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((WatcherAI)(object)target).LurkForVentServerRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_3689390864(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((WatcherAI)(object)target).LurkForVentClientRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_2539977706(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		if (rpcParams.Server.Receive.SenderClientId != target.OwnerClientId)
		{
			if ((int)networkManager.LogLevel <= 1)
			{
				Debug.LogError((object)"Only the owner can invoke a ServerRpc that requires ownership!");
			}
		}
		else
		{
			NetworkObjectReference netRef = default(NetworkObjectReference);
			reader.ReadValueSafe<NetworkObjectReference>(out netRef, default(FastBufferWriter.ForNetworkSerializable));
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((WatcherAI)(object)target).FoundVentServerRpc(netRef);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_4105927823(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			NetworkObjectReference netRef = default(NetworkObjectReference);
			reader.ReadValueSafe<NetworkObjectReference>(out netRef, default(FastBufferWriter.ForNetworkSerializable));
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((WatcherAI)(object)target).FoundVentClientRpc(netRef);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_3471276336(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		if (rpcParams.Server.Receive.SenderClientId != target.OwnerClientId)
		{
			if ((int)networkManager.LogLevel <= 1)
			{
				Debug.LogError((object)"Only the owner can invoke a ServerRpc that requires ownership!");
			}
		}
		else
		{
			int slamAmountServerRpc = default(int);
			ByteUnpacker.ReadValueBitPacked(reader, out slamAmountServerRpc);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((WatcherAI)(object)target).SetSlamAmountServerRpc(slamAmountServerRpc);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1062260565(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			int slamAmountClientRpc = default(int);
			ByteUnpacker.ReadValueBitPacked(reader, out slamAmountClientRpc);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((WatcherAI)(object)target).SetSlamAmountClientRpc(slamAmountClientRpc);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_560006404(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((WatcherAI)(object)target).ResetCurrentVentServerRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1286040701(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((WatcherAI)(object)target).ResetCurrentVentClientRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_4185082533(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((WatcherAI)(object)target).FinishAnimationServerRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1816476681(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((WatcherAI)(object)target).FinishAnimationClientRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	public override string __getTypeName()
	{
		return "WatcherAI";
	}
}
