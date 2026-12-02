using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DiversityRemastered.Misc;
using DiversityRemastered.ScriptableObjects;
using GameNetcodeStuff;
using Unity.Netcode;
using Unity.Netcode.Samples;
using UnityEngine;
using Random = UnityEngine.Random;
using Object = UnityEngine.Object;
using UnityEngine.AI;
using UnityEngine.Audio;

namespace DiversityRemastered.Monsters;

public class DiversityAI : NetworkBehaviour
{
	[Header("Enemy Properties")]
	public string enemyName;

	public string description;

	public bool descOnScanNode = false;

	public DiversityEnemy diversityEnemy;

	[HideInInspector]
	public int enemyId = 0;

	[Space(3f)]
	public ScanNodeProperties scannableNode;

	public bool autoSetupScanNode = true;

	[Space(3f)]
	public Animator enemyAnimator;

	public MeshRenderer[] meshRenderers;

	public SkinnedMeshRenderer[] skinnedMeshRenderers;

	private AICollisionDetection[] collisionScripts;

	public Collider[] colliders;

	[Space(3f)]
	public AreaType area;

	[Header("Enemy View")]
	public Transform viewPoint;

	public bool canSee = true;

	[HideInInspector]
	public bool lookForPlayers = true;

	public bool automaticFocusBehaviour = true;

	[HideInInspector]
	public bool isFocused = false;

	[Range(0f, 360f)]
	public float viewAngle = 70f;

	public float viewDistance = 30f;

	public bool globalAngle = false;

	[Range(0.1f, 1f)]
	public float viewUpdateInterval = 0.1f;

	public LayerMask targetMask;

	public LayerMask obstacleMask;

	public bool fogBypass = false;

	public bool nightVision = false;

	[Range(0f, 1f)]
	public float nightVisionIntensity = 1f;

	[Space(3f)]
	public bool automaticAlert = true;

	public float timeToBeAlerted;

	[HideInInspector]
	public float alertTime;

	public float alertTimeBeforeChasing;

	[HideInInspector]
	public float currentAlertTime;

	[HideInInspector]
	public float currentTimeToBeAlerted;

	[HideInInspector]
	public bool isAlerted = false;

	[Space(3f)]
	public bool invincible = false;

	public int health = 3;

	[HideInInspector]
	public bool isDead = false;

	[Header("AI")]
	public NavMeshAgent agent;

	public bool usesNavMesh;

	[HideInInspector]
	public NavMeshPath path;

	[Range(0.1f, 120f)]
	public float AiInterval = 1f;

	[HideInInspector]
	public float currentAiInterval = 0f;

	[HideInInspector]
	public GameObject[] nodes;

	private float timeSinceSpawned = 0f;

	[HideInInspector]
	public bool isCurrentlyOutside;

	[HideInInspector]
	public Vector3 currentTarget;

	[HideInInspector]
	public PlayerControllerB targetPlayer;

	[HideInInspector]
	public Transform targetObject;

	[HideInInspector]
	public Vector3 targetPosition = Vector3.zero;

	[HideInInspector]
	public PlayerControllerB closestPlayer = null;

	[HideInInspector]
	public bool chasingPlayer = false;

	[HideInInspector]
	public float chaseTime = 0f;

	[HideInInspector]
	private float currentChaseInterval = 0f;

	public virtual void Awake()
	{
		collisionScripts = ((Component)this).GetComponentsInChildren<AICollisionDetection>();
		AICollisionDetection[] array = collisionScripts;
		foreach (AICollisionDetection aICollisionDetection in array)
		{
			aICollisionDetection.mainScript = this;
		}
		AudioMixerGroup outputAudioMixerGroup = SoundManager.Instance.diageticMixer.FindMatchingGroups("SFX")[0];
		AudioSource[] componentsInChildren = ((Component)this).GetComponentsInChildren<AudioSource>();
		foreach (AudioSource val in componentsInChildren)
		{
			val.spatialBlend = 1f;
			val.dopplerLevel = 0f;
			val.spread = 70f;
			val.reverbZoneMix = 1f;
			val.outputAudioMixerGroup = outputAudioMixerGroup;
		}
	}

	public virtual void Start()
	{
		if (autoSetupScanNode)
		{
			scannableNode.headerText = ((Object)this).name;
			if (descOnScanNode)
			{
				scannableNode.subText = description;
			}
			scannableNode.nodeType = 1;
			scannableNode.maxRange = 8;
			scannableNode.minRange = 1;
		}
		switch (area)
		{
		case AreaType.Outside:
			nodes = GameObject.FindGameObjectsWithTag("OutsideAINode");
			break;
		case AreaType.Inside:
			nodes = GameObject.FindGameObjectsWithTag("AINode");
			break;
		case AreaType.All:
			nodes = GameObject.FindGameObjectsWithTag("OutsideAINode").Union(GameObject.FindGameObjectsWithTag("AINode")).ToArray();
			break;
		default:
			nodes = GameObject.FindGameObjectsWithTag("AINode");
			break;
		}
		if (canSee)
		{
			((MonoBehaviour)this).StartCoroutine(FindClosestPlayer(Mathf.Clamp(viewUpdateInterval, 0.1f, 1f)));
		}
	}

	public virtual void Update()
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		currentAiInterval += Time.deltaTime;
		timeSinceSpawned += Time.deltaTime;
		if (currentAiInterval >= AiInterval)
		{
			currentAiInterval = 0f;
			DoAiInterval();
		}
		if ((Object)(object)closestPlayer != (Object)null && automaticAlert)
		{
			if (!isAlerted && !chasingPlayer)
			{
				currentTimeToBeAlerted += Time.deltaTime;
				if (currentTimeToBeAlerted >= timeToBeAlerted)
				{
					currentTimeToBeAlerted = 0f;
					isAlerted = true;
					if (usesNavMesh)
					{
						SetTarget(((Component)closestPlayer).transform.position);
					}
				}
			}
			else if (isAlerted && !chasingPlayer)
			{
				alertTime += Time.deltaTime;
				if (alertTime >= alertTimeBeforeChasing)
				{
					alertTime = 0f;
					isAlerted = false;
					if (usesNavMesh)
					{
						SetTarget(targetPlayer);
					}
					else
					{
						chasingPlayer = true;
					}
				}
			}
		}
		if (!chasingPlayer || !automaticAlert)
		{
			return;
		}
		if (automaticFocusBehaviour)
		{
			isFocused = true;
		}
		currentChaseInterval += Time.deltaTime;
		if (!(currentChaseInterval >= 8f))
		{
			return;
		}
		currentChaseInterval = 0f;
		if (!IsPlayerVisible(targetPlayer))
		{
			chasingPlayer = false;
			if (usesNavMesh)
			{
				StopMovement();
			}
		}
	}

	public virtual void OnHit(PlayerControllerB player, int damage, AICollisionDetection source)
	{
		Diversity.mls.LogDebug((object)$"{enemyName} was hit by {player}! Source: {source.sourceName} | Recieve damage: {source.recieveDamage}");
		if (source.recieveDamage)
		{
			if (!invincible && health > 0 && !isDead)
			{
				Mathf.Max(0, health - damage);
			}
			if (health == 0 && !isDead)
			{
				OnDeath();
			}
		}
	}

	public virtual void OnSpawn()
	{
		Diversity.mls.LogDebug((object)(enemyName + " spawned!"));
	}

	public virtual void OnPlayerCollide(PlayerControllerB player, AICollisionDetection source)
	{
		Diversity.mls.LogDebug((object)(enemyName + " collided with " + player.playerUsername + "! Source: " + source.sourceName));
	}

	public virtual void OnDeath()
	{
		if (!invincible)
		{
			isDead = true;
		}
		Diversity.mls.LogDebug((object)(enemyName + " is dead!"));
	}

	public virtual void DoAiInterval()
	{
		Diversity.mls.LogDebug((object)(enemyName + " is doing AI interval!"));
	}

	[ServerRpc]
	public void ChangeCollidersStateServerRpc(bool state)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Invalid comparison between Unknown and I4
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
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
		if ((int)base.__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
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
			FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(2774322861u, val2, (RpcDelivery)0);
			val.WriteValueSafe<bool>(ref state, default(FastBufferWriter.ForPrimitives));
			((NetworkBehaviour)this).__endSendServerRpc(ref val, 2774322861u, val2, (RpcDelivery)0);
		}
		if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
		{
			base.__rpc_exec_stage = (__RpcExecStage)0;
			ChangeCollidersStateClientRpc(state);
		}
	}

	[ClientRpc]
	public void ChangeCollidersStateClientRpc(bool state)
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
			if ((int)base.__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				ClientRpcParams val2 = default(ClientRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(2931862506u, val2, (RpcDelivery)0);
				val.WriteValueSafe<bool>(ref state, default(FastBufferWriter.ForPrimitives));
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 2931862506u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				ChangeCollidersState(state);
			}
		}
	}

	public void ChangeCollidersState(bool state)
	{
		Collider[] array = colliders;
		foreach (Collider val in array)
		{
			val.enabled = state;
		}
		Diversity.mls.LogDebug((object)$"Setting '{enemyName}' colliders to: {state}.");
	}

	[ServerRpc]
	public void SyncTransformServerRpc(Vector3 position, Quaternion rotation)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Invalid comparison between Unknown and I4
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		if ((int)base.__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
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
			FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(2207041042u, val2, (RpcDelivery)0);
			val.WriteValueSafe(ref position);
			val.WriteValueSafe(ref rotation);
			((NetworkBehaviour)this).__endSendServerRpc(ref val, 2207041042u, val2, (RpcDelivery)0);
		}
		if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
		{
			base.__rpc_exec_stage = (__RpcExecStage)0;
			if (!((Object)(object)((Component)this).GetComponent<ClientNetworkTransform>()) && !((Object)(object)((Component)this).GetComponent<NetworkTransport>()))
			{
				SyncTransformClientRpc(position, rotation);
			}
		}
	}

	[ClientRpc]
	public void SyncTransformClientRpc(Vector3 position, Quaternion rotation)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			if ((int)base.__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				ClientRpcParams val2 = default(ClientRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(1143545499u, val2, (RpcDelivery)0);
				val.WriteValueSafe(ref position);
				val.WriteValueSafe(ref rotation);
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 1143545499u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				SyncTransform(position, rotation);
			}
		}
	}

	public void SyncTransform(Vector3 position, Quaternion rotation)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.position = position;
		((Component)this).transform.rotation = rotation;
	}

	public void ChangeAgentState(bool state)
	{
		if (usesNavMesh)
		{
			((Behaviour)agent).enabled = state;
		}
		Diversity.mls.LogDebug((object)$"Setting '{enemyName}' agent to: {state}.");
	}

	[ServerRpc]
	public void ChangeMeshesStateServerRpc(bool state)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Invalid comparison between Unknown and I4
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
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
		if ((int)base.__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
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
			FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(1224055936u, val2, (RpcDelivery)0);
			val.WriteValueSafe<bool>(ref state, default(FastBufferWriter.ForPrimitives));
			((NetworkBehaviour)this).__endSendServerRpc(ref val, 1224055936u, val2, (RpcDelivery)0);
		}
		if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
		{
			base.__rpc_exec_stage = (__RpcExecStage)0;
			ChangeMeshesStateClientRpc(state);
		}
	}

	[ClientRpc]
	public void ChangeMeshesStateClientRpc(bool state)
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
			if ((int)base.__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				ClientRpcParams val2 = default(ClientRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(1144661267u, val2, (RpcDelivery)0);
				val.WriteValueSafe<bool>(ref state, default(FastBufferWriter.ForPrimitives));
				((NetworkBehaviour)this).__endSendClientRpc(ref val, 1144661267u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				ChangeMeshesState(state);
			}
		}
	}

	public void ChangeMeshesState(bool state)
	{
		MeshRenderer[] array = meshRenderers;
		foreach (MeshRenderer val in array)
		{
			((Renderer)val).enabled = state;
		}
		SkinnedMeshRenderer[] array2 = skinnedMeshRenderers;
		foreach (SkinnedMeshRenderer val2 in array2)
		{
			((Renderer)val2).enabled = state;
		}
		Diversity.mls.LogDebug((object)$"Setting '{enemyName}' meshes to: {state}.");
	}

	public void SetTarget(PlayerControllerB player, bool moveToTarget = true)
	{
		targetPlayer = player;
		targetObject = null;
		if (moveToTarget)
		{
			MoveToTarget();
		}
	}

	public void SetTarget(Transform objectTransform, bool moveToTarget = true)
	{
		targetPlayer = null;
		targetObject = objectTransform;
		if (moveToTarget)
		{
			MoveToTarget();
		}
	}

	public void SetTarget(Vector3 position, bool moveToTarget = true)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		targetPlayer = null;
		targetObject = null;
		targetPosition = position;
		if (moveToTarget)
		{
			MoveToTarget();
		}
	}

	public void MoveToTarget()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (usesNavMesh)
		{
			if ((Object)(object)targetPlayer != (Object)null)
			{
				currentTarget = ((Component)targetPlayer).transform.position;
				chasingPlayer = true;
			}
			else if ((Object)(object)targetObject != (Object)null)
			{
				currentTarget = targetObject.position;
				chasingPlayer = false;
			}
			else
			{
				currentTarget = targetPosition;
				chasingPlayer = false;
			}
			agent.isStopped = false;
			Diversity.mls.LogDebug((object)$"{enemyName} started to move toward '{currentTarget}'.");
		}
	}

	public void StopMovement()
	{
		if (usesNavMesh)
		{
			agent.isStopped = true;
			Diversity.mls.LogDebug((object)(enemyName + " stopped moving."));
		}
	}

	public Vector3 FindRandomPosition(float range)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		return nodes.Where((GameObject x) => Vector3.Distance(((Component)this).transform.position, x.transform.position) <= range).ToArray()[Random.Range(0, nodes.Length)].transform.position;
	}

	private float GetPlayerVisibility(PlayerControllerB player, bool isFocused = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Invalid comparison between Unknown and I4
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		float num = Vector3.Distance(viewPoint.position, ((Component)player).transform.position);
		float num2 = 0f;
		float num3 = 0f;
		if (nightVisionIntensity < 1f || !nightVision)
		{
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			bool flag = !Physics.Linecast(viewPoint.position, ((Component)player).transform.position, StartOfRound.Instance.collidersAndRoomMaskAndDefault);
			bool flag2 = !Physics.Linecast(viewPoint.position, player.thisPlayerBody.position, StartOfRound.Instance.collidersAndRoomMaskAndDefault);
			bool flag3 = !Physics.Linecast(viewPoint.position, player.playerGlobalHead.position, StartOfRound.Instance.collidersAndRoomMaskAndDefault);
			foreach (Light light in DiversityAIManager.Instance.lights)
			{
				if (((Behaviour)light).enabled)
				{
					float num7 = Vector3.Distance(((Component)player).transform.position, ((Component)light).transform.position);
					if (!Physics.Linecast(((Component)light).transform.position, ((Component)player).transform.position, StartOfRound.Instance.collidersAndRoomMaskAndDefault) && flag && num7 <= light.range)
					{
						num4 += light.intensity / (num7 * num7) / light.intensity;
					}
					if (!Physics.Linecast(((Component)light).transform.position, player.thisPlayerBody.position, StartOfRound.Instance.collidersAndRoomMaskAndDefault) && flag2 && num7 <= light.range)
					{
						num5 += light.intensity / (num7 * num7) / light.intensity;
					}
					if (!Physics.Linecast(((Component)light).transform.position, player.playerGlobalHead.position, StartOfRound.Instance.collidersAndRoomMaskAndDefault) && flag3 && num7 <= light.range)
					{
						num6 += light.intensity / (num7 * num7) / light.intensity;
					}
				}
			}
			num2 = Mathf.Clamp01((num4 + num5 + num6) / 3f);
			if (isCurrentlyOutside)
			{
				float num8 = Mathf.Clamp(TimeOfDay.Instance.normalizedTimeOfDay, 0.6f, 1f).Remap(0.6f, 1f, 0f, 1f);
				num2 = Mathf.Clamp01(num2 + (1f - num8));
			}
		}
		else
		{
			num2 = Mathf.Lerp(num2, 1f, nightVisionIntensity);
		}
		if (!fogBypass)
		{
			if ((int)TimeOfDay.Instance.currentLevelWeather == 3 && isCurrentlyOutside)
			{
				num3 = 0.8f;
			}
			else
			{
				SteamValveHazard[] array = DiversityAIManager.Instance.valves.Where((SteamValveHazard x) => x.valveHasBurst && !x.valveHasBeenRepaired && Vector3.Distance(((Component)x).transform.position, viewPoint.position) < 30f).ToArray();
				SteamValveHazard[] array2 = array;
				foreach (SteamValveHazard val in array2)
				{
					Vector3 val2 = ((Component)val).transform.position - viewPoint.position;
					Vector3 val3 = ((Component)player).transform.position - viewPoint.position;
					Vector3 val4 = Vector3.Project(val2, val3);
					Vector3 val5 = viewPoint.position + val4;
					float num10 = Vector3.Distance(((Component)val).transform.position, val5);
					if (num10 <= val.currentFogSize)
					{
						num3 = 0.8f;
					}
				}
			}
		}
		else
		{
			num3 = 0f;
		}
		return isFocused ? Mathf.Clamp01(Mathf.Lerp(0f, num2 * (1f - num3 * 0.8f), num / viewDistance) + 0.5f) : Mathf.Lerp(0f, num2 * (1f - num3 * 0.8f), num / viewDistance);
	}

	public bool IsPlayerVisible(PlayerControllerB player)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		Collider[] array = Physics.OverlapSphere(viewPoint.position, viewDistance, (targetMask));
		PlayerControllerB val = default(PlayerControllerB);
		for (int i = 0; i < array.Length; i++)
		{
			Transform transform = ((Component)array[i]).transform;
			if (!(((Object)((Component)transform).gameObject).name == "PlayerPhysicsBox") || !((Component)transform.parent).TryGetComponent<PlayerControllerB>(out val) || !((Object)(object)player == (Object)(object)val))
			{
				continue;
			}
			Vector3 val2 = transform.position - ((Component)this).transform.position;
			Vector3 normalized = val2.normalized;
			if (Vector3.Angle(((Component)this).transform.forward, normalized) < viewAngle / 2f)
			{
				float num = Vector3.Distance(viewPoint.position, transform.position);
				if (!Physics.Raycast(viewPoint.position, normalized, num, (obstacleMask)) && Random.value <= GetPlayerVisibility(player, isFocused))
				{
					return true;
				}
			}
		}
		return false;
	}

	public PlayerControllerB[] FindVisiblePlayers()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		Collider[] array = Physics.OverlapSphere(viewPoint.position, viewDistance, (targetMask));
		List<PlayerControllerB> list = new List<PlayerControllerB>();
		PlayerControllerB val = default(PlayerControllerB);
		for (int i = 0; i < array.Length; i++)
		{
			Transform transform = ((Component)array[i]).transform;
			if (!(((Object)((Component)transform).gameObject).name == "PlayerPhysicsBox") || !((Component)transform.parent).TryGetComponent<PlayerControllerB>(out val))
			{
				continue;
			}
			Vector3 val2 = transform.position - ((Component)this).transform.position;
			Vector3 normalized = val2.normalized;
			if (Vector3.Angle(((Component)this).transform.forward, normalized) < viewAngle / 2f)
			{
				float num = Vector3.Distance(viewPoint.position, transform.position);
				if (!Physics.Raycast(viewPoint.position, normalized, num, (obstacleMask)) && Random.value <= GetPlayerVisibility(val))
				{
					list.Add(val);
				}
			}
		}
		return list.ToArray();
	}

	private IEnumerator FindClosestPlayer(float delay)
	{
		while (true)
		{
			yield return (object)new WaitForSeconds(chasingPlayer ? Mathf.Clamp(delay + 6f, 0f, 10f) : delay);
			if (!lookForPlayers)
			{
				continue;
			}
			float closestDistance = viewDistance;
			PlayerControllerB _player = null;
			bool playerInRange = false;
			PlayerControllerB[] allPlayerScripts = StartOfRound.Instance.allPlayerScripts;
			foreach (PlayerControllerB player in allPlayerScripts)
			{
				float distance = Vector3.Distance(viewPoint.position, ((Component)player).transform.position);
				if (distance <= viewDistance)
				{
					playerInRange = true;
					break;
				}
			}
			if (playerInRange)
			{
				PlayerControllerB[] array = FindVisiblePlayers();
				foreach (PlayerControllerB player2 in array)
				{
					float distance2 = Vector3.Distance(viewPoint.position, ((Component)player2).transform.position);
					if (distance2 < closestDistance)
					{
						closestDistance = distance2;
						_player = player2;
					}
				}
				closestPlayer = _player;
			}
			else
			{
				closestPlayer = null;
			}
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
		((NetworkBehaviour)this).__registerRpc(2774322861u, new RpcReceiveHandler(__rpc_handler_2774322861), "ChangeCollidersStateServerRpc");
		((NetworkBehaviour)this).__registerRpc(2931862506u, new RpcReceiveHandler(__rpc_handler_2931862506), "ChangeCollidersStateClientRpc");
		((NetworkBehaviour)this).__registerRpc(2207041042u, new RpcReceiveHandler(__rpc_handler_2207041042), "SyncTransformServerRpc");
		((NetworkBehaviour)this).__registerRpc(1143545499u, new RpcReceiveHandler(__rpc_handler_1143545499), "SyncTransformClientRpc");
		((NetworkBehaviour)this).__registerRpc(1224055936u, new RpcReceiveHandler(__rpc_handler_1224055936), "ChangeMeshesStateServerRpc");
		((NetworkBehaviour)this).__registerRpc(1144661267u, new RpcReceiveHandler(__rpc_handler_1144661267), "ChangeMeshesStateClientRpc");
		((NetworkBehaviour)this).__initializeRpcs();
	}

	private static void __rpc_handler_2774322861(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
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
			bool state = default(bool);
			reader.ReadValueSafe<bool>(out state, default(FastBufferWriter.ForPrimitives));
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((DiversityAI)(object)target).ChangeCollidersStateServerRpc(state);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_2931862506(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			bool state = default(bool);
			reader.ReadValueSafe<bool>(out state, default(FastBufferWriter.ForPrimitives));
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((DiversityAI)(object)target).ChangeCollidersStateClientRpc(state);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_2207041042(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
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
			Vector3 position = default(Vector3);
			reader.ReadValueSafe(out position);
			Quaternion rotation = default(Quaternion);
			reader.ReadValueSafe(out rotation);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((DiversityAI)(object)target).SyncTransformServerRpc(position, rotation);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1143545499(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			Vector3 position = default(Vector3);
			reader.ReadValueSafe(out position);
			Quaternion rotation = default(Quaternion);
			reader.ReadValueSafe(out rotation);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((DiversityAI)(object)target).SyncTransformClientRpc(position, rotation);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1224055936(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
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
			bool state = default(bool);
			reader.ReadValueSafe<bool>(out state, default(FastBufferWriter.ForPrimitives));
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((DiversityAI)(object)target).ChangeMeshesStateServerRpc(state);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1144661267(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			bool state = default(bool);
			reader.ReadValueSafe<bool>(out state, default(FastBufferWriter.ForPrimitives));
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((DiversityAI)(object)target).ChangeMeshesStateClientRpc(state);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	public override string __getTypeName()
	{
		return "DiversityAI";
	}
}
