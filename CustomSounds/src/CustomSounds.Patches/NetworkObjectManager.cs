using CustomSounds.Networking;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CustomSounds.Patches;

[HarmonyPatch]
public class NetworkObjectManager
{
	private static GameObject networkPrefab;

	private static GameObject networkHandlerHost;

	[HarmonyPatch(typeof(GameNetworkManager), "Start")]
	[HarmonyPrefix]
	public static void Init()
	{
		if (!((Object)(object)networkPrefab != (Object)null))
		{
			networkPrefab = Plugin.Instance.LoadNetworkPrefabFromEmbeddedResource();
			networkPrefab.AddComponent<AudioNetworkHandler>();
			NetworkManager.Singleton.AddNetworkPrefab(networkPrefab);
			Plugin.Instance.logger.LogInfo((object)"Created AudioNetworkHandler prefab");
		}
	}

	[HarmonyPostfix]
	[HarmonyPatch(typeof(StartOfRound), "Awake")]
	private static void SpawnNetworkHandler()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (NetworkManager.Singleton.IsHost || NetworkManager.Singleton.IsServer)
			{
				Plugin.Instance.logger.LogInfo((object)"Spawning network handler");
				networkHandlerHost = Object.Instantiate<GameObject>(networkPrefab, Vector3.zero, Quaternion.identity);
				if (networkHandlerHost.GetComponent<NetworkObject>().IsSpawned)
				{
					Debug.Log((object)"NetworkObject is spawned and active.");
				}
				else
				{
					Debug.Log((object)"Failed to spawn NetworkObject.");
				}
				networkHandlerHost.GetComponent<NetworkObject>().Spawn(true);
				if ((Object)(object)AudioNetworkHandler.Instance != (Object)null)
				{
					Debug.Log((object)"Successfully accessed AudioNetworkHandler instance.");
				}
				else
				{
					Debug.Log((object)"AudioNetworkHandler instance is null.");
				}
			}
		}
		catch
		{
			Plugin.Instance.logger.LogError((object)"Failed to spawned network handler");
		}
	}

	[HarmonyPostfix]
	[HarmonyPatch(typeof(GameNetworkManager), "StartDisconnect")]
	private static void DestroyNetworkHandler()
	{
		try
		{
			if (NetworkManager.Singleton.IsHost || NetworkManager.Singleton.IsServer)
			{
				Plugin.Instance.logger.LogInfo((object)"Destroying network handler");
				Object.Destroy((Object)(object)networkHandlerHost);
				networkHandlerHost = null;
			}
		}
		catch
		{
			Plugin.Instance.logger.LogError((object)"Failed to destroy network handler");
		}
	}
}
