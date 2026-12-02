using System.Collections.Generic;
using System.Linq;
using DiversityRemastered.Patches;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered;

public class Unlockables
{
	public static List<UnlockableItem> RegisteredItems { get; private set; } = new List<UnlockableItem>();

	public static void LoadUnlockables()
	{
		Diversity.mls.LogDebug((object)"Loading unlockables...");
		UnlockablesList val = ContentLoader.MainAssets.LoadAsset<UnlockablesList>("Assets/custom/diversity/Remastered/Floppy Reader/Floppy Reader.asset");
		RegisterUnlockable(val.unlockables[0]);
		Diversity.mls.LogDebug((object)"Unlockables loaded!");
	}

	public static void RegisterUnlockable(UnlockableItem item)
	{
		GameNetworkManagerPatch.RegisterPrefab(item.prefabObject);
		RegisteredItems.Add(item);
		Diversity.mls.LogDebug((object)("Registered " + item.unlockableName + "!"));
	}

	public static void ApplyUnlockables()
	{
		foreach (UnlockableItem unlockable in RegisteredItems)
		{
			if (StartOfRound.Instance.unlockablesList.unlockables.Any((UnlockableItem x) => x.unlockableName == unlockable.unlockableName))
			{
				continue;
			}
			Diversity.mls.LogDebug((object)"Isnt in StartOfRound.");
			if ((Object)(object)unlockable.prefabObject != (Object)null)
			{
				Diversity.mls.LogDebug((object)"Prefab isnt null.");
				PlaceableShipObject componentInChildren = unlockable.prefabObject.GetComponentInChildren<PlaceableShipObject>();
				if ((Object)(object)componentInChildren != (Object)null)
				{
					Diversity.mls.LogDebug((object)"PlaceableShipObject found.");
					componentInChildren.unlockableID = StartOfRound.Instance.unlockablesList.unlockables.Count;
					StartOfRound.Instance.unlockablesList.unlockables.Add(unlockable);
					Diversity.mls.LogDebug((object)(unlockable.unlockableName + " has been applied!"));
				}
			}
		}
	}
}
