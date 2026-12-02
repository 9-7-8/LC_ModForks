using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Logging;
using DiversityDungeonGen;
using DiversityRemastered.Items;
using DiversityRemastered.Misc;
using DiversityRemastered.Monsters;
using DiversityRemastered.Player;
using DiversityRemastered.ScriptableObjects;
using GameNetcodeStuff;
using GraphicsAPI.CustomPostProcessing;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;
using Object = UnityEngine.Object;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;

namespace DiversityRemastered;

public static class DiversityManager
{
	public static bool gameStarted = false;

	public static bool playersHidden = false;

	public static InteractTrigger it;

	public static GameObject walkerDoor;

	public static GameObject walkerDoor2;

	public static GameObject door;

	public static FloppyDisk brackenFloppyDisk = null;

	public static FloppyDisk walkerFloppyDisk = null;

	public static FloppyDisk mapDisk = null;

	private static List<string> disks = new List<string>();

	public static GameObject deadResearcher = null;

	public static List<GameObject> brackenRoomTiles = new List<GameObject>();

	public static GameObject stairs;

	public static List<GameObject> currentLayout = new List<GameObject>();

	public static List<GameObject> currentEffects = new List<GameObject>();

	public static int hallwayLength = 20;

	public static List<Animator> brackenLights = new List<Animator>();

	public static List<Animator> affectedLights = new List<Animator>();

	public static List<RadarBoosterItem> radarBoosters = new List<RadarBoosterItem>();

	public static int angerMax = 0;

	public static List<MouthDogAI> currentDogs = new List<MouthDogAI>();

	public static List<PullObjects> currentBlobs = new List<PullObjects>();

	public static List<GameObject> steamSounds = new List<GameObject>();

	public static List<GameObject> lightBuzz = new List<GameObject>();

	public static GameObject braken;

	public static BrackenV2 brakenV2;

	public static AudioSource ambience;

	public static bool speakerDisabled = false;

	public static bool dogsLinePLayed = false;

	public static bool played = false;

	public static GameObject startTile;

	public static AudioSource mazeAudio;

	public static StairsManager manager;

	public static GameObject testPrefab = ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/bracken/rooms/prefabs/test.prefab");

	public static GameObject start = ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/bracken/rooms/prefabs/start.prefab");

	public static GameObject end = ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/bracken/rooms/prefabs/end.prefab");

	public static GameObject stairsPrefab = ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/Stairs/stairs.prefab");

	public static TextMeshProUGUI tipText;

	public static Image holderBar;

	public static Image clickBar;

	private static readonly string text = "Free from head : [E]";

	private static readonly Color color = (new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));

	public static Volume haunted;

	public static Volume black;

	public static CustomPassVolume pass;

	public static FullScreenCustomPass fullscreenPass;

	public static FullScreenCustomPass fullscreenPass2;

	public static FullScreenCustomPass cameraFSPass;

	public static FullScreenCustomPass eyeFSPass;

	public static FullScreenCustomPass walkerFSPass;

	public static float hauntedIntensity = 0f;

	public static float sinkingIntensity = 0f;

	public static float closedIntensity = 0f;

	public static float shakeIntensity = 0f;

	public static float staticIntensity = 0f;

	public static bool blinking = false;

	public static float blinkingTime = 0f;

	public static void ResetEverything()
	{
		gameStarted = false;
		playersHidden = false;
		it = null;
		walkerDoor = null;
		walkerDoor2 = null;
		door = null;
		brackenFloppyDisk = null;
		walkerFloppyDisk = null;
		mapDisk = null;
		disks = new List<string>();
		deadResearcher = null;
		stairs = null;
		currentLayout = new List<GameObject>();
		currentEffects = new List<GameObject>();
		brackenLights = new List<Animator>();
		affectedLights = new List<Animator>();
		radarBoosters = new List<RadarBoosterItem>();
		angerMax = 0;
		currentDogs = new List<MouthDogAI>();
		currentBlobs = new List<PullObjects>();
		steamSounds = new List<GameObject>();
		lightBuzz = new List<GameObject>();
		braken = null;
		brakenV2 = null;
		ambience = null;
		speakerDisabled = false;
		dogsLinePLayed = false;
		played = false;
		startTile = null;
		mazeAudio = null;
		manager = null;
		tipText = null;
		holderBar = null;
		clickBar = null;
		haunted = null;
		black = null;
		pass = null;
		fullscreenPass = null;
		fullscreenPass2 = null;
		cameraFSPass = null;
		eyeFSPass = null;
		walkerFSPass = null;
		hauntedIntensity = 0f;
		sinkingIntensity = 0f;
		closedIntensity = 0f;
		shakeIntensity = 0f;
		staticIntensity = 0f;
		blinking = false;
		blinkingTime = 0f;
	}

	public static void Update()
	{
		if ((Object)(object)brackenFloppyDisk != (Object)null && (((GrabbableObject)brackenFloppyDisk).isPocketed || (Object)(object)((GrabbableObject)brackenFloppyDisk).playerHeldBy != (Object)null))
		{
			brackenFloppyDisk = null;
		}
		if ((Object)(object)walkerFloppyDisk != (Object)null && (((GrabbableObject)walkerFloppyDisk).isPocketed || (Object)(object)((GrabbableObject)walkerFloppyDisk).playerHeldBy != (Object)null))
		{
			walkerFloppyDisk = null;
		}
		if ((Object)(object)mapDisk != (Object)null && (((GrabbableObject)mapDisk).isPocketed || (Object)(object)((GrabbableObject)mapDisk).playerHeldBy != (Object)null))
		{
			mapDisk = null;
		}
	}

	public static void SaveGameData()
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		FloppyDisk[] array = Object.FindObjectsOfType<FloppyDisk>();
		foreach (FloppyDisk floppyDisk in array)
		{
			string diskName = ((Object)((Component)floppyDisk).gameObject).name.Replace("(Clone)", "");
			if (disks.Any((string x) => x == diskName))
			{
				Diversity.mls.LogDebug((object)("Saving disk: " + ((Object)((Component)floppyDisk).gameObject).name.Replace("(Clone)", "")));
				ES3.Save<string>(diskName, diskName, GameNetworkManager.Instance.currentSaveFileName);
				Diversity.mls.LogDebug((object)"Disk name saved");
				ES3.Save<Vector3>(diskName + "Position", ((Component)floppyDisk).gameObject.transform.position, GameNetworkManager.Instance.currentSaveFileName);
				Diversity.mls.LogDebug((object)"Disk position saved");
			}
			else
			{
				Diversity.mls.LogDebug((object)("Skipping unsupported disk : " + diskName));
			}
		}
		foreach (string item in disks.Where((string x) => !Object.FindObjectsOfType<FloppyDisk>().Any((FloppyDisk y) => ((Object)((Component)y).gameObject).name.Replace("(Clone)", "") == x)))
		{
			Diversity.mls.LogDebug((object)("Checking if " + item + " has saved data... (Save)"));
			Diversity.mls.LogDebug((object)(item + " exist? : " + ES3.KeyExists(item, GameNetworkManager.Instance.currentSaveFileName)));
			if (ES3.KeyExists(item, GameNetworkManager.Instance.currentSaveFileName))
			{
				Diversity.mls.LogDebug((object)("Deleting data of  " + item + " since it hasn't been found in game!"));
				ES3.DeleteKey(item, GameNetworkManager.Instance.currentSaveFileName);
			}
			if (ES3.KeyExists(item + "Position", GameNetworkManager.Instance.currentSaveFileName))
			{
				ES3.DeleteKey(item + "Position", GameNetworkManager.Instance.currentSaveFileName);
			}
		}
		FloppyReader floppyReader = Object.FindObjectOfType<FloppyReader>();
		if (((Object)(object)floppyReader))
		{
			AutoParentToShip componentInChildren = ((Component)((Component)floppyReader).transform.parent).gameObject.GetComponentInChildren<AutoParentToShip>();
			if (((Object)(object)componentInChildren))
			{
				Diversity.mls.LogDebug((object)"Saving Floppy Reader data...");
				ES3.Save<Vector3>("FloppyReaderPosition", componentInChildren.positionOffset, GameNetworkManager.Instance.currentSaveFileName);
				ES3.Save<Vector3>("FloppyReaderRotation", componentInChildren.rotationOffset, GameNetworkManager.Instance.currentSaveFileName);
				ES3.Save<List<DiskType>>("FloppyReaderData", floppyReader.dataLoaded, GameNetworkManager.Instance.currentSaveFileName);
				Diversity.mls.LogDebug((object)"Saved Floppy Reader data...");
			}
		}
	}

	public unsafe static void LoadGameData()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		foreach (string disk in disks)
		{
			Diversity.mls.LogDebug((object)("Checking if " + disk + " has saved data... (Load)"));
			Diversity.mls.LogDebug((object)(disk + " exist? : " + ES3.KeyExists(disk, GameNetworkManager.Instance.currentSaveFileName)));
			if (ES3.KeyExists(disk, GameNetworkManager.Instance.currentSaveFileName))
			{
				Diversity.mls.LogDebug((object)("Loading disk: " + disk));
				string text = ES3.Load<string>(disk, GameNetworkManager.Instance.currentSaveFileName);
				Vector3 val = ES3.Load<Vector3>(disk + "Position", GameNetworkManager.Instance.currentSaveFileName);
				ManualLogSource mls = Diversity.mls;
				Vector3 val2 = val;
				mls.LogDebug((object)(text + " disk loaded at position: " + ((object)(*(Vector3*)(&val2))/*cast due to .constrained prefix*/).ToString()));
				if (NetworkManager.Singleton.IsHost)
				{
					SpawnDisk(text, val);
				}
			}
		}
		if (ES3.KeyExists("FloppyReaderPosition", GameNetworkManager.Instance.currentSaveFileName) && ES3.KeyExists("FloppyReaderRotation", GameNetworkManager.Instance.currentSaveFileName) && ES3.KeyExists("FloppyReaderData", GameNetworkManager.Instance.currentSaveFileName))
		{
			((MonoBehaviour)StartOfRound.Instance).StartCoroutine(WaitForFloppyReaderAndSetup(ES3.Load<Vector3>("FloppyReaderPosition", GameNetworkManager.Instance.currentSaveFileName), ES3.Load<Vector3>("FloppyReaderRotation", GameNetworkManager.Instance.currentSaveFileName), ES3.Load<List<DiskType>>("FloppyReaderData", GameNetworkManager.Instance.currentSaveFileName)));
		}
	}

	public static IEnumerator WaitForFloppyReaderAndSetup(Vector3 pos, Vector3 rot, List<DiskType> data)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		yield return (object)new WaitUntil((Func<bool>)(() => ((Object)(object)Object.FindObjectOfType<FloppyReader>())));
		FloppyReader fR = Object.FindObjectOfType<FloppyReader>();
		AutoParentToShip APTS = ((Component)((Component)fR).transform.parent).gameObject.GetComponentInChildren<AutoParentToShip>();
		if (((Object)(object)APTS))
		{
			Diversity.mls.LogDebug((object)"Loading Floppy Reader data...");
			APTS.positionOffset = pos;
			APTS.rotationOffset = rot;
			fR.dataLoaded = data;
			Diversity.mls.LogDebug((object)"Loaded Floppy Reader data...");
		}
	}

	public static void SetupRound()
	{
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		if (gameStarted)
		{
			return;
		}
		gameStarted = true;
		Diversity.mls.LogDebug((object)"Setting up the round!");
		RefreshData();
		Random.InitState(StartOfRound.Instance.randomMapSeed);
		angerMax = Random.Range(1, 4);
		Diversity.mls.LogDebug((object)("Setting up max anger to: " + angerMax));
		Diversity.mls.LogDebug((object)"Choosing a random door!");
		DoorLock[] array = Object.FindObjectsOfType<DoorLock>().Where(delegate(DoorLock x)
		{
			int result;
			if (((Object)((Component)x).gameObject).name == "Cube")
			{
				Transform parent = ((Component)x).transform.parent;
				if (parent == null)
				{
					result = 0;
				}
				else
				{
					Transform parent2 = parent.parent;
					result = ((((parent2 != null) ? new bool?(((Object)((Component)parent2).gameObject).name.Contains("SteelDoor")) : ((bool?)null)) == true) ? 1 : 0);
				}
			}
			else
			{
				result = 0;
			}
			return (byte)result != 0;
		}).ToArray();
		Diversity.mls.LogDebug((object)array.Length);
		if (array.Length != 0)
		{
			Random.InitState(StartOfRound.Instance.randomMapSeed);
			DoorLock val = array[Random.Range(0, array.Length)];
			door = ((Component)((Component)val).transform.parent.parent).gameObject;
			walkerDoor = Object.Instantiate<GameObject>(ContentLoader.extraAssets.LoadAsset<GameObject>("Assets/custom/diversity/extras/prefabs/Walker Door.prefab"), ((Component)val).transform.parent.parent.parent);
			it = ((Component)val).GetComponent<InteractTrigger>();
			it.hoverTip = "Use door : [LMB]\nThis door looks odd...";
			it.disabledHoverTip = "Locked\nThis door looks odd...";
			walkerDoor.SetActive(false);
			Diversity.mls.LogDebug((object)"Walker door is set up!");
		}
		EnemyVent[] array2 = Object.FindObjectsOfType<EnemyVent>();
		if (array2.Length < 1)
		{
			return;
		}
		EnemyVent[] array3 = array2;
		foreach (EnemyVent val2 in array3)
		{
			Transform val3 = ((Component)val2).transform.Find("Hinge/VentCover");
			if ((Object)(object)val3 == (Object)null)
			{
				return;
			}
			val3.localScale = new Vector3(0f - val3.localScale.x, val3.localScale.y, val3.localScale.z);
		}
		if (NetworkManager.Singleton.IsHost)
		{
			((MonoBehaviour)StartOfRound.Instance).StartCoroutine(WaitForEveryoneGeneratingRooms());
			switch (StartOfRound.Instance.currentLevel.PlanetName)
			{
			case "41 Experimentation":
				mapDisk = SpawnDisk("Ex-67", new Vector3(-66.1824f, 15.827f, 23.234f));
				break;
			case "7 Dine":
				mapDisk = SpawnDisk("Ex-37", new Vector3(41.117f, -2.091f, 65.225f));
				break;
			case "20 Adamance":
				mapDisk = SpawnDisk("Ex-507", new Vector3(-64.035f, -16.645f, 28.683f));
				break;
			case "56 Vow":
				mapDisk = SpawnDisk("Ex-43", new Vector3(-121.135f, -1.419f, 133.079f));
				break;
			case "68 Artifice":
				mapDisk = SpawnDisk("Sub-507", new Vector3(-0.44f, -3.715f, -90.972f));
				break;
			}
		}
		switch (StartOfRound.Instance.currentLevel.PlanetName)
		{
		case "41 Experimentation":
			deadResearcher = Object.Instantiate<GameObject>(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/Remastered/Researcher/Researcher Experimentation.prefab"));
			deadResearcher.transform.position = new Vector3(-66.224f, 16.119f, 23.976f);
			break;
		case "7 Dine":
			deadResearcher = Object.Instantiate<GameObject>(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/Remastered/Researcher/Researcher Dine.prefab"));
			deadResearcher.transform.position = new Vector3(38.5351f, -1.0278304f, 63.148476f);
			break;
		case "20 Adamance":
			deadResearcher = Object.Instantiate<GameObject>(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/Remastered/Researcher/Researcher Adamance.prefab"));
			deadResearcher.transform.position = new Vector3(-57.559856f, -16.093561f, 25.392748f);
			break;
		case "56 Vow":
			deadResearcher = Object.Instantiate<GameObject>(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/Remastered/DeadBodyThingIdk.prefab"));
			deadResearcher.transform.position = new Vector3(-120.842285f, -1.376f, 131.63667f);
			break;
		}
		DiversityAIManager.Instance.SpawnEnemy(ContentLoader.MainAssets.LoadAsset<DiversityEnemy>("Assets/custom/diversity/Watcher/Watcher.asset"));
	}

	public static IEnumerator WaitForEveryoneGeneratingRooms()
	{
		if (Configuration.brakenRevamp.Value && Configuration.brakenSpace.Value)
		{
			yield return (object)new WaitUntil((Func<bool>)(() => StartOfRoundRevamp.PlayersFinishedGeneratingBrackenRoom.Count >= GameNetworkManager.Instance.connectedPlayers));
		}
		if (Configuration.walker.Value)
		{
			yield return (object)new WaitUntil((Func<bool>)(() => StartOfRoundRevamp.PlayersFinishedGeneratingMaze.Count >= GameNetworkManager.Instance.connectedPlayers));
		}
		SpawnDisks();
	}

	private static void SpawnDisks()
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		Diversity.mls.LogDebug((object)"Spawning the disks!");
		if (Configuration.brakenRevamp.Value && Configuration.brakenSpace.Value && (from x in Object.FindObjectsOfType<FloppyDisk>()
			where ((Object)((Component)x).gameObject).name.Contains("Sub-16")
			select x).ToArray().Length == 0)
		{
			brackenFloppyDisk = SpawnDisk("Sub-16", currentLayout.Where((GameObject x) => ((Object)x).name.Contains("end")).ToArray()[0].transform.Find("DiskSpawn").position);
		}
		if (Configuration.walker.Value)
		{
			walkerFloppyDisk = SpawnDisk("Sub-66", walkerDoor2.transform.position - walkerDoor2.transform.forward);
		}
	}

	public static FloppyDisk SpawnDisk(string diskName, Vector3 position, bool insideShip = false, bool localPos = false, bool forceSpawn = false)
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		if (!NetworkManager.Singleton.IsHost)
		{
			Diversity.mls.LogWarning((object)"Only the host can spawn disks!");
			return null;
		}
		if (disks.Any((string x) => x == diskName))
		{
			if ((from x in Object.FindObjectsOfType<FloppyDisk>()
				where ((Object)((Component)x).gameObject).name.Contains(diskName)
				select x).ToArray().Length == 0 || forceSpawn)
			{
				Diversity.mls.LogDebug((object)"Spawning the disks!");
				GameObject val = Object.Instantiate<GameObject>(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/Remastered/Floppy Disks/Disks/" + diskName + ".prefab"), ((Component)StartOfRound.Instance.shipAnimator).gameObject.transform);
				if (insideShip)
				{
					val.transform.SetParent(((Component)StartOfRound.Instance.shipAnimator).gameObject.transform);
				}
				if (localPos)
				{
					val.transform.localPosition = position;
				}
				else
				{
					val.transform.position = position;
				}
				val.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
				NetworkObject componentInChildren = val.GetComponentInChildren<NetworkObject>();
				if (!componentInChildren.IsSpawned)
				{
					componentInChildren.Spawn(false);
				}
				Diversity.mls.LogDebug((object)(diskName + " disk is spawned!"));
				return val.GetComponentInChildren<FloppyDisk>();
			}
			Diversity.mls.LogDebug((object)(diskName + " is already spawned!"));
			return null;
		}
		Diversity.mls.LogDebug((object)(diskName + " doesn't exist!"));
		return null;
	}

	public static void RefreshData()
	{
		brackenLights = RoundManager.Instance.allPoweredLightsAnimators;
		DiversityAIManager.Instance.valves = Object.FindObjectsOfType<SteamValveHazard>().ToList();
	}

	public static void ResetRound()
	{
		if (!gameStarted)
		{
			return;
		}
		gameStarted = false;
		Diversity.mls.LogDebug((object)"Resetting the round!");
		if (((NetworkBehaviour)DiversityAIManager.Instance).IsHost)
		{
			DiversityAIManager.Instance.ClearEnemies();
		}
		PlayerControllerB[] allPlayerScripts = StartOfRound.Instance.allPlayerScripts;
		foreach (PlayerControllerB val in allPlayerScripts)
		{
			if ((Object)(object)val != (Object)null)
			{
				PlayerRevamp component = ((Component)val).gameObject.GetComponent<PlayerRevamp>();
				if (!((Object)(object)component))
				{
					return;
				}
				component.ResetPlayer();
				DiversitySoundManager.Instance.current3Daudios = new List<GameObject>();
				brackenLights = new List<Animator>();
				affectedLights = new List<Animator>();
				steamSounds = new List<GameObject>();
				lightBuzz = new List<GameObject>();
				currentDogs = new List<MouthDogAI>();
				currentBlobs = new List<PullObjects>();
				DiversityAIManager.Instance.lights = new List<Light>();
				DiversityAIManager.Instance.valves = new List<SteamValveHazard>();
			}
		}
		ResetStairsAndBrackenRoom();
		global::DiversityDungeonGen.DiversityDungeonGen.Instance.DeleteCurrentDungeon();
		StartOfRoundRevamp.Instance.ClearGenerationData();
		if (NetworkManager.Singleton.IsHost)
		{
			if ((Object)(object)brackenFloppyDisk != (Object)null)
			{
				((Component)brackenFloppyDisk).gameObject.GetComponentInChildren<NetworkObject>().Despawn(true);
				brackenFloppyDisk = null;
			}
			if ((Object)(object)walkerFloppyDisk != (Object)null)
			{
				((Component)walkerFloppyDisk).gameObject.GetComponentInChildren<NetworkObject>().Despawn(true);
				walkerFloppyDisk = null;
			}
			if ((Object)(object)mapDisk != (Object)null)
			{
				((Component)mapDisk).gameObject.GetComponentInChildren<NetworkObject>().Despawn(true);
				mapDisk = null;
			}
		}
		else
		{
			if ((Object)(object)brackenFloppyDisk != (Object)null)
			{
				brackenFloppyDisk = null;
			}
			if ((Object)(object)walkerFloppyDisk != (Object)null)
			{
				walkerFloppyDisk = null;
			}
			if ((Object)(object)mapDisk != (Object)null)
			{
				mapDisk = null;
			}
		}
		if ((Object)(object)deadResearcher != (Object)null)
		{
			Object.Destroy((Object)(object)deadResearcher);
			deadResearcher = null;
		}
	}

	public static void ResetUnlockables()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		foreach (UnlockableItem item in Unlockables.RegisteredItems)
		{
			AutoParentToShip parentObject = (from x in Object.FindObjectsOfType<PlaceableShipObject>()
				where x.unlockableID == StartOfRound.Instance.unlockablesList.unlockables.FindIndex((UnlockableItem val) => val.unlockableName == item.unlockableName)
				select x).ToArray()[0].parentObject;
			string unlockableName = item.unlockableName;
			string text = unlockableName;
			if (text == "Floppy Reader")
			{
				parentObject.positionOffset = new Vector3(-1.27f, -0.032f, -5f);
				parentObject.rotationOffset = new Vector3(0f, 180f, 0f);
			}
		}
	}

	public static void SetupGame()
	{
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Expected O, but got Unknown
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected O, but got Unknown
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Expected O, but got Unknown
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Expected O, but got Unknown
		//IL_06c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Expected O, but got Unknown
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_077d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0900: Expected O, but got Unknown
		//IL_0914: Unknown result type (might be due to invalid IL or missing references)
		//IL_0919: Unknown result type (might be due to invalid IL or missing references)
		//IL_0923: Expected O, but got Unknown
		//IL_0937: Unknown result type (might be due to invalid IL or missing references)
		//IL_093c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0944: Unknown result type (might be due to invalid IL or missing references)
		//IL_0952: Expected O, but got Unknown
		//IL_0966: Unknown result type (might be due to invalid IL or missing references)
		//IL_096b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0973: Unknown result type (might be due to invalid IL or missing references)
		//IL_0981: Expected O, but got Unknown
		//IL_0995: Unknown result type (might be due to invalid IL or missing references)
		//IL_099a: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b8: Expected O, but got Unknown
		//IL_0a65: Unknown result type (might be due to invalid IL or missing references)
		ResetEverything();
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
		if (NetworkManager.Singleton.IsHost)
		{
			LoadGameData();
		}
		EnemyType longBoiType = ContentLoader.MainAssets.LoadAsset<EnemyType>("Assets/custom/diversity/walker/WalkerType.asset");
		DiversityEnemy enemy = ContentLoader.MainAssets.LoadAsset<DiversityEnemy>("Assets/custom/diversity/Watcher/Watcher.asset");
		if (Configuration.walker.Value)
		{
			SelectableLevel[] levels = StartOfRound.Instance.levels;
			foreach (SelectableLevel val in levels)
			{
				try
				{
					if (val.Enemies.All((SpawnableEnemyWithRarity x) => (Object)(object)x.enemyType != (Object)(object)longBoiType))
					{
						val.Enemies.Add(new SpawnableEnemyWithRarity(longBoiType, Mathf.Clamp(Configuration.walkerChance.Value, 0, 100)));
						Diversity.mls.LogInfo((object)$"Added {longBoiType.enemyName} to {val.PlanetName} with chance of {Mathf.Clamp(Configuration.walkerChance.Value, 0, 100)} (inside)");
					}
				}
				catch (Exception arg)
				{
					Diversity.mls.LogError((object)$"Failed to add enemy to {val.PlanetName}!\n{arg}");
				}
			}
		}
		SelectableLevel[] levels2 = StartOfRound.Instance.levels;
		foreach (SelectableLevel level in levels2)
		{
			if (Configuration.watcher.Value)
			{
				DiversityAIManager.AddEnemyToLevel(enemy, level, Configuration.watcherWeight.Value);
			}
		}
		if (Configuration.posters.Value)
		{
			GameObject val2 = Object.Instantiate<GameObject>(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/Ship/Poster.prefab"), ((Component)StartOfRound.Instance.shipAnimator).gameObject.transform);
			GameObject val3 = Object.Instantiate<GameObject>(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/Ship/Poster2.prefab"), ((Component)StartOfRound.Instance.shipAnimator).gameObject.transform);
			GameObject val4 = Object.Instantiate<GameObject>(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/Ship/Poster3.prefab"), ((Component)Object.FindObjectOfType<Terminal>()).transform.parent.parent);
			GameObject val5 = Object.Instantiate<GameObject>(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/Ship/Poster4.prefab"), ((Component)StartOfRound.Instance.shipAnimator).gameObject.transform);
			val2.transform.localPosition = new Vector3(6.127f, 2.522f, -3.3222f);
			val2.transform.localRotation = Quaternion.Euler(94f, -90f, 90f);
			val2.transform.localScale = new Vector3(0.07532914f, 0.09989319f, 0.09989319f);
			val3.transform.localPosition = new Vector3(2.913536f, 2.375659f, -3.998f);
			val3.transform.localRotation = Quaternion.Euler(-267.82f, 67.851f, -90f);
			val3.transform.localScale = new Vector3(0.07f, 0.09282628f, 0.09282628f);
			val4.transform.localPosition = new Vector3(-0.5234725f, -0.5695019f, 1.313852f);
			val4.transform.localRotation = Quaternion.Euler(187.403f, -11.59302f, 90f);
			val4.transform.localScale = new Vector3(0.05222219f, 0.07079603f, 0.06852487f);
			val5.transform.localPosition = new Vector3(3.571537f, 2.2985616f, -9.593f);
			val5.transform.localRotation = Quaternion.Euler(82.973f, -70.838f, -92.301f);
			val5.transform.localScale = new Vector3(0.05f, 0.06630448f, 0.06630449f);
			((MonoBehaviour)StartOfRound.Instance).StartCoroutine(WaitForWiderShip(val2, val3, val5));
		}
		if (Configuration.brakenSpace.Value)
		{
			GameObject gameObject = ((Component)((Component)StartOfRound.Instance.mapScreenPlayerName).gameObject.transform.parent).gameObject;
			GameObject val6 = new GameObject("ErrorText");
			val6.layer = 14;
			val6.AddComponent<RectTransform>();
			val6.AddComponent<CanvasRenderer>();
			TextMeshProUGUI val7 = val6.AddComponent<TextMeshProUGUI>();
			((TMP_Text)val7).font = ((TMP_Text)HUDManager.Instance.controlTipLines[0]).font;
			((TMP_Text)val7).fontSize = 17f;
			((TMP_Text)val7).alignment = (TextAlignmentOptions)514;
			((TMP_Text)val7).overflowMode = (TextOverflowModes)0;
			((TMP_Text)val7).text = "THEY ARE PAYING\nTHE PRICE";
			((Graphic)val7).color = Color.red;
			((Behaviour)val7).enabled = true;
			val6.transform.SetParent(gameObject.transform);
			val6.transform.localPosition = Vector3.zero;
			val6.transform.localScale = new Vector3(2f, 2f, 2f);
			val6.transform.localRotation = Quaternion.identity;
			val6.SetActive(false);
		}
		if (Configuration.speaker.Value)
		{
			SetSpeakerLines();
		}
		GameObject val8 = new GameObject("InteractText");
		val8.AddComponent<RectTransform>();
		TextMeshProUGUI val9 = val8.AddComponent<TextMeshProUGUI>();
		RectTransform rectTransform = ((TMP_Text)val9).rectTransform;
		((Transform)rectTransform).SetParent(((Component)HUDManager.Instance.UICamera).transform.parent.Find("Canvas/PlayerCursor"), false);
		rectTransform.anchoredPosition = new Vector2(0f, -51.7f);
		GameObject val10 = new GameObject("InteractBarHolder");
		val10.AddComponent<RectTransform>();
		Image val11 = val10.AddComponent<Image>();
		val11.sprite = ContentLoader.MainAssets.LoadAsset<Sprite>("Assets/custom/diversity/hud/holder.png");
		RectTransform component = ((Component)val11).GetComponent<RectTransform>();
		((Transform)component).SetParent(((Component)HUDManager.Instance.UICamera).transform.parent.Find("Canvas/PlayerCursor"), false);
		component.sizeDelta = new Vector2(133.33333f, 20f);
		component.anchoredPosition = new Vector2(0f, -81.7f);
		((Behaviour)val11).enabled = false;
		holderBar = val11;
		GameObject val12 = new GameObject("InteractBarHolder");
		val12.AddComponent<RectTransform>();
		Image val13 = val12.AddComponent<Image>();
		val13.sprite = ContentLoader.MainAssets.LoadAsset<Sprite>("Assets/custom/diversity/hud/bar.png");
		RectTransform component2 = ((Component)val13).GetComponent<RectTransform>();
		((Transform)component2).SetParent(((Component)HUDManager.Instance.UICamera).transform.parent.Find("Canvas/PlayerCursor"), false);
		component2.sizeDelta = new Vector2(133.33333f, 20f);
		component2.anchoredPosition = new Vector2(0f, -81.7f);
		((Behaviour)val13).enabled = false;
		clickBar = val13;
		((TMP_Text)val9).alignment = (TextAlignmentOptions)514;
		((TMP_Text)val9).font = ((TMP_Text)HUDManager.Instance.controlTipLines[0]).font;
		((TMP_Text)val9).fontSize = 16f;
		((TMP_Text)val9).text = text;
		((Graphic)val9).color = color;
		((TMP_Text)val9).overflowMode = (TextOverflowModes)0;
		((Behaviour)val9).enabled = false;
		tipText = val9;
		haunted = ((Component)HUDManager.Instance).gameObject.AddComponent<Volume>();
		haunted.profile = ContentLoader.MainAssets.LoadAsset<VolumeProfile>("Assets/custom/diversity/volumes/haunted.asset");
		haunted.isGlobal = true;
		haunted.weight = 0f;
		haunted.sharedProfile = ContentLoader.MainAssets.LoadAsset<VolumeProfile>("Assets/custom/diversity/volumes/haunted.asset");
		black = ((Component)HUDManager.Instance).gameObject.AddComponent<Volume>();
		black.profile = ContentLoader.MainAssets.LoadAsset<VolumeProfile>("Assets/custom/diversity/volumes/black.asset");
		black.isGlobal = true;
		black.weight = 0f;
		black.sharedProfile = ContentLoader.MainAssets.LoadAsset<VolumeProfile>("Assets/custom/diversity/volumes/black.asset");
		if (CustomPostProcessingManager.Initialized)
		{
			PostProcess val14 = new PostProcess("WalkerPass", ContentLoader.extraAssets.LoadAsset<Material>("Assets/custom/diversity/extras/materials/WalkerStains.mat"))
			{
				InjectionType = (InjectionType)6,
				Enabled = false,
				Priority = -0.05f
			};
			PostProcess val15 = new PostProcess("GlitchPass", ContentLoader.MainAssets.LoadAsset<Material>("Assets/custom/diversity/volumes/glitchPass.mat"))
			{
				InjectionType = (InjectionType)6
			};
			PostProcess val16 = new PostProcess("VignettePass", ContentLoader.MainAssets.LoadAsset<Material>("Assets/custom/diversity/volumes/Vignette.mat"))
			{
				InjectionType = (InjectionType)6,
				Priority = -0.2f
			};
			PostProcess val17 = new PostProcess("EyePass", ContentLoader.MainAssets.LoadAsset<Material>("Assets/custom/diversity/volumes/EyesClose.mat"))
			{
				InjectionType = (InjectionType)6,
				Priority = -0.3f
			};
			PostProcess val18 = new PostProcess("CameraPass", ContentLoader.MainAssets.LoadAsset<Material>("Assets/custom/diversity/volumes/Camera.mat"))
			{
				InjectionType = (InjectionType)6,
				Enabled = false,
				Priority = -0.1f
			};
			fullscreenPass2 = CustomPostProcessingManager.Instance.AddPostProcess(val15);
			fullscreenPass = CustomPostProcessingManager.Instance.AddPostProcess(val16);
			eyeFSPass = CustomPostProcessingManager.Instance.AddPostProcess(val17);
			cameraFSPass = CustomPostProcessingManager.Instance.AddPostProcess(val18);
			walkerFSPass = CustomPostProcessingManager.Instance.AddPostProcess(val14);
		}
		else
		{
			CustomPostProcessingManager.OnLoad += Cpp_OnLoad;
		}
		if (!ES3.KeyExists("Never Stopping", GameNetworkManager.Instance.currentSaveFileName))
		{
			SpawnDisk("Never Stopping", new Vector3(8.4f, 1.162f, -5.35f), insideShip: true, localPos: true);
		}
	}

	private static IEnumerator WaitForWiderShip(GameObject poster, GameObject poster2, GameObject poster4)
	{
		Diversity.mls.LogDebug((object)"Checking for WiderShip!");
		float time = Time.realtimeSinceStartup + 15f;
		yield return (object)new WaitUntil((Func<bool>)(() => ((Object)(object)GameObject.Find("ShipInsideBoth")) || ((Object)(object)GameObject.Find("MelanieShip")) || Time.realtimeSinceStartup >= time));
		if ((Object)(object)GameObject.Find("ShipInsideBoth") != (Object)null)
		{
			Diversity.mls.LogDebug((object)"WiderShip Detected!");
			if (GameObject.Find("ShipInsideBoth").activeSelf)
			{
				Diversity.mls.LogDebug((object)"WiderShip is active!");
				poster.transform.localPosition = new Vector3(-6.648f, 2.49f, -9.916f);
				poster.transform.localRotation = Quaternion.Euler(new Vector3(86.00002f, 0.0001223932f, 269.99994f));
				poster2.transform.localPosition = new Vector3(3.075f, 2.321f, -0.585f);
				poster2.transform.localRotation = Quaternion.Euler(new Vector3(89.68973f, 291.33038f, 49.73238f));
				poster4.transform.localPosition = new Vector3(1.139f, 2.628f, -14.1272f);
				poster4.transform.localRotation = Quaternion.Euler(new Vector3(82.978645f, 269.57513f, 847f / (float)Math.PI));
			}
		}
		else if ((Object)(object)GameObject.Find("MelanieShip") != (Object)null)
		{
			Diversity.mls.LogDebug((object)"MelanieShip Detected!");
			if (GameObject.Find("MelanieShip").activeSelf && FindInActiveObjectsByName("ShipInsideBoth").Length != 0)
			{
				Diversity.mls.LogDebug((object)"MelanieShip is active!");
				poster.transform.localPosition = new Vector3(8.372f, 2.289f, 1.676f);
				poster.transform.localRotation = Quaternion.Euler(new Vector3(86.00008f, 90f, 270f));
				poster2.transform.localPosition = new Vector3(1.77f, 2.25f, 0.762f);
				poster2.transform.localRotation = Quaternion.Euler(new Vector3(87.82013f, 269.99997f, 90.00099f));
				poster4.transform.localPosition = new Vector3(5.908f, 2.306f, -14.975f);
				poster4.transform.localRotation = Quaternion.Euler(new Vector3(82.97306f, 267.74652f, 267.6991f));
			}
			else if (GameObject.Find("MelanieShip").activeSelf)
			{
				poster.transform.localPosition = new Vector3(1.546f, 2.522f, -4.226f);
				poster.transform.localRotation = Quaternion.Euler(new Vector3(86.00008f, 90f, 270f));
				poster2.transform.localPosition = new Vector3(2.098f, 2.375659f, -2.237f);
				poster2.transform.localRotation = Quaternion.Euler(new Vector3(87.82013f, 270f, 90f));
			}
		}
	}

	private static GameObject[] FindInActiveObjectsByName(string name)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		List<GameObject> list = new List<GameObject>();
		Transform[] array = Resources.FindObjectsOfTypeAll<Transform>();
		for (int i = 0; i < array.Length; i++)
		{
			if ((int)((Object)array[i]).hideFlags == 0 && ((Object)((Component)array[i]).gameObject).name == name)
			{
				list.Add(((Component)array[i]).gameObject);
			}
		}
		return list.ToArray();
	}

	private static void Cpp_OnLoad(object sender, EventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		PostProcess val = new PostProcess("WalkerPass", ContentLoader.extraAssets.LoadAsset<Material>("Assets/custom/diversity/extras/materials/WalkerStains.mat"))
		{
			InjectionType = (InjectionType)6,
			Enabled = false,
			Priority = -0.05f
		};
		PostProcess val2 = new PostProcess("GlitchPass", ContentLoader.MainAssets.LoadAsset<Material>("Assets/custom/diversity/volumes/glitchPass.mat"))
		{
			InjectionType = (InjectionType)6
		};
		PostProcess val3 = new PostProcess("VignettePass", ContentLoader.MainAssets.LoadAsset<Material>("Assets/custom/diversity/volumes/Vignette.mat"))
		{
			InjectionType = (InjectionType)6,
			Priority = -0.2f
		};
		PostProcess val4 = new PostProcess("EyePass", ContentLoader.MainAssets.LoadAsset<Material>("Assets/custom/diversity/volumes/EyesClose.mat"))
		{
			InjectionType = (InjectionType)6,
			Priority = -0.3f
		};
		PostProcess val5 = new PostProcess("CameraPass", ContentLoader.MainAssets.LoadAsset<Material>("Assets/custom/diversity/volumes/Camera.mat"))
		{
			InjectionType = (InjectionType)6,
			Enabled = false,
			Priority = -0.1f
		};
		fullscreenPass2 = CustomPostProcessingManager.Instance.AddPostProcess(val2);
		fullscreenPass = CustomPostProcessingManager.Instance.AddPostProcess(val3);
		eyeFSPass = CustomPostProcessingManager.Instance.AddPostProcess(val4);
		cameraFSPass = CustomPostProcessingManager.Instance.AddPostProcess(val5);
		walkerFSPass = CustomPostProcessingManager.Instance.AddPostProcess(val);
		CustomPostProcessingManager.OnLoad -= Cpp_OnLoad;
	}

	public static void SetupAssets()
	{
		brackenRoomTiles.Add(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/bracken/rooms/prefabs/hall1.prefab"));
		brackenRoomTiles.Add(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/bracken/rooms/prefabs/hall2.prefab"));
		brackenRoomTiles.Add(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/bracken/rooms/prefabs/hall3.prefab"));
		brackenRoomTiles.Add(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/bracken/rooms/prefabs/hall4.prefab"));
		brackenRoomTiles.Add(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/bracken/rooms/prefabs/hall5.prefab"));
		brackenRoomTiles.Add(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/bracken/rooms/prefabs/hall6.prefab"));
		brackenRoomTiles.Add(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/bracken/rooms/prefabs/hall7.prefab"));
		brackenRoomTiles.Add(ContentLoader.MainAssets.LoadAsset<GameObject>("Assets/custom/diversity/bracken/rooms/prefabs/hall8.prefab"));
	}

	public static void ToggleWalkerDoor(bool state)
	{
		((Behaviour)it).enabled = !state;
		door.SetActive(!state);
		walkerDoor.SetActive(state);
	}

	public static void DisableSpeaker(AudioSource audio)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (audio.isPlaying && Configuration.speaker.Value && !speakerDisabled)
		{
			speakerDisabled = true;
			if (!played)
			{
				float time = DiversitySoundManager.PlaySoundFloat(DiversitySoundManager.SoundType.SpeakerShutOff, random: true, audio.volume, 1f, loop: false, ((Component)audio).transform.position);
				((MonoBehaviour)StartOfRound.Instance).StartCoroutine(EnableSpeaker(time));
			}
			else
			{
				speakerDisabled = false;
			}
		}
	}

	public static IEnumerator EnableSpeaker(float time)
	{
		yield return (object)new WaitForSeconds(time + 0.5f);
		speakerDisabled = false;
	}

	public static void PlayShipSpeaker(DiversitySoundManager.SoundType soundType, bool random = true)
	{
		if (random)
		{
			AudioClip randomAudioClipByType = DiversitySoundManager.GetRandomAudioClipByType(soundType);
			if (((Object)(object)randomAudioClipByType))
			{
				StartOfRound.Instance.speakerAudioSource.PlayOneShot(randomAudioClipByType);
			}
		}
		else
		{
			AudioClip audioClipByType = DiversitySoundManager.GetAudioClipByType(soundType);
			if (((Object)(object)audioClipByType))
			{
				StartOfRound.Instance.speakerAudioSource.PlayOneShot(audioClipByType);
			}
		}
	}

	public static void GenerateRoom(int seed, Vector3 startPos, GameObject test, List<GameObject> prefabs, GameObject start, GameObject end, bool isTest)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (Configuration.brakenSpace.Value)
		{
			global::DiversityDungeonGen.DiversityDungeonGen.WaitCoroutine(GenerateRoomRoutine(seed, startPos, test, prefabs, start, end, isTest));
		}
	}

	private static IEnumerator GenerateRoomRoutine(int seed, Vector3 startPos, GameObject test, List<GameObject> prefabs, GameObject start, GameObject end, bool isTest)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Diversity.mls.LogDebug((object)"Generating the Bracken room!");
		Random.InitState(seed);
		if (isTest)
		{
			Object.Instantiate<GameObject>(test, startPos, Quaternion.identity);
		}
		else
		{
			for (int i = 0; i < hallwayLength + 2; i++)
			{
				Diversity.mls.LogDebug((object)("Generating tile " + i + "!"));
				int random = Random.Range(0, 8);
				GameObject randomHall = prefabs[random];
				Vector3 newPos = startPos + new Vector3(0f, 0f, (float)(18 + 18 * i));
				GameObject hall;
				switch (i)
				{
				case 0:
					hall = Object.Instantiate<GameObject>(start, newPos, Quaternion.identity);
					braken = ((Component)hall.transform.Find("bracken")).gameObject;
					brakenV2 = braken.AddComponent<BrackenV2>();
					ambience = ((Component)hall.transform.Find("AmbienceAudio")).gameObject.GetComponent<AudioSource>();
					currentLayout.Add(hall);
					continue;
				case 21:
					hall = Object.Instantiate<GameObject>(end, newPos, Quaternion.identity);
					((Component)hall.transform.Find("brackendoor")).gameObject.AddComponent<BrackenDoor>();
					currentLayout.Add(hall);
					continue;
				}
				hall = Object.Instantiate<GameObject>(randomHall, newPos, Quaternion.identity);
				Transform light = hall.transform.Find("audio/lightbuzz");
				if (((Object)(object)light))
				{
					lightBuzz.Add(((Component)light).gameObject);
				}
				Transform obj = hall.transform.Find("steamaudio");
				if (((Object)(object)obj))
				{
					steamSounds.Add(((Component)obj).gameObject);
				}
				Transform kill = hall.transform.Find("KillTrigger");
				if (((Object)(object)kill))
				{
					((Component)kill).gameObject.AddComponent<KillTriggerDiversity>();
				}
				currentLayout.Add(hall);
			}
		}
		Diversity.mls.LogDebug((object)("Bracken room generated using seed: " + seed + "!"));
		StartOfRoundRevamp.Instance.FinishGeneratingBrackenRoomServerRpc(StartOfRound.Instance.localPlayerController.actualClientId);
		yield return 0;
	}

	public static void GenerateMaze()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		startTile = Object.Instantiate<GameObject>(ContentLoader.extraAssets.LoadAsset<GameObject>("Assets/custom/diversity/extras/prefabs/Tiles/StartTile.prefab"), new Vector3(2500f, -425f, 80f), Quaternion.identity);
		mazeAudio = ((Component)startTile.transform.Find("AudioMaze")).gameObject.GetComponent<AudioSource>();
		global::DiversityDungeonGen.DiversityDungeonGen.Instance.GenerateDungeon(StartOfRound.Instance.randomMapSeed, startTile.GetComponent<DungeonTile>(), 150, 30, 30, false);
		((MonoBehaviour)global::DiversityDungeonGen.DiversityDungeonGen.Instance).StartCoroutine(WaitForGeneration());
	}

	public static IEnumerator WaitForGeneration()
	{
		yield return (object)new WaitUntil((Func<bool>)(() => !global::DiversityDungeonGen.DiversityDungeonGen.generating));
		DungeonTile[] tiles = (from x in Object.FindObjectsOfType<DungeonTile>()
			where x.tileName != "Down Stairs" && x.tileName != "Up Stairs"
			select x).ToArray();
		float distance = 0f;
		TileLink furthestLink = null;
		DungeonTile[] array = tiles;
		foreach (DungeonTile tile in array)
		{
			TileLink[] links = tile.tileLinks.Where((TileLink x) => x.closed).ToArray();
			if (links.Length == 0)
			{
				continue;
			}
			TileLink[] array2 = links;
			foreach (TileLink link in array2)
			{
				float dist = Vector3.Distance(startTile.transform.position, ((Component)link).transform.position);
				if (dist > distance)
				{
					distance = dist;
					furthestLink = link;
				}
			}
		}
		if (((Object)(object)furthestLink))
		{
			Diversity.mls.LogDebug((object)"Found furthest link. Adding other door...");
			walkerDoor2 = Object.Instantiate<GameObject>(ContentLoader.extraAssets.LoadAsset<GameObject>("Assets/custom/diversity/extras/prefabs/Walker Door.prefab"), ((Component)furthestLink).transform);
			walkerDoor2.transform.localPosition = Vector3.zero;
			walkerDoor2.transform.localRotation = Quaternion.identity;
		}
		StartOfRoundRevamp.Instance.FinishGeneratingMazeServerRpc(StartOfRound.Instance.localPlayerController.actualClientId);
	}

	public static void CreateStairs(GameObject prefab, Vector3 postition)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (Configuration.walker.Value)
		{
			GameObject val = Object.Instantiate<GameObject>(prefab, postition, Quaternion.identity);
			manager = val.GetComponent<StairsManager>();
			manager.helmetContainer = GameObject.Find("Systems/Rendering/PlayerHUDHelmetModel");
			stairs = val;
		}
	}

	public static void ResetStairsAndBrackenRoom()
	{
		foreach (GameObject item in currentLayout)
		{
			Object.Destroy((Object)(object)item);
		}
		currentLayout.Clear();
		Object.Destroy((Object)(object)stairs);
	}

	public static void SetSpeakerLines()
	{
		StartOfRound instance = StartOfRound.Instance;
		if (Configuration.speaker.Value)
		{
			Random.InitState(instance.randomMapSeed);
			instance.shipIntroSpeechSFX = DiversitySoundManager.GetRandomAudioClipByType(DiversitySoundManager.SoundType.SpeakerWelcome);
			Random.InitState(instance.randomMapSeed);
			instance.zeroDaysLeftAlertSFX = DiversitySoundManager.GetRandomAudioClipByType(DiversitySoundManager.SoundType.SpeakerDays);
			Random.InitState(instance.randomMapSeed);
			instance.firedVoiceSFX = DiversitySoundManager.GetRandomAudioClipByType(DiversitySoundManager.SoundType.SpeakerEject);
		}
	}

	public static void ToggleEffects(bool on)
	{
		foreach (GameObject currentEffect in currentEffects)
		{
			currentEffect.SetActive(on);
		}
	}

	public static void TogglePlayers(bool on)
	{
		PlayerControllerB[] allPlayerScripts = StartOfRound.Instance.allPlayerScripts;
		foreach (PlayerControllerB val in allPlayerScripts)
		{
			if ((Object)(object)val != (Object)null && val.actualClientId != StartOfRound.Instance.localPlayerController.actualClientId && val.isPlayerControlled)
			{
				((Component)((Component)val).transform.Find("ScavengerModel")).gameObject.SetActive(on);
				((Component)((Component)val).transform.Find("PlayerPhysicsBox")).gameObject.SetActive(on);
			}
		}
		playersHidden = !on;
	}

	public static IEnumerator Blink()
	{
		Diversity.mls.LogDebug((object)"Blinking!");
		blinking = true;
		yield return (object)new WaitUntil((Func<bool>)(() => blinkingTime == 1f));
		yield return (object)new WaitForSeconds(0.3f);
		blinking = false;
		Diversity.mls.LogDebug((object)"Blinking stopped!");
	}
}
