using CustomSounds.Networking;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;

namespace CustomSounds.Patches;

/// <summary>Registers and spawns CustomSounds' network object (kept from 2.3.2 so lobbies with the original still match).</summary>
[HarmonyPatch]
public class NetworkObjectManager
{
    private static GameObject networkPrefab;
    private static GameObject networkHandlerHost;

    [HarmonyPatch(typeof(GameNetworkManager), "Start")]
    [HarmonyPrefix]
    public static void Init()
    {
        if (networkPrefab != null)
            return;

        networkPrefab = Plugin.Instance.LoadNetworkPrefabFromEmbeddedResource();
        if (networkPrefab == null)
        {
            Plugin.Instance.logger.LogError("No AudioNetworkHandler prefab; CustomSounds' network object won't be registered.");
            return;
        }
        networkPrefab.AddComponent<AudioNetworkHandler>();
        NetworkManager.Singleton.AddNetworkPrefab(networkPrefab);
        Plugin.Instance.logger.LogInfo("Created AudioNetworkHandler prefab");
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(StartOfRound), "Awake")]
    private static void SpawnNetworkHandler()
    {
        try
        {
            if (networkPrefab == null || !(NetworkManager.Singleton.IsHost || NetworkManager.Singleton.IsServer))
                return;
            Plugin.Instance.logger.LogInfo("Spawning network handler");
            networkHandlerHost = Object.Instantiate(networkPrefab, Vector3.zero, Quaternion.identity);
            networkHandlerHost.GetComponent<NetworkObject>().Spawn(true);
        }
        catch (System.Exception ex)
        {
            Plugin.Instance.logger.LogError("Failed to spawn network handler: " + ex.Message);
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(GameNetworkManager), "StartDisconnect")]
    private static void DestroyNetworkHandler()
    {
        try
        {
            if (networkHandlerHost == null || !(NetworkManager.Singleton.IsHost || NetworkManager.Singleton.IsServer))
                return;
            Plugin.Instance.logger.LogInfo("Destroying network handler");
            Object.Destroy(networkHandlerHost);
            networkHandlerHost = null;
        }
        catch (System.Exception ex)
        {
            Plugin.Instance.logger.LogError("Failed to destroy network handler: " + ex.Message);
        }
    }
}
