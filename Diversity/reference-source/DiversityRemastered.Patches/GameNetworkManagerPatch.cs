using System.Collections.Generic;
using HarmonyLib;
using Unity.Netcode;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Patches;

[HarmonyPatch(typeof(GameNetworkManager))]
internal class GameNetworkManagerPatch
{
	private static readonly List<GameObject> prefabs = new List<GameObject>();

	public static void RegisterPrefab(GameObject prefab)
	{
		prefabs.Add(prefab);
	}

	[HarmonyPatch(typeof(GameNetworkManager), "Start")]
	[HarmonyPostfix]
	private static void Start()
	{
		foreach (GameObject prefab in prefabs)
		{
			NetworkManager.Singleton.AddNetworkPrefab(prefab);
			Diversity.mls.LogDebug((object)(((Object)prefab).name + " Has been registered as a network prefab!"));
		}
		Enemies.AddComponentsToExistingPrefabs();
	}

	[HarmonyPatch(typeof(GameNetworkManager), "SaveGame")]
	[HarmonyPrefix]
	private static void SaveGame(GameNetworkManager __instance)
	{
		if (NetworkManager.Singleton.IsHost)
		{
			DiversityManager.SaveGameData();
		}
	}
}
