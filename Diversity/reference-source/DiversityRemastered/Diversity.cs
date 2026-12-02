using System;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using DiversityRemastered.Misc;
using DiversityRemastered.Patches;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered;

[BepInPlugin("Chaos.Diversity", "Diversity v81 Fork", "81.0.0")] // v81 fork: same GUID, higher version, so BepInEx skips the original if both are installed
[BepInDependency("Chaos.GraphicsAPI")]
[BepInDependency("Chaos.LCCutscene")]
public class Diversity : BaseUnityPlugin
{
	private Version version = Assembly.GetExecutingAssembly().GetName().Version;

	private const string modGUID = "Chaos.Diversity";

	private const string modName = "Diversity Remastered";

	private const string modVersion = "3.1.0";

	private readonly Harmony harmony = new Harmony("Chaos.Diversity");

	public static Diversity Instance;

	public static ManualLogSource mls;

	public static ConfigFile config;

	/// <summary>v81 fork: Diversity 3.1.0's package puts DiversityDungeonGen.dll one folder above Diversity Remastered.dll,
	/// but Awake loaded it only from its own folder. The FileNotFoundException stopped Awake on its first lines, so none
	/// of Diversity ran. Look in both places, and keep going (with a clear error) if it's in neither.</summary>
	private static void LoadDungeonGen()
	{
		string here = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		foreach (string dir in new[] { here, Path.GetDirectoryName(here) })
		{
			string path = Path.Combine(dir, "DiversityDungeonGen.dll");
			if (File.Exists(path))
			{
				Assembly.LoadFrom(path);
				return;
			}
		}
		mls.LogError("DiversityDungeonGen.dll is missing (looked next to Diversity and one folder up). Diversity's generated rooms won't work.");
	}

	private void Awake()
	{
		if ((Object)(object)Instance == (Object)null)
		{
			Instance = this;
		}
		mls = Logger;
		config = ((BaseUnityPlugin)this).Config;
		mls.LogDebug((object)("Running build: 3.1.0-B." + version.Revision));
		LoadDungeonGen();
		Configuration.Load();
		ContentLoader.Load();
		Enemies.Setup();
		DiversityItems.Setup();
		Unlockables.LoadUnlockables();
		DiversityManager.SetupAssets();
		mls.LogDebug((object)"Patching Diversity...");
		harmony.PatchAll(typeof(BreakerBoxPatch));
		harmony.PatchAll(typeof(CrawlerAIPatch));
		harmony.PatchAll(typeof(DressGirlAIPatch));
		harmony.PatchAll(typeof(FlowermanAIPatch));
		harmony.PatchAll(typeof(GameNetworkManagerPatch));
		harmony.PatchAll(typeof(GrabbableObjectPatch));
		harmony.PatchAll(typeof(HUDPatch));
		harmony.PatchAll(typeof(LungPropPatch));
		harmony.PatchAll(typeof(ManualCameraRendererPatch));
		harmony.PatchAll(typeof(MenuManagerPatch));
		harmony.PatchAll(typeof(MouthDogAIPatch));
		harmony.PatchAll(typeof(PlayerControllerBPatch));
		harmony.PatchAll(typeof(PreInitPatch));
		harmony.PatchAll(typeof(PufferAIPatch));
		harmony.PatchAll(typeof(RoundManagerPatch));
		harmony.PatchAll(typeof(SandSpiderAIPatch));
		harmony.PatchAll(typeof(SoundManagerPatch));
		harmony.PatchAll(typeof(StartOfRoundPatch));
		harmony.PatchAll(typeof(TerminalPatch));
		harmony.PatchAll(typeof(TimeOfDayPatch));
		harmony.PatchAll(typeof(Diversity));
		harmony.PatchAll(typeof(DiversityAIManagerRMPatch));
		mls.LogDebug((object)"Diversity is patched!");
		Type[] types = Assembly.GetExecutingAssembly().GetTypes();
		Type[] array = types;
		foreach (Type type in array)
		{
			MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic);
			MethodInfo[] array2 = methods;
			foreach (MethodInfo methodInfo in array2)
			{
				object[] customAttributes = methodInfo.GetCustomAttributes(typeof(RuntimeInitializeOnLoadMethodAttribute), inherit: false);
				if (customAttributes.Length != 0)
				{
					methodInfo.Invoke(null, null);
				}
			}
		}
		mls.LogInfo((object)"Diversity started.");
	}
}
