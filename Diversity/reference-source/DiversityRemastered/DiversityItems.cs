using System.Collections.Generic;
using DiversityRemastered.Patches;
using UnityEngine;

namespace DiversityRemastered;

public class DiversityItems
{
	private static List<string> disks = new List<string>();

	public static void Setup()
	{
		disks.Add("Ex-37");
		disks.Add("Ex-43");
		disks.Add("Ex-67");
		disks.Add("Ex-507");
		disks.Add("Sub-12");
		disks.Add("Sub-16");
		disks.Add("Sub-30");
		disks.Add("Sub-66");
		disks.Add("Sub-100");
		disks.Add("Sub-507");
		disks.Add("Never Stopping");
		Diversity.mls.LogDebug((object)"Setting up the items...");
		Register();
		Diversity.mls.LogDebug((object)"Items are setup!");
	}

	public static void Register()
	{
		foreach (string disk in disks)
		{
			GameNetworkManagerPatch.RegisterPrefab(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/Remastered/Floppy Disks/Disks/" + disk + ".prefab"));
			Diversity.mls.LogDebug((object)("Registered " + disk + "!"));
		}
	}
}
