using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DiversityRemastered.Misc;
using DiversityRemastered.Player;
using GameNetcodeStuff;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;
using Object = UnityEngine.Object;
using UnityEngine.AI;
using UnityEngine.Audio;

namespace DiversityRemastered.Monsters;

public class LongBoiAI : EnemyAI
{
	public PlayerControllerB hauntingPlayer;

	public AISearchRoutine searchForPlayers;

	public bool hauntingLocalPlayer = false;

	private float chaseTimer;

	private float stuckTimer;

	public GameObject[] outsideNodes;

	public NavMeshHit navHit;

	public MeshRenderer[] enemyMeshes;

	public AudioClip stepSFX;

	private bool switchedHauntingPlayer;

	private Coroutine switchHauntedPlayerCoroutine;

	public bool reachedApparatus = false;

	private float lurkingTime = 0f;

	public NavMeshPath path = new NavMeshPath();

	private bool meshesHidden = false;

	private List<bool> checkIfNotInLOS = new List<bool>();

	public Collider collider;

	private int contactAmount = 0;

	public Material enemyMaterial;

	public Transform enemyHead;

	public Transform lookposition;

	public AudioSource glitch;

	public GameObject scanNode;

	private bool isDisabled = false;

	public override void Start()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		((EnemyAI)this).Start();
		Init();
		if (!RoundManager.Instance.hasInitializedLevelRandomSeed)
		{
			RoundManager.Instance.InitializeRandomNumberGenerators();
		}
		outsideNodes = GameObject.FindGameObjectsWithTag("OutsideAINode");
		navHit = default(NavMeshHit);
	}

	private void Init()
	{
		base.agent.angularSpeed = 900f;
		base.agent.acceleration = 800f;
		AudioMixerGroup outputAudioMixerGroup = SoundManager.Instance.diageticMixer.FindMatchingGroups("SFX")[0];
		glitch.loop = true;
		glitch.outputAudioMixerGroup = outputAudioMixerGroup;
	}

	private void TargetPlayer()
	{
		if (isDisabled)
		{
			return;
		}
		Diversity.mls.LogDebug((object)"LOOKING FOR PLAYER!!!");
		float num = 1000f;
		PlayerControllerB val = null;
		List<PlayerControllerB> list = StartOfRound.Instance.allPlayerScripts.OrderBy((PlayerControllerB x) => Random.value).ToList();
		foreach (PlayerControllerB item in list)
		{
			if (item.insanityLevel < num && item.isPlayerControlled && !item.isPlayerDead && item.isInsideFactory)
			{
				num = item.insanityLevel;
				val = item;
			}
		}
		if ((Object)(object)val != (Object)null)
		{
			Diversity.mls.LogDebug((object)"PLAYER FOUND!!!");
			SetTargetPlayerServerRpc(val.playerClientId);
			if (switchHauntedPlayerCoroutine != null)
			{
				((MonoBehaviour)this).StopCoroutine(switchHauntedPlayerCoroutine);
			}
			switchHauntedPlayerCoroutine = ((MonoBehaviour)this).StartCoroutine(setSwitchingHauntingPlayer());
			if (!base.inSpecialAnimation && base.currentBehaviourStateIndex != 3 && base.currentBehaviourStateIndex != 2)
			{
				StopChasingPlayerServerRpc(hauntingPlayer.playerClientId, 1);
			}
			switchedHauntingPlayer = true;
		}
		else
		{
			Diversity.mls.LogDebug((object)"PLAYER NOT FOUND!!!");
			if (switchHauntedPlayerCoroutine != null)
			{
				((MonoBehaviour)this).StopCoroutine(switchHauntedPlayerCoroutine);
			}
			switchHauntedPlayerCoroutine = ((MonoBehaviour)this).StartCoroutine(setSwitchingHauntingPlayer());
			if (!base.inSpecialAnimation && base.currentBehaviourStateIndex != 3 && base.currentBehaviourStateIndex != 2)
			{
				((EnemyAI)this).SwitchToBehaviourServerRpc(1);
			}
			switchedHauntingPlayer = true;
		}
	}

	[ServerRpc(RequireOwnership = false)]
	private void SetTargetPlayerServerRpc(ulong id)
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
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				ServerRpcParams val2 = default(ServerRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(4243224564u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 4243224564u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				SetTargetPlayerClientRpc(id);
			}
		}
	}

	[ClientRpc]
	private void SetTargetPlayerClientRpc(ulong id)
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
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(3020015364u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 3020015364u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				PlayerControllerB val3 = StartOfRound.Instance.allPlayerScripts[id];
				hauntingPlayer = val3;
				Diversity.mls.LogDebug((object)$"Walker: Haunting player with playerClientId: {hauntingPlayer.playerClientId}; actualClientId: {hauntingPlayer.actualClientId} with name: {hauntingPlayer.playerUsername}");
				hauntingLocalPlayer = (Object)(object)GameNetworkManager.Instance.localPlayerController == (Object)(object)hauntingPlayer;
			}
		}
	}

	private IEnumerator setSwitchingHauntingPlayer()
	{
		yield return (object)new WaitForSeconds(30f);
		switchedHauntingPlayer = false;
		reachedApparatus = false;
	}

	public override void DoAIInterval()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (base.isEnemyDead || StartOfRound.Instance.allPlayersDead || isDisabled)
		{
			return;
		}
		((EnemyAI)this).DoAIInterval();
		if (!((NetworkBehaviour)this).IsOwner || (Object)(object)hauntingPlayer == (Object)null || base.currentBehaviourStateIndex != 1 || !hauntingPlayer.isInsideFactory)
		{
			return;
		}
		if (lurkingTime >= Random.Range(60f, 180f) * Mathf.Clamp(Configuration.walkerLurkTimeMultiplier.Value, 0.1f, 5f))
		{
			Vector3 val = FindPositionOutOfLOS();
			if (val != Vector3.zero)
			{
				Diversity.mls.LogDebug((object)"Found position! Teleporting!");
				base.agent.Warp(val);
				((MonoBehaviour)this).StartCoroutine(DelayTeleport(val));
			}
			else
			{
				Diversity.mls.LogError((object)"WALKER COULDN'T FIND A POSITION!");
			}
			lurkingTime = 0f;
		}
		else
		{
			lurkingTime += base.AIIntervalTime;
		}
	}

	private IEnumerator DelayTeleport(Vector3 pos)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		yield return (object)new WaitForSeconds(0.5f);
		if (contactAmount >= Mathf.Clamp(Configuration.walkerContactAmount.Value, 0, 5))
		{
			ResetContactAmountServerRpc();
			ChasePlayerServerRpc(hauntingPlayer.playerClientId, 3);
		}
		else
		{
			ChasePlayerServerRpc(hauntingPlayer.actualClientId, 2);
		}
	}

	public override void Update()
	{
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		((EnemyAI)this).Update();
		if (base.isEnemyDead || StartOfRound.Instance.allPlayersDead || isDisabled)
		{
			if (glitch.isPlaying)
			{
				glitch.Stop();
			}
			glitch.volume = 0f;
			if (!meshesHidden)
			{
				SkinnedMeshRenderer[] skinnedMeshRenderers = base.skinnedMeshRenderers;
				foreach (SkinnedMeshRenderer val in skinnedMeshRenderers)
				{
					((Renderer)val).enabled = false;
				}
				collider.enabled = false;
				meshesHidden = true;
			}
			return;
		}
		Vector3 velocity;
		if (((NetworkBehaviour)this).IsOwner)
		{
			if (!switchedHauntingPlayer && base.currentBehaviourStateIndex != 3 && base.currentBehaviourStateIndex != 2)
			{
				TargetPlayer();
			}
			velocity = base.agent.velocity;
			if (velocity.magnitude < 0.15f && stuckTimer > 8f && ((NetworkBehaviour)this).IsOwner)
			{
				if (base.movingTowardsTargetPlayer && Vector3.Distance(((Component)this).transform.position, ((Component)hauntingPlayer).transform.position) > 8f)
				{
					Diversity.mls.LogDebug((object)"Walker got stucked or can't reached his destination while chasing player!");
					StopChasingPlayerServerRpc(hauntingPlayer.playerClientId, 1);
				}
				else if (base.moveTowardsDestination)
				{
					Diversity.mls.LogDebug((object)"Walker got stucked or can't reached his destination!");
					StopChasingPlayerServerRpc(hauntingPlayer.playerClientId, 1);
				}
			}
			if (!((Behaviour)base.agent).enabled)
			{
				Diversity.mls.LogDebug((object)"Enabling walker agent!");
				((Behaviour)base.agent).enabled = true;
			}
		}
		else if (((Behaviour)base.agent).enabled)
		{
			Diversity.mls.LogDebug((object)"Disabling walker agent!");
			((Behaviour)base.agent).enabled = false;
		}
		if ((base.currentBehaviourStateIndex == 1 && !meshesHidden) || isDisabled)
		{
			SkinnedMeshRenderer[] skinnedMeshRenderers2 = base.skinnedMeshRenderers;
			foreach (SkinnedMeshRenderer val2 in skinnedMeshRenderers2)
			{
				((Renderer)val2).enabled = false;
			}
			collider.enabled = false;
			meshesHidden = true;
			scanNode.SetActive(false);
			Diversity.mls.LogDebug((object)"Hiding mesh!");
		}
		else if (base.currentBehaviourStateIndex != 1 && meshesHidden)
		{
			SkinnedMeshRenderer[] skinnedMeshRenderers3 = base.skinnedMeshRenderers;
			foreach (SkinnedMeshRenderer val3 in skinnedMeshRenderers3)
			{
				((Renderer)val3).enabled = true;
			}
			collider.enabled = true;
			meshesHidden = false;
			scanNode.SetActive(true);
			Diversity.mls.LogDebug((object)"Revealing mesh!");
		}
		float num = Vector3.Distance(((Component)this).transform.position, ((Component)StartOfRound.Instance.localPlayerController).transform.position);
		float num2 = 1f;
		if (hauntingLocalPlayer)
		{
			num2 = Mathf.Clamp01((-1f * num + 7f) / 3f);
		}
		if (base.movingTowardsTargetPlayer)
		{
			chaseTimer += Time.deltaTime;
		}
		else
		{
			chaseTimer = 0f;
		}
		velocity = base.agent.velocity;
		if (velocity.magnitude < 0.15f && (base.currentBehaviourStateIndex == 2 || base.currentBehaviourStateIndex == 3))
		{
			stuckTimer += Time.deltaTime;
		}
		else
		{
			stuckTimer = 0f;
		}
		if (hauntingLocalPlayer && num2 > 0.1f && (base.currentBehaviourStateIndex == 2 || base.currentBehaviourStateIndex == 3) && IsSeenByLocalPlayer() && !hauntingPlayer.isPlayerDead)
		{
			hauntingPlayer.JumpToFearLevel(num2, true);
			DiversityManager.fullscreenPass2.fullscreenPassMaterial.SetFloat("_intensity", num2 * 2f);
			((Component)StartOfRound.Instance.localPlayerController).GetComponent<PlayerRevamp>().insaneMultiplier += 0.02f * Time.deltaTime;
		}
		else if (!hauntingLocalPlayer && (base.currentBehaviourStateIndex == 2 || base.currentBehaviourStateIndex == 3) && IsSeenByLocalPlayer() && !StartOfRound.Instance.localPlayerController.isPlayerDead)
		{
			DiversityManager.fullscreenPass2.fullscreenPassMaterial.SetFloat("_intensity", 0.1f);
			((Component)StartOfRound.Instance.localPlayerController).GetComponent<PlayerRevamp>().insaneMultiplier += 0.01f * Time.deltaTime;
		}
		else
		{
			DiversityManager.fullscreenPass2.fullscreenPassMaterial.SetFloat("_intensity", 0f);
		}
		if (StartOfRound.Instance.localPlayerController.isPlayerDead)
		{
			DiversityManager.fullscreenPass2.fullscreenPassMaterial.SetFloat("_intensity", 0f);
		}
		if (hauntingLocalPlayer && num2 > 0f && (base.currentBehaviourStateIndex == 2 || base.currentBehaviourStateIndex == 3) && IsSeenByLocalPlayer() && !hauntingPlayer.isPlayerDead)
		{
			if (!glitch.isPlaying)
			{
				glitch.time = Random.Range(0f, glitch.clip.length);
				glitch.Play();
			}
			glitch.volume = num2 * 0.5f;
		}
		else if (!hauntingLocalPlayer && (base.currentBehaviourStateIndex == 2 || base.currentBehaviourStateIndex == 3) && IsSeenByLocalPlayer() && !StartOfRound.Instance.localPlayerController.isPlayerDead)
		{
			if (!glitch.isPlaying)
			{
				glitch.time = Random.Range(0f, glitch.clip.length);
				glitch.Play();
			}
			glitch.volume = 0.05f;
		}
		else
		{
			if (glitch.isPlaying)
			{
				glitch.Stop();
			}
			glitch.volume = 0f;
		}
		switch (base.currentBehaviourStateIndex)
		{
		case 0:
			base.agent.speed = 0f;
			base.creatureAnimator.speed = 1f;
			base.creatureAnimator.SetBool("walk", false);
			break;
		case 1:
			base.agent.speed = 0f;
			base.creatureAnimator.speed = 1f;
			base.creatureAnimator.SetBool("walk", false);
			break;
		case 2:
			base.agent.speed = 3.75f;
			base.creatureAnimator.speed = 1.25f;
			base.creatureAnimator.SetBool("walk", true);
			break;
		case 3:
			base.agent.speed = 5.25f;
			base.creatureAnimator.speed = 1.75f;
			base.creatureAnimator.SetBool("walk", true);
			break;
		}
		((Renderer)base.skinnedMeshRenderers[0]).materials[0].SetFloat("_Distance", num2);
		((Renderer)base.skinnedMeshRenderers[0]).materials[1].SetFloat("_Distance", num2);
		if (!base.isEnemyDead)
		{
			_ = StartOfRound.Instance.allPlayersDead;
		}
	}

	public void OnCollideWithDoor(InteractTrigger trigger)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Diversity.mls.LogDebug((object)"Door found!");
		NetworkObject component = ((Component)((Component)trigger).transform.parent.parent.parent).GetComponent<NetworkObject>();
		if (!((Object)(object)component))
		{
			Diversity.mls.LogDebug((object)"Door not found!!!");
		}
		else if (((NetworkBehaviour)this).IsOwner)
		{
			BashDoorServerRpc((component));
		}
	}

	[ServerRpc(RequireOwnership = true)]
	public void BashDoorServerRpc(NetworkObjectReference netObjRef)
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
			FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(879279859u, val2, (RpcDelivery)0);
			val.WriteValueSafe<NetworkObjectReference>(ref netObjRef, default(FastBufferWriter.ForNetworkSerializable));
			((NetworkBehaviour)this).__endSendServerRpc(ref val, 879279859u, val2, (RpcDelivery)0);
		}
		if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
		{
			((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
			BashDoorClientRpc(netObjRef);
		}
	}

	[ClientRpc]
	public void BashDoorClientRpc(NetworkObjectReference netObjRef)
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
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
		{
			ClientRpcParams val2 = default(ClientRpcParams);
			FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(3749234884u, val2, (RpcDelivery)0);
			val.WriteValueSafe<NetworkObjectReference>(ref netObjRef, default(FastBufferWriter.ForNetworkSerializable));
			((NetworkBehaviour)this).__endSendClientRpc(ref val, 3749234884u, val2, (RpcDelivery)0);
		}
		if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 || (!networkManager.IsClient && !networkManager.IsHost))
		{
			return;
		}
		((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
		try
		{
			BashDoor(netObjRef);
			base.enemyType.doorSpeedMultiplier = 0f;
		}
		catch (Exception ex)
		{
			Diversity.mls.LogDebug((object)("Door structure not vanilla! Opening it normally instead!\n\n Reason: " + ex));
			base.enemyType.doorSpeedMultiplier = 1f;
		}
	}

	public void BashDoor(NetworkObjectReference netObjRef)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		Diversity.mls.LogDebug((object)"Entering door!");
		NetworkObject val = default(NetworkObject);
		if (!netObjRef.TryGet(out val, (NetworkManager)null))
		{
			return;
		}
		Diversity.mls.LogDebug((object)"NetworkObject found!");
		Transform val2 = null;
		foreach (Transform item in ((Component)val).transform)
		{
			Transform val3 = item;
			if (((Object)((Component)val3).gameObject).name.Contains("SteelDoor"))
			{
				val2 = val3.Find("DoorMesh");
			}
		}
		if (!((Object)(object)val2))
		{
			return;
		}
		Diversity.mls.LogDebug((object)"doorMesh found!");
		Transform val4 = val2.Find("Cube");
		if (!((Object)(object)val4))
		{
			return;
		}
		Diversity.mls.LogDebug((object)"cube found!");
		Collider component = (Collider)(object)((Component)val4).gameObject.GetComponent<BoxCollider>();
		InteractTrigger component2 = ((Component)val4).gameObject.GetComponent<InteractTrigger>();
		Animator component3 = ((Component)val2).gameObject.GetComponent<Animator>();
		GameObject gameObject = ((Component)((Component)component).transform.parent.parent.Find("DoorFrame")).gameObject;
		if (((Object)(object)((Component)((Component)component).transform.parent).gameObject.GetComponent<Rigidbody>()) || component3.GetBool("Open"))
		{
			return;
		}
		Diversity.mls.LogDebug((object)"Bashing door!!");
		component2.interactable = false;
		((Behaviour)component3).enabled = false;
		BoxCollider[] components = ((Component)component).gameObject.GetComponents<BoxCollider>();
		DoorLock component4 = ((Component)component).gameObject.GetComponent<DoorLock>();
		if (((Object)(object)component4))
		{
			Diversity.mls.LogDebug((object)"Destroying door lock!");
			Object.Destroy((Object)(object)component4);
		}
		NavMeshObstacle component5 = ((Component)component).gameObject.GetComponent<NavMeshObstacle>();
		if (((Object)(object)component5))
		{
			Diversity.mls.LogDebug((object)"Destroying obstacle!");
			Object.Destroy((Object)(object)component5);
		}
		BoxCollider[] array = components;
		foreach (BoxCollider val5 in array)
		{
			if (!((Collider)val5).isTrigger)
			{
				val5.size = new Vector3(0.45f, 0.9f, 0.97f);
			}
		}
		((Component)component).gameObject.layer = 20;
		DiversitySoundManager.PlaySound(DiversitySoundManager.SoundType.DoorSlam, random: true, 1f, 1f, loop: false, ((Component)component).transform.position);
		Rigidbody val6 = ((Component)((Component)component).transform.parent).gameObject.AddComponent<Rigidbody>();
		val6.AddForce(((Component)this).transform.forward * 1000f);
		((MonoBehaviour)this).StartCoroutine(RemoveCollider(components, val6));
		PlayerControllerB[] allPlayerScripts = StartOfRound.Instance.allPlayerScripts;
		foreach (PlayerControllerB val7 in allPlayerScripts)
		{
			if (!val7.isPlayerDead && val7.isPlayerControlled)
			{
				float num = Vector3.Distance(((Component)component).transform.position, ((Component)val7).transform.position);
				Diversity.mls.LogDebug((object)("Distance: " + num));
				if (num <= 3f)
				{
					val7.KillPlayer(((Component)this).transform.forward * 50f, true, (CauseOfDeath)1, 0, default(Vector3));
				}
			}
		}
	}

	[ServerRpc(RequireOwnership = false)]
	public void ChasePlayerServerRpc(ulong id, int state)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				ServerRpcParams val2 = default(ServerRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(2431518388u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				BytePacker.WriteValueBitPacked(val, state);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 2431518388u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				ChasePlayerClientRpc(id, state);
			}
		}
	}

	[ClientRpc]
	public void ChasePlayerClientRpc(ulong id, int state)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				ClientRpcParams val2 = default(ClientRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(63742903u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				BytePacker.WriteValueBitPacked(val, state);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 63742903u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				PlayerControllerB val3 = StartOfRound.Instance.allPlayerScripts[id];
				((EnemyAI)this).SwitchToBehaviourState(state);
				((EnemyAI)this).SetMovingTowardsTargetPlayer(val3);
				base.moveTowardsDestination = true;
				base.movingTowardsTargetPlayer = true;
				Diversity.mls.LogDebug((object)$"Walker is chasing {val3.playerUsername} with state {state}");
			}
		}
	}

	[ServerRpc(RequireOwnership = false)]
	public void StopChasingPlayerServerRpc(ulong id, int state)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				ServerRpcParams val2 = default(ServerRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(1343119745u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				BytePacker.WriteValueBitPacked(val, state);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 1343119745u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				StopChasingPlayerClientRpc(id, state);
			}
		}
	}

	[ClientRpc]
	public void StopChasingPlayerClientRpc(ulong id, int state)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				ClientRpcParams val2 = default(ClientRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(3847256137u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				BytePacker.WriteValueBitPacked(val, state);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 3847256137u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				PlayerControllerB val3 = StartOfRound.Instance.allPlayerScripts[id];
				base.moveTowardsDestination = false;
				base.movingTowardsTargetPlayer = false;
				((EnemyAI)this).SwitchToBehaviourState(state);
				Diversity.mls.LogDebug((object)$"Walker stopped {val3.playerUsername} with state {state}");
			}
		}
	}

	public override void OnCollideWithPlayer(Collider other)
	{
		((EnemyAI)this).OnCollideWithPlayer(other);
		PlayerControllerB component = ((Component)other).gameObject.GetComponent<PlayerControllerB>();
		if (!((Object)(object)component != (Object)null) || !((NetworkBehaviour)this).IsOwner || component.isPlayerDead || !component.isPlayerControlled)
		{
			return;
		}
		PlayerRevamp component2 = ((Component)component).gameObject.GetComponent<PlayerRevamp>();
		if (!((Object)(object)component2))
		{
			return;
		}
		if (base.currentBehaviourStateIndex == 0)
		{
			Diversity.mls.LogDebug((object)"Touched a player in idle mode!");
		}
		else if (base.currentBehaviourStateIndex == 1)
		{
			Diversity.mls.LogDebug((object)"Touched a player in lurking mode!");
		}
		else if (base.currentBehaviourStateIndex == 2)
		{
			Diversity.mls.LogDebug((object)"Touched a player in haunting mode!");
			if (hauntingLocalPlayer && !component2.dressGirlHaunt)
			{
				DiversitySoundManager.PlaySoundBypass(DiversitySoundManager.SoundType.HeartBeat, random: false, 1f, 0f);
			}
			BlinkServerRpc(hauntingLocalPlayer);
			StopChasingPlayerServerRpc(hauntingPlayer.playerClientId, 1);
			IncreaseContactAmountServerRpc();
			AddInsanityToPlayerServerRpc(hauntingPlayer.playerClientId, 0.1f);
		}
		else if (base.currentBehaviourStateIndex == 3)
		{
			Diversity.mls.LogDebug((object)"Touched a player in aggressive mode!");
			Diversity.mls.LogDebug((object)"STARTING SEQUENCE!");
			StopChasingPlayerServerRpc(hauntingPlayer.playerClientId, 0);
			StartSequenceServerRpc(component.playerClientId);
			AddInsanityToPlayerServerRpc(hauntingPlayer.playerClientId, 0.4f);
			SetInAnimationServerRpc(component.playerClientId);
		}
	}

	[ServerRpc(RequireOwnership = false)]
	public void SetInAnimationServerRpc(ulong id)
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
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				ServerRpcParams val2 = default(ServerRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(1887146601u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 1887146601u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				SetInAnimationClientRpc(id);
			}
		}
	}

	[ClientRpc]
	public void SetInAnimationClientRpc(ulong id)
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
		if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
		{
			ClientRpcParams val2 = default(ClientRpcParams);
			FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(1009763319u, val2, (RpcDelivery)0);
			BytePacker.WriteValueBitPacked(val, id);
			((NetworkBehaviour)this).__endSendClientRpc(ref val, 1009763319u, val2, (RpcDelivery)0);
		}
		if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
		{
			((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
			PlayerControllerB val3 = StartOfRound.Instance.allPlayerScripts[id];
			if ((Object)(object)val3 != (Object)null)
			{
				base.inSpecialAnimationWithPlayer = val3;
				base.inSpecialAnimation = true;
				Diversity.mls.LogDebug((object)"Set in animation!");
			}
			else
			{
				base.inSpecialAnimationWithPlayer = null;
				base.inSpecialAnimation = false;
			}
		}
	}

	[ServerRpc(RequireOwnership = false)]
	public void IncreaseContactAmountServerRpc()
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
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(1145583245u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 1145583245u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				IncreaseContactAmountClientRpc();
			}
		}
	}

	[ClientRpc]
	public void IncreaseContactAmountClientRpc()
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
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(2384777435u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 2384777435u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				IncreaseContactAmount();
			}
		}
	}

	private void IncreaseContactAmount()
	{
		contactAmount++;
		Diversity.mls.LogDebug((object)"Increasing contact amount!");
	}

	[ServerRpc(RequireOwnership = false)]
	public void ResetContactAmountServerRpc()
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
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(3177965664u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 3177965664u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				ResetContactAmountClientRpc();
			}
		}
	}

	[ClientRpc]
	public void ResetContactAmountClientRpc()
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
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(4049376223u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 4049376223u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				contactAmount = 0;
				Diversity.mls.LogDebug((object)"Reseting contact amount!");
			}
		}
	}

	[ServerRpc(RequireOwnership = false)]
	public void StartSequenceServerRpc(ulong id)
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
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				ServerRpcParams val2 = default(ServerRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(3402565296u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 3402565296u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				StartSequenceClientRpc(id);
			}
		}
	}

	[ClientRpc]
	public void StartSequenceClientRpc(ulong id)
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
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(3923134098u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 3923134098u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				((MonoBehaviour)this).StartCoroutine(StartSequence(id));
			}
		}
	}

	[ServerRpc(RequireOwnership = false)]
	public void BlinkServerRpc(bool ignore = false)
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
		if (networkManager != null && networkManager.IsListening)
		{
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				ServerRpcParams val2 = default(ServerRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(1068302474u, val2, (RpcDelivery)0);
				val.WriteValueSafe<bool>(ref ignore, default(FastBufferWriter.ForPrimitives));
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 1068302474u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				BlinkClientRpc(ignore);
			}
		}
	}

	[ClientRpc]
	public void BlinkClientRpc(bool ignore = false)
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
			FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(1593875417u, val2, (RpcDelivery)0);
			val.WriteValueSafe<bool>(ref ignore, default(FastBufferWriter.ForPrimitives));
			((NetworkBehaviour)this).__endSendClientRpc(ref val, 1593875417u, val2, (RpcDelivery)0);
		}
		if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
		{
			((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
			if (IsSeenByLocalPlayer() && !ignore)
			{
				((MonoBehaviour)this).StartCoroutine(DiversityManager.Blink());
				Diversity.mls.LogDebug((object)"Blinking on local client!");
			}
			else if (ignore)
			{
				((MonoBehaviour)this).StartCoroutine(DiversityManager.Blink());
				Diversity.mls.LogDebug((object)"Blinking on local client!");
			}
		}
	}

	public IEnumerator StartSequence(ulong id)
	{
		PlayerControllerB playerControllerB = StartOfRound.Instance.allPlayerScripts[id];
		PlayerRevamp revamp = ((Component)playerControllerB).gameObject.GetComponent<PlayerRevamp>();
		GameObject decal = ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/walker/Decal/HoleDecal.prefab");
		Object.Instantiate<GameObject>(decal, ((Component)playerControllerB).transform.position, Quaternion.Euler(90f, 0f, 0f));
		playerControllerB.sourcesCausingSinking++;
		playerControllerB.sinkingSpeedMultiplier = 0.1f;
		playerControllerB.inAnimationWithEnemy = (EnemyAI)(object)this;
		revamp.sinkingFromWalker = true;
		revamp.forceLook = true;
		revamp.forceLookPosition = enemyHead.position;
		playerControllerB.isMovementHindered = 1;
		playerControllerB.hinderedMultiplier = 100f;
		yield return (object)new WaitForSeconds(9f);
		if (((NetworkBehaviour)this).IsOwner)
		{
			StartOfRoundRevamp.Instance.TeleportToStairsServerRpc(playerControllerB.playerClientId);
			Diversity.mls.LogDebug((object)"Teleporting to stairs!");
		}
		playerControllerB.sourcesCausingSinking--;
		playerControllerB.sinkingSpeedMultiplier = 0f;
		playerControllerB.inAnimationWithEnemy = null;
		revamp.forceLook = false;
		revamp.forceLookPosition = Vector3.zero;
		base.inSpecialAnimationWithPlayer = null;
		base.inSpecialAnimation = false;
		revamp.sinkingFromWalker = false;
		playerControllerB.isMovementHindered = 0;
		playerControllerB.hinderedMultiplier = 0f;
		if (((NetworkBehaviour)this).IsOwner)
		{
			BlinkServerRpc();
			StopChasingPlayerServerRpc(playerControllerB.playerClientId, 1);
		}
		isDisabled = true;
	}

	public bool CanReachDestination(Vector3 pos, NavMeshPath path)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (base.agent.CalculatePath(pos, path))
		{
			return true;
		}
		return false;
	}

	private bool IsSeenByLocalPlayer()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		return StartOfRound.Instance.localPlayerController.HasLineOfSightToPosition(((Component)this).transform.position, 45f, 60, -1f) || StartOfRound.Instance.localPlayerController.HasLineOfSightToPosition(enemyHead.position, 45f, 60, -1f) || StartOfRound.Instance.localPlayerController.HasLineOfSightToPosition(lookposition.position, 45f, 60, -1f);
	}

	public void PlayFootStep()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (base.currentBehaviourStateIndex != 2 && base.currentBehaviourStateIndex != 3)
		{
			return;
		}
		if (hauntingLocalPlayer)
		{
			if (IsSeenByLocalPlayer())
			{
				DiversitySoundManager.PlaySound(DiversitySoundManager.SoundType.WalkerFootStep, random: true, 1f, 0f, loop: false, ((Component)this).transform.position, 7f);
			}
		}
		else
		{
			DiversitySoundManager.PlaySound(DiversitySoundManager.SoundType.WalkerFootStep, random: true, 1f, 0f, loop: false, ((Component)this).transform.position);
		}
	}

	[ServerRpc(RequireOwnership = false)]
	public void AddInsanityToPlayerServerRpc(ulong id, float insanity)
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
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(514850034u, val2, (RpcDelivery)0);
				BytePacker.WriteValueBitPacked(val, id);
				val.WriteValueSafe<float>(ref insanity, default(FastBufferWriter.ForPrimitives));
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 514850034u, val2, (RpcDelivery)0);
			}
			if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
				AddInsanityToPlayerClientRpc(id, insanity);
			}
		}
	}

	[ClientRpc]
	public void AddInsanityToPlayerClientRpc(ulong id, float insanity)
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
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		if ((int)((NetworkBehaviour)this).__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
		{
			ClientRpcParams val2 = default(ClientRpcParams);
			FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(2488043879u, val2, (RpcDelivery)0);
			BytePacker.WriteValueBitPacked(val, id);
			val.WriteValueSafe<float>(ref insanity, default(FastBufferWriter.ForPrimitives));
			((NetworkBehaviour)this).__endSendClientRpc(ref val, 2488043879u, val2, (RpcDelivery)0);
		}
		if ((int)((NetworkBehaviour)this).__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
		{
			((NetworkBehaviour)this).__rpc_exec_stage = (__RpcExecStage)0;
			PlayerControllerB val3 = StartOfRound.Instance.allPlayerScripts[id];
			PlayerRevamp component = ((Component)val3).gameObject.GetComponent<PlayerRevamp>();
			if (((Object)(object)component))
			{
				component.insaneMultiplier += insanity;
				Diversity.mls.LogDebug((object)$"Adding {insanity} insanity to {val3.playerUsername}!");
			}
		}
	}

	private Vector3 FindPositionOutOfLOS(float maxDistance = 50f)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		Vector3 right = ((Component)this).transform.right;
		float num = Vector3.Distance(((Component)this).transform.position, ((Component)hauntingPlayer).transform.position);
		List<GameObject> list = base.allAINodes.OrderBy((GameObject x) => Random.value).ToList();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			for (int num3 = 0; num3 < StartOfRound.Instance.allPlayerScripts.Length; num3++)
			{
				if (Vector3.Distance(((Component)StartOfRound.Instance.allPlayerScripts[num3].gameplayCamera).transform.position, list[num2].transform.position) <= maxDistance)
				{
					Diversity.mls.LogDebug((object)Physics.Linecast(((Component)StartOfRound.Instance.allPlayerScripts[num3].gameplayCamera).transform.position, list[num2].transform.position, StartOfRound.Instance.collidersAndRoomMaskAndDefault));
					checkIfNotInLOS.Add(Physics.Linecast(((Component)StartOfRound.Instance.allPlayerScripts[num3].gameplayCamera).transform.position, list[num2].transform.position, StartOfRound.Instance.collidersAndRoomMaskAndDefault));
				}
			}
			if (!checkIfNotInLOS.ToList().Contains(item: false) && checkIfNotInLOS.ToList().Count > 0)
			{
				Diversity.mls.LogDebug((object)$"Found position with AI nodes within {maxDistance} units.");
				return RoundManager.Instance.GetNavMeshPosition(list[num2].transform.position, navHit, 5f, -1);
			}
			checkIfNotInLOS.Clear();
		}
		return Vector3.zero;
	}

	public IEnumerator RemoveCollider(BoxCollider[] colliders, Rigidbody rb)
	{
		yield return (object)new WaitForSeconds(3f);
		rb.isKinematic = true;
		foreach (BoxCollider collider in colliders)
		{
			if (!((Collider)collider).isTrigger)
			{
				((Component)collider).gameObject.transform.localScale = Vector3.zero;
				collider.size = Vector3.zero;
				((Collider)collider).enabled = false;
			}
		}
	}

	public override void __initializeVariables()
	{
		((EnemyAI)this).__initializeVariables();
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
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected O, but got Unknown
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Expected O, but got Unknown
		((NetworkBehaviour)this).__registerRpc(4243224564u, new RpcReceiveHandler(__rpc_handler_4243224564), "SetTargetPlayerServerRpc");
		((NetworkBehaviour)this).__registerRpc(3020015364u, new RpcReceiveHandler(__rpc_handler_3020015364), "SetTargetPlayerClientRpc");
		((NetworkBehaviour)this).__registerRpc(879279859u, new RpcReceiveHandler(__rpc_handler_879279859), "BashDoorServerRpc");
		((NetworkBehaviour)this).__registerRpc(3749234884u, new RpcReceiveHandler(__rpc_handler_3749234884), "BashDoorClientRpc");
		((NetworkBehaviour)this).__registerRpc(2431518388u, new RpcReceiveHandler(__rpc_handler_2431518388), "ChasePlayerServerRpc");
		((NetworkBehaviour)this).__registerRpc(63742903u, new RpcReceiveHandler(__rpc_handler_63742903), "ChasePlayerClientRpc");
		((NetworkBehaviour)this).__registerRpc(1343119745u, new RpcReceiveHandler(__rpc_handler_1343119745), "StopChasingPlayerServerRpc");
		((NetworkBehaviour)this).__registerRpc(3847256137u, new RpcReceiveHandler(__rpc_handler_3847256137), "StopChasingPlayerClientRpc");
		((NetworkBehaviour)this).__registerRpc(1887146601u, new RpcReceiveHandler(__rpc_handler_1887146601), "SetInAnimationServerRpc");
		((NetworkBehaviour)this).__registerRpc(1009763319u, new RpcReceiveHandler(__rpc_handler_1009763319), "SetInAnimationClientRpc");
		((NetworkBehaviour)this).__registerRpc(1145583245u, new RpcReceiveHandler(__rpc_handler_1145583245), "IncreaseContactAmountServerRpc");
		((NetworkBehaviour)this).__registerRpc(2384777435u, new RpcReceiveHandler(__rpc_handler_2384777435), "IncreaseContactAmountClientRpc");
		((NetworkBehaviour)this).__registerRpc(3177965664u, new RpcReceiveHandler(__rpc_handler_3177965664), "ResetContactAmountServerRpc");
		((NetworkBehaviour)this).__registerRpc(4049376223u, new RpcReceiveHandler(__rpc_handler_4049376223), "ResetContactAmountClientRpc");
		((NetworkBehaviour)this).__registerRpc(3402565296u, new RpcReceiveHandler(__rpc_handler_3402565296), "StartSequenceServerRpc");
		((NetworkBehaviour)this).__registerRpc(3923134098u, new RpcReceiveHandler(__rpc_handler_3923134098), "StartSequenceClientRpc");
		((NetworkBehaviour)this).__registerRpc(1068302474u, new RpcReceiveHandler(__rpc_handler_1068302474), "BlinkServerRpc");
		((NetworkBehaviour)this).__registerRpc(1593875417u, new RpcReceiveHandler(__rpc_handler_1593875417), "BlinkClientRpc");
		((NetworkBehaviour)this).__registerRpc(514850034u, new RpcReceiveHandler(__rpc_handler_514850034), "AddInsanityToPlayerServerRpc");
		((NetworkBehaviour)this).__registerRpc(2488043879u, new RpcReceiveHandler(__rpc_handler_2488043879), "AddInsanityToPlayerClientRpc");
		((EnemyAI)this).__initializeRpcs();
	}

	private static void __rpc_handler_4243224564(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong targetPlayerServerRpc = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out targetPlayerServerRpc);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((LongBoiAI)(object)target).SetTargetPlayerServerRpc(targetPlayerServerRpc);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_3020015364(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong targetPlayerClientRpc = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out targetPlayerClientRpc);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((LongBoiAI)(object)target).SetTargetPlayerClientRpc(targetPlayerClientRpc);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_879279859(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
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
			NetworkObjectReference netObjRef = default(NetworkObjectReference);
			reader.ReadValueSafe<NetworkObjectReference>(out netObjRef, default(FastBufferWriter.ForNetworkSerializable));
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((LongBoiAI)(object)target).BashDoorServerRpc(netObjRef);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_3749234884(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			NetworkObjectReference netObjRef = default(NetworkObjectReference);
			reader.ReadValueSafe<NetworkObjectReference>(out netObjRef, default(FastBufferWriter.ForNetworkSerializable));
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((LongBoiAI)(object)target).BashDoorClientRpc(netObjRef);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_2431518388(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong id = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out id);
			int state = default(int);
			ByteUnpacker.ReadValueBitPacked(reader, out state);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((LongBoiAI)(object)target).ChasePlayerServerRpc(id, state);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_63742903(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong id = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out id);
			int state = default(int);
			ByteUnpacker.ReadValueBitPacked(reader, out state);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((LongBoiAI)(object)target).ChasePlayerClientRpc(id, state);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1343119745(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong id = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out id);
			int state = default(int);
			ByteUnpacker.ReadValueBitPacked(reader, out state);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((LongBoiAI)(object)target).StopChasingPlayerServerRpc(id, state);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_3847256137(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong id = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out id);
			int state = default(int);
			ByteUnpacker.ReadValueBitPacked(reader, out state);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((LongBoiAI)(object)target).StopChasingPlayerClientRpc(id, state);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1887146601(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong inAnimationServerRpc = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out inAnimationServerRpc);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((LongBoiAI)(object)target).SetInAnimationServerRpc(inAnimationServerRpc);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1009763319(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			ulong inAnimationClientRpc = default(ulong);
			ByteUnpacker.ReadValueBitPacked(reader, out inAnimationClientRpc);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((LongBoiAI)(object)target).SetInAnimationClientRpc(inAnimationClientRpc);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1145583245(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((LongBoiAI)(object)target).IncreaseContactAmountServerRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_2384777435(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((LongBoiAI)(object)target).IncreaseContactAmountClientRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_3177965664(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((LongBoiAI)(object)target).ResetContactAmountServerRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_4049376223(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((LongBoiAI)(object)target).ResetContactAmountClientRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_3402565296(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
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
			((LongBoiAI)(object)target).StartSequenceServerRpc(id);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_3923134098(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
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
			((LongBoiAI)(object)target).StartSequenceClientRpc(id);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1068302474(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			bool ignore = default(bool);
			reader.ReadValueSafe<bool>(out ignore, default(FastBufferWriter.ForPrimitives));
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((LongBoiAI)(object)target).BlinkServerRpc(ignore);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1593875417(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			bool ignore = default(bool);
			reader.ReadValueSafe<bool>(out ignore, default(FastBufferWriter.ForPrimitives));
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((LongBoiAI)(object)target).BlinkClientRpc(ignore);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_514850034(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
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
			float insanity = default(float);
			reader.ReadValueSafe<float>(out insanity, default(FastBufferWriter.ForPrimitives));
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((LongBoiAI)(object)target).AddInsanityToPlayerServerRpc(id, insanity);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_2488043879(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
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
			float insanity = default(float);
			reader.ReadValueSafe<float>(out insanity, default(FastBufferWriter.ForPrimitives));
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((LongBoiAI)(object)target).AddInsanityToPlayerClientRpc(id, insanity);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	public override string __getTypeName()
	{
		return "LongBoiAI";
	}
}
