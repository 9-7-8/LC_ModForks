using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DiversityRemastered.Items;
using GameNetcodeStuff;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;
using Object = UnityEngine.Object;
using UnityEngine.UI;
using UnityEngine.Video;

namespace DiversityRemastered.Misc;

public class FloppyReader : NetworkBehaviour
{
	public FloppyDisk insertedDisk = null;

	public AudioSource speaker;

	public AudioClip[] diskReading;

	public AudioClip beep;

	public Animator animator;

	public Transform diskReaderPosition;

	public List<DiskType> dataLoaded = new List<DiskType>();

	public TextMeshProUGUI screenText;

	public Image textBox;

	public Image floppy;

	public GameObject musicVideo;

	public GameObject musicVideoTexture;

	public VideoPlayer videoPlayer;

	public GameObject audioVizualizer;

	public GameObject topPopup;

	public MeshRenderer mesh;

	public InteractTrigger interactTrigger;

	private void Start()
	{
		CloseScreen();
		if (!NetworkManager.Singleton.IsHost)
		{
			RequestSyncPositionServerRpc();
		}
	}

	private void Update()
	{
		if (!((Renderer)mesh).enabled)
		{
			((Renderer)mesh).enabled = true;
		}
		interactTrigger.interactable = StartOfRound.Instance.localPlayerController.currentlyHeldObjectServer is FloppyDisk && (Object)(object)insertedDisk == (Object)null;
		if ((Object)(object)insertedDisk != (Object)null)
		{
			((GrabbableObject)insertedDisk).parentObject = diskReaderPosition;
			if ((Object)(object)((GrabbableObject)insertedDisk).playerHeldBy != (Object)null)
			{
				insertedDisk = null;
			}
		}
	}

	public void Use(PlayerControllerB player)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (player.currentlyHeldObjectServer is FloppyDisk)
		{
			FloppyDisk floppyDisk = player.currentlyHeldObjectServer as FloppyDisk;
			if (((NetworkBehaviour)player).IsOwner)
			{
				player.DiscardHeldObject(true, ((Component)((Component)this).transform.parent).gameObject.GetComponent<NetworkObject>(), diskReaderPosition.position, true);
			}
			if ((Object)(object)((GrabbableObject)floppyDisk).playerHeldBy == (Object)null)
			{
				InsertFloppyServerRpc((((NetworkBehaviour)floppyDisk).NetworkObject));
			}
		}
	}

	[ServerRpc(RequireOwnership = false)]
	public void RequestSyncPositionServerRpc()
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
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(2351386011u, val2, (RpcDelivery)0);
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 2351386011u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				RequestSyncPositionClientRpc();
			}
		}
	}

	[ClientRpc]
	public void RequestSyncPositionClientRpc()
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
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		if ((int)base.__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
		{
			ClientRpcParams val2 = default(ClientRpcParams);
			FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(1564196402u, val2, (RpcDelivery)0);
			((NetworkBehaviour)this).__endSendClientRpc(ref val, 1564196402u, val2, (RpcDelivery)0);
		}
		if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
		{
			base.__rpc_exec_stage = (__RpcExecStage)0;
			if (((NetworkBehaviour)this).IsOwner)
			{
				SyncPositionServerRpc();
			}
		}
	}

	[ServerRpc]
	public void SyncPositionServerRpc()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Invalid comparison between Unknown and I4
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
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
			FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(3552012568u, val2, (RpcDelivery)0);
			((NetworkBehaviour)this).__endSendServerRpc(ref val, 3552012568u, val2, (RpcDelivery)0);
		}
		if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
		{
			base.__rpc_exec_stage = (__RpcExecStage)0;
			AutoParentToShip component = ((Component)((Component)this).transform.parent).gameObject.GetComponent<AutoParentToShip>();
			SyncPositionClientRpc(component.positionOffset, component.rotationOffset);
		}
	}

	[ClientRpc]
	public void SyncPositionClientRpc(Vector3 position, Vector3 rotation)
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
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		if ((int)base.__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
		{
			ClientRpcParams val2 = default(ClientRpcParams);
			FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(4092729090u, val2, (RpcDelivery)0);
			val.WriteValueSafe(ref position);
			val.WriteValueSafe(ref rotation);
			((NetworkBehaviour)this).__endSendClientRpc(ref val, 4092729090u, val2, (RpcDelivery)0);
		}
		if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
		{
			base.__rpc_exec_stage = (__RpcExecStage)0;
			if (!((NetworkBehaviour)this).IsOwner)
			{
				AutoParentToShip component = ((Component)((Component)this).transform.parent).gameObject.GetComponent<AutoParentToShip>();
				component.positionOffset = position;
				component.rotationOffset = rotation;
			}
		}
	}

	[ServerRpc(RequireOwnership = false)]
	public void InsertFloppyServerRpc(NetworkObjectReference nObj)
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
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = ((NetworkBehaviour)this).NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			if ((int)base.__rpc_exec_stage != 1 && (networkManager.IsClient || networkManager.IsHost))
			{
				ServerRpcParams val2 = default(ServerRpcParams);
				FastBufferWriter val = ((NetworkBehaviour)this).__beginSendServerRpc(2917946086u, val2, (RpcDelivery)0);
				val.WriteValueSafe<NetworkObjectReference>(ref nObj, default(FastBufferWriter.ForNetworkSerializable));
				((NetworkBehaviour)this).__endSendServerRpc(ref val, 2917946086u, val2, (RpcDelivery)0);
			}
			if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsServer || networkManager.IsHost))
			{
				base.__rpc_exec_stage = (__RpcExecStage)0;
				InsertFloppyClientRpc(nObj);
			}
		}
	}

	[ClientRpc]
	public void InsertFloppyClientRpc(NetworkObjectReference nObj)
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
		if ((int)base.__rpc_exec_stage != 1 && (networkManager.IsServer || networkManager.IsHost))
		{
			ClientRpcParams val2 = default(ClientRpcParams);
			FastBufferWriter val = ((NetworkBehaviour)this).__beginSendClientRpc(336951012u, val2, (RpcDelivery)0);
			val.WriteValueSafe<NetworkObjectReference>(ref nObj, default(FastBufferWriter.ForNetworkSerializable));
			((NetworkBehaviour)this).__endSendClientRpc(ref val, 336951012u, val2, (RpcDelivery)0);
		}
		if ((int)base.__rpc_exec_stage == 1 && (networkManager.IsClient || networkManager.IsHost))
		{
			base.__rpc_exec_stage = (__RpcExecStage)0;
			NetworkObject val3 = default(NetworkObject);
			if (!nObj.TryGet(out val3, (NetworkManager)null))
			{
				Diversity.mls.LogError((object)"Error! Networkobject was not found on client");
			}
			else
			{
				InsertFloppy(((Component)val3).gameObject.GetComponent<FloppyDisk>());
			}
		}
	}

	public void InsertFloppy(FloppyDisk disk)
	{
		Diversity.mls.LogDebug((object)"Inserting floppy disk!");
		((GrabbableObject)disk).grabbable = false;
		insertedDisk = disk;
		LoadFloppy();
	}

	public void LoadFloppy()
	{
		if (((Object)(object)insertedDisk))
		{
			Diversity.mls.LogDebug((object)"Loading floppy disk!");
			animator.SetTrigger("Load");
		}
	}

	public void UnloadFloppy()
	{
		if (((Object)(object)insertedDisk))
		{
			Diversity.mls.LogDebug((object)"Unloading floppy disk!");
			((GrabbableObject)insertedDisk).grabbable = true;
			animator.SetTrigger("Unload");
		}
	}

	public void PlayDataMissing()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (((Object)(object)insertedDisk))
		{
			PlayNoise(beep);
			Diversity.mls.LogDebug((object)"Error reading floppy disk!");
			ToggleText(on: true);
			SetText("Error. Missing data to properly read the disk.");
			SetColor(Color.red);
			OpenScreen();
			((MonoBehaviour)this).Invoke("CloseScreen", 5f);
			((MonoBehaviour)this).Invoke("UnloadFloppy", 5f);
		}
	}

	public void ReadFloppy()
	{
		if (((Object)(object)insertedDisk))
		{
			AudioClip val = diskReading[Random.Range(0, diskReading.Length)];
			PlayNoise(val);
			((MonoBehaviour)this).Invoke("FloppyRead", val.length - 0.25f);
		}
	}

	public void FloppyRead()
	{
		if (!((Object)(object)insertedDisk))
		{
			return;
		}
		Diversity.mls.LogDebug((object)"Reading floppy disk!");
		if (insertedDisk.requiresData)
		{
			if (((DiskType[])Enum.GetValues(typeof(DiskType))).All((DiskType x) => dataLoaded.Contains(x)))
			{
				PlayFloppy();
			}
			else
			{
				PlayDataMissing();
			}
		}
		else
		{
			PlayFloppy();
		}
	}

	public void PlayFloppy()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (((Object)(object)insertedDisk))
		{
			Diversity.mls.LogDebug((object)"Playing floppy disk!");
			if (!dataLoaded.Contains(insertedDisk.type))
			{
				dataLoaded.Add(insertedDisk.type);
				EnableTopPopup();
				((MonoBehaviour)this).Invoke("DisableTopPopup", 2.5f);
			}
			ToggleText(on: false);
			SetColor(Color.green);
			SetScreen(insertedDisk.type == DiskType.Soundtrack);
			PlayAudio(insertedDisk.type != DiskType.Soundtrack);
		}
	}

	private void PlayAudio(bool hasClip = true)
	{
		if (hasClip)
		{
			speaker.clip = insertedDisk.clip;
			speaker.Play();
			if (insertedDisk.displayError)
			{
				((MonoBehaviour)this).Invoke("DisplayError", speaker.clip.length);
			}
			((MonoBehaviour)this).Invoke("FinishedPlaying", speaker.clip.length + 2f + (insertedDisk.displayError ? 5f : 0f));
		}
		else
		{
			PlayClip();
		}
	}

	private void PlayClip()
	{
		((MonoBehaviour)this).StartCoroutine(WaitForClip());
	}

	private IEnumerator WaitForClip()
	{
		yield return (object)new WaitUntil((Func<bool>)(() => videoPlayer.isPlaying));
		yield return (object)new WaitUntil((Func<bool>)(() => !videoPlayer.isPlaying || videoPlayer.isPaused));
		yield return (object)new WaitForSeconds(1f);
		musicVideo.SetActive(false);
		musicVideoTexture.SetActive(false);
		FinishedPlaying();
	}

	public void PlayNoise(AudioClip clip)
	{
		Diversity.mls.LogDebug((object)("Playing noise : " + ((Object)clip).name));
		speaker.PlayOneShot(clip, 0.5f);
	}

	public void DisplayError()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		PlayNoise(beep);
		ToggleText(on: true);
		SetText("Data corrupted. Can't read the disk's content.");
		SetColor(Color.red);
	}

	public void FinishedPlaying()
	{
		Diversity.mls.LogDebug((object)"Finished playing floppy disk!");
		CloseScreen();
		((MonoBehaviour)this).Invoke("UnloadFloppy", 0.5f);
	}

	private void SetScreen(bool soundtrack = false)
	{
		musicVideo.SetActive(soundtrack);
		musicVideoTexture.SetActive(soundtrack);
		OpenScreen();
	}

	private void OpenScreen()
	{
		if (((Object)(object)insertedDisk))
		{
			Diversity.mls.LogDebug((object)"Turning on the screen!");
			animator.SetTrigger("On");
		}
	}

	private void CloseScreen()
	{
		if (((Object)(object)insertedDisk))
		{
			Diversity.mls.LogDebug((object)"Turning off the screen!");
			animator.SetTrigger("Off");
		}
	}

	private void ToggleText(bool on)
	{
		audioVizualizer.SetActive(!on);
		((Behaviour)screenText).enabled = on;
	}

	private void SetText(string text)
	{
		((TMP_Text)screenText).text = text;
	}

	private void EnableTopPopup()
	{
		Diversity.mls.LogDebug((object)"Turning on the top popup!");
		topPopup.SetActive(true);
	}

	private void DisableTopPopup()
	{
		Diversity.mls.LogDebug((object)"Turning off the top popup!");
		topPopup.SetActive(false);
	}

	private void SetColor(Color color)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		color.a = 1f;
		((Graphic)screenText).color = color;
		color.a = 0.04f;
		((Graphic)textBox).color = color;
		color.a = 0.02f;
		((Graphic)floppy).color = color;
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
		((NetworkBehaviour)this).__registerRpc(2351386011u, new RpcReceiveHandler(__rpc_handler_2351386011), "RequestSyncPositionServerRpc");
		((NetworkBehaviour)this).__registerRpc(1564196402u, new RpcReceiveHandler(__rpc_handler_1564196402), "RequestSyncPositionClientRpc");
		((NetworkBehaviour)this).__registerRpc(3552012568u, new RpcReceiveHandler(__rpc_handler_3552012568), "SyncPositionServerRpc");
		((NetworkBehaviour)this).__registerRpc(4092729090u, new RpcReceiveHandler(__rpc_handler_4092729090), "SyncPositionClientRpc");
		((NetworkBehaviour)this).__registerRpc(2917946086u, new RpcReceiveHandler(__rpc_handler_2917946086), "InsertFloppyServerRpc");
		((NetworkBehaviour)this).__registerRpc(336951012u, new RpcReceiveHandler(__rpc_handler_336951012), "InsertFloppyClientRpc");
		((NetworkBehaviour)this).__initializeRpcs();
	}

	private static void __rpc_handler_2351386011(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((FloppyReader)(object)target).RequestSyncPositionServerRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_1564196402(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((FloppyReader)(object)target).RequestSyncPositionClientRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_3552012568(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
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
			((FloppyReader)(object)target).SyncPositionServerRpc();
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_4092729090(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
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
			Vector3 rotation = default(Vector3);
			reader.ReadValueSafe(out rotation);
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((FloppyReader)(object)target).SyncPositionClientRpc(position, rotation);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_2917946086(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			NetworkObjectReference nObj = default(NetworkObjectReference);
			reader.ReadValueSafe<NetworkObjectReference>(out nObj, default(FastBufferWriter.ForNetworkSerializable));
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((FloppyReader)(object)target).InsertFloppyServerRpc(nObj);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	private static void __rpc_handler_336951012(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager != null && networkManager.IsListening)
		{
			NetworkObjectReference nObj = default(NetworkObjectReference);
			reader.ReadValueSafe<NetworkObjectReference>(out nObj, default(FastBufferWriter.ForNetworkSerializable));
			target.__rpc_exec_stage = (__RpcExecStage)1;
			((FloppyReader)(object)target).InsertFloppyClientRpc(nObj);
			target.__rpc_exec_stage = (__RpcExecStage)0;
		}
	}

	public override string __getTypeName()
	{
		return "FloppyReader";
	}
}
