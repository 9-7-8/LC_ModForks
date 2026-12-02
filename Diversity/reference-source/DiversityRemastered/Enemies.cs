using DiversityRemastered.Misc;
using DiversityRemastered.Monsters;
using DiversityRemastered.Patches;
using Unity.Netcode;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered;

public class Enemies
{
	public static void Setup()
	{
		Diversity.mls.LogDebug((object)"Setting up the enemies...");
		Register();
		Diversity.mls.LogDebug((object)"Enemies are setup!");
	}

	public static void Register()
	{
		if (Configuration.watcher.Value)
		{
			DiversityAIManager.RegisterEnemy(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/Watcher/Watcher.prefab"));
		}
		if (Configuration.walker.Value)
		{
			GameNetworkManagerPatch.RegisterPrefab(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/walker/Prefab/Walker.prefab"));
		}
	}

	public static void AddComponentsToExistingPrefabs()
	{
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Expected O, but got Unknown
		foreach (NetworkPrefab prefab in NetworkManager.Singleton.NetworkConfig.Prefabs.m_Prefabs)
		{
			switch (((Object)prefab.Prefab).name)
			{
			case "Flowerman":
				if (Configuration.brakenRevamp.Value)
				{
					prefab.Prefab.AddComponent<BrakenRevamp>();
				}
				break;
			case "Crawler":
				if (Configuration.crawlerRevamp.Value)
				{
					prefab.Prefab.AddComponent<CrawlerRevamp>();
				}
				break;
			case "SandSpider":
				if (Configuration.spiderRevamp.Value)
				{
					prefab.Prefab.AddComponent<SpiderRevamp>();
				}
				break;
			case "Centipede":
				if (Configuration.centipedeRevamp.Value)
				{
					prefab.Prefab.AddComponent<CentipedeRevamp>();
				}
				break;
			case "DressGirl":
				if (Configuration.dressGirlRevamp.Value)
				{
					prefab.Prefab.AddComponent<DressGirlRevamp>();
				}
				break;
			case "Blob":
			{
				if (!Configuration.hydrogeneRevamp.Value)
				{
					break;
				}
				PullObjects pull = prefab.Prefab.AddComponent<PullObjects>();
				foreach (Transform item in prefab.Prefab.transform.Find("Armature"))
				{
					Transform val = item;
					BlobRevamp component = ((Component)val).gameObject.GetComponent<BlobRevamp>();
					if (!((Object)(object)component) && ((Object)(object)((Component)val).gameObject.GetComponent<BoxCollider>()))
					{
						component = ((Component)val).gameObject.AddComponent<BlobRevamp>();
						component.pull = pull;
					}
				}
				break;
			}
			case "Teleporter":
				prefab.Prefab.AddComponent<ShipTeleporterRevamp>();
				break;
			}
		}
	}
}
