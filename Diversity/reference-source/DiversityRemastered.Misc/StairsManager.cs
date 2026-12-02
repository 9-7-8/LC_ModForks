using System;
using System.Collections;
using System.Linq;
using DiversityRemastered.Items;
using GameNetcodeStuff;
using LCCutscene;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;
using Object = UnityEngine.Object;
using UnityEngine.Rendering.HighDefinition;

namespace DiversityRemastered.Misc;

public class StairsManager : MonoBehaviour
{
	public Transform startPosition;

	public int floor = 1;

	private bool settingFloor = false;

	private bool doingStatic = false;

	private bool doingFlickering = false;

	public bool hasLeft = false;

	public GameObject escapeDoor;

	private bool lightSetUp = false;

	public bool started;

	public bool goingUp = false;

	public GameObject light;

	public GameObject helmetContainer;

	public PlayerControllerB player = null;

	private bool playerReset = false;

	public float stairInterval = 4f;

	private float stairCurrentInterval = 0f;

	public AudioSource mainSource;

	public AudioSource lowAmbienceSource;

	public AudioSource midAmbienceSource;

	public AudioSource highAmbienceSource;

	public AudioSource shortAmbienceSource;

	public AudioSource rumbleSource;

	public AudioSource sfxSource;

	public AudioClip mainAmbience;

	public AudioClip[] lowAmbience = (AudioClip[])(object)new AudioClip[1];

	public AudioClip[] midAmbience = (AudioClip[])(object)new AudioClip[3];

	public AudioClip[] highAmbience = (AudioClip[])(object)new AudioClip[1];

	public AudioClip[] shortAmbience = (AudioClip[])(object)new AudioClip[3];

	public AudioClip[] rumbleSounds = (AudioClip[])(object)new AudioClip[2];

	public AudioClip[] sfxSounds = (AudioClip[])(object)new AudioClip[2];

	private float lowBaseInterval = 0f;

	private float lowRandomInterval = 0f;

	private float lowBaseCurrentInterval = 0f;

	private float midBaseInterval = 0f;

	private float midRandomInterval = 0f;

	private float midBaseCurrentInterval = 0f;

	private float highBaseInterval = 0f;

	private float highRandomInterval = 0f;

	private float highBaseCurrentInterval = 0f;

	private float shortBaseInterval = 0f;

	private float shortRandomInterval = 0f;

	private float shortBaseCurrentInterval = 0f;

	public MeshRenderer[] meshes;

	public GameObject[] bloodAnomalies;

	public GameObject[] paintingAnomalies;

	public GameObject[] stairLayouts;

	public GameObject[] randomObjects;

	private Material cameraMaterial;

	private int floorSeed = 0;

	private int stairSeed = 0;

	private int startFloor = 0;

	private int lowAmbienceFloor = 0;

	private int midAmbienceFloor = 0;

	private int highAmbienceFloor = 0;

	private int maxFloor = 0;

	private int rednessThreshold = 0;

	private float rednessAmount = 0f;

	private bool rednessEnabled = false;

	private bool isMovementHindered = false;

	private int ambienceLevel = 0;

	private float interval = 30f;

	public StairJumpscare stairJumpscare;

	public StairJumpscare wallJumpscare;

	public StairJumpscare walkerJumpscare;

	public GameObject eyes;

	public GameObject cutsceneObject;

	public Transform cutsceneTransform;

	public Animator cutsceneAnimator;

	public Transform eyeDiskPos;

	public FloppyDisk eyeDisk;

	public int diskFloor = 999;

	private void Start()
	{
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		Random.InitState(StartOfRound.Instance.randomMapSeed);
		stairSeed = Random.Range(1, 1000000);
		Random.InitState(stairSeed + 8000);
		startFloor = (int)((float)Random.Range(3, 10) * Mathf.Clamp(Configuration.stairsLengthMultiplier.Value, 0.25f, 2f));
		Random.InitState(stairSeed + 1000);
		lowAmbienceFloor = (int)((float)Random.Range(2, 6) * Mathf.Clamp(Configuration.stairsLengthMultiplier.Value, 0.25f, 2f));
		Random.InitState(stairSeed + 5000);
		midAmbienceFloor = (int)((float)Random.Range(7, 8) * Mathf.Clamp(Configuration.stairsLengthMultiplier.Value, 0.25f, 2f));
		Random.InitState(stairSeed + 10000);
		highAmbienceFloor = (int)((float)Random.Range(8, 12) * Mathf.Clamp(Configuration.stairsLengthMultiplier.Value, 0.25f, 2f));
		Random.InitState(stairSeed + 66600);
		rednessThreshold = (int)((float)Random.Range(13, 15) * Mathf.Clamp(Configuration.stairsLengthMultiplier.Value, 0.25f, 2f));
		Random.InitState(stairSeed + 99900);
		maxFloor = (int)((float)Random.Range(15, 30) * Mathf.Clamp(Configuration.stairsLengthMultiplier.Value, 0.25f, 2f));
		floorSeed = stairSeed + StartOfRound.Instance.randomMapSeed + floor;
		cameraMaterial = DiversityManager.cameraFSPass.fullscreenPassMaterial;
		mainSource.clip = ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Stairs/Audios/Main Ambience/main.ogg");
		lowAmbience[0] = ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Stairs/Audios/Low Ambience/low1.ogg");
		midAmbience[0] = ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Stairs/Audios/Mid Ambience/mid1.ogg");
		midAmbience[1] = ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Stairs/Audios/Mid Ambience/mid2.ogg");
		midAmbience[2] = ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Stairs/Audios/Mid Ambience/mid3.ogg");
		highAmbience[0] = ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Stairs/Audios/High Ambience/high1.ogg");
		shortAmbience[0] = ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Stairs/Audios/Short Ambience/short1.ogg");
		shortAmbience[1] = ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Stairs/Audios/Short Ambience/short2.ogg");
		shortAmbience[2] = ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Stairs/Audios/Short Ambience/short3.ogg");
		rumbleSounds[0] = ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Stairs/Audios/Rumble/Rumble1.ogg");
		rumbleSounds[1] = ContentLoader.MainAssets.LoadAsset<AudioClip>("Assets/custom/diversity/Stairs/Audios/Rumble/Rumble2.ogg");
		SetAmbienceIntervals();
		if (!doingStatic)
		{
			SetStaticAmount();
		}
		if (((NetworkBehaviour)StartOfRound.Instance).IsOwner)
		{
			eyeDisk = DiversityManager.SpawnDisk("Sub-12", eyeDiskPos.position);
		}
		else
		{
			((MonoBehaviour)this).StartCoroutine(WaitForDisk());
		}
		for (int i = 0; i < maxFloor; i++)
		{
			if (RollChanceWithOffsetOnSetFloor(383, i) <= RollChanceBasedOnFloorSeedOnSetFloor(0.33f, i) && i <= maxFloor)
			{
				diskFloor = i;
				break;
			}
		}
	}

	public IEnumerator WaitForDisk()
	{
		float timeout = Time.realtimeSinceStartup + 15f;
		yield return (object)new WaitUntil((Func<bool>)(() => Object.FindObjectsOfType<FloppyDisk>().Any((FloppyDisk x) => ((Object)((Component)x).gameObject).name.Contains("Sub-12")) || Time.realtimeSinceStartup >= timeout));
		if (Object.FindObjectsOfType<FloppyDisk>().Any((FloppyDisk x) => ((Object)((Component)x).gameObject).name.Contains("Sub-12")))
		{
			eyeDisk = Object.FindObjectsOfType<FloppyDisk>()[0];
			if (((GrabbableObject)eyeDisk).isPocketed || (Object)(object)((GrabbableObject)eyeDisk).playerHeldBy != (Object)null || Vector3.Distance(((Component)eyeDisk).transform.position, ((Component)this).transform.position) > 10f)
			{
				((Component)eyeDisk).gameObject.SetActive(true);
				eyeDisk = null;
			}
		}
	}

	private void OnDestroy()
	{
		if (((NetworkBehaviour)StartOfRound.Instance).IsOwner && ((Object)(object)eyeDisk))
		{
			NetworkObject componentInChildren = ((Component)eyeDisk).gameObject.GetComponentInChildren<NetworkObject>();
			if (componentInChildren.IsSpawned)
			{
				componentInChildren.Despawn(true);
			}
		}
	}

	private void Update()
	{
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		if (((Object)(object)eyeDisk) && (((GrabbableObject)eyeDisk).isPocketed || (Object)(object)((GrabbableObject)eyeDisk).playerHeldBy != (Object)null))
		{
			eyeDisk = null;
		}
		if (floor != diskFloor)
		{
			if (((Object)(object)eyeDisk))
			{
				((Component)eyeDisk).gameObject.SetActive(false);
			}
		}
		else if (((Object)(object)eyeDisk))
		{
			((Component)eyeDisk).gameObject.SetActive(true);
		}
		if (!((Object)(object)player) || playerReset || (Object)(object)player != (Object)(object)StartOfRound.Instance.localPlayerController)
		{
			return;
		}
		if (player.isPlayerDead || hasLeft)
		{
			lowAmbienceSource.Stop();
			midAmbienceSource.Stop();
			highAmbienceSource.Stop();
			shortAmbienceSource.Stop();
			rumbleSource.Stop();
			if (!playerReset)
			{
				if ((Object)(object)player == (Object)(object)StartOfRound.Instance.localPlayerController)
				{
					DiversityManager.shakeIntensity = 0f;
					((CustomPass)DiversityManager.cameraFSPass).enabled = false;
					HUDManager.Instance.HideHUD(false);
					((Component)SoundManager.Instance.ambienceAudio).gameObject.SetActive(true);
					((Component)SoundManager.Instance.ambienceAudioNonDiagetic).gameObject.SetActive(true);
					((Component)helmetContainer.transform.Find("ScavengerHelmet")).gameObject.SetActive(true);
					rednessEnabled = false;
					if (isMovementHindered)
					{
						PlayerControllerB obj = player;
						obj.isMovementHindered--;
						player.hinderedMultiplier = 1f;
						isMovementHindered = false;
					}
				}
				playerReset = true;
			}
		}
		Light component = light.GetComponent<Light>();
		if (doingFlickering && !CutsceneManager.Instance.cutscenePlaying)
		{
			component.intensity = Mathf.Clamp01(Random.Range(-0.2f, 1f)) * 150f;
		}
		else if (CutsceneManager.Instance.cutscenePlaying)
		{
			component.intensity = 50f;
		}
		else
		{
			component.intensity = 150f;
		}
		if (!mainSource.isPlaying && !player.isPlayerDead)
		{
			mainSource.Play();
		}
		else if (player.isPlayerDead)
		{
			mainSource.Stop();
		}
		if (started && !player.isPlayerDead)
		{
			stairCurrentInterval += Time.deltaTime;
			if (started && !lightSetUp)
			{
				lightSetUp = true;
				light.transform.SetParent(helmetContainer.transform);
				light.transform.localPosition = Vector3.zero;
				light.GetComponent<Light>().intensity = 200f;
			}
			if (rednessEnabled)
			{
				rednessAmount = Mathf.Lerp(rednessAmount, 0.8f, Time.deltaTime * 2f);
				cameraMaterial.SetFloat("_redness", rednessAmount);
			}
			else
			{
				rednessAmount = Mathf.Lerp(rednessAmount, 0f, Time.deltaTime * 2f);
				cameraMaterial.SetFloat("_redness", rednessAmount);
			}
			TryPlayingAmbiences();
			if (stairCurrentInterval >= stairInterval)
			{
				stairCurrentInterval = 0f;
				DoStairsInterval();
			}
		}
	}

	public void SetFloor()
	{
		if (!((Object)(object)player) || playerReset || !started || player.isPlayerDead)
		{
			return;
		}
		settingFloor = true;
		stairJumpscare.triggered = false;
		wallJumpscare.triggered = false;
		walkerJumpscare.triggered = false;
		floorSeed = stairSeed + StartOfRound.Instance.randomMapSeed + floor;
		if (floor >= lowAmbienceFloor)
		{
			ambienceLevel = 1;
		}
		if (floor >= midAmbienceFloor)
		{
			ambienceLevel = 2;
		}
		if (floor >= highAmbienceFloor)
		{
			ambienceLevel = 3;
		}
		if (floor >= rednessThreshold)
		{
			rednessEnabled = true;
			if (!isMovementHindered)
			{
				PlayerControllerB obj = player;
				obj.isMovementHindered++;
				player.hinderedMultiplier = 1.1f;
				isMovementHindered = true;
			}
		}
		else
		{
			rednessEnabled = false;
			if (isMovementHindered)
			{
				PlayerControllerB obj2 = player;
				obj2.isMovementHindered--;
				player.hinderedMultiplier = 1f;
				isMovementHindered = false;
			}
		}
		SetMossAmount();
		SetStaticAmount();
		SetAmbienceIntervals();
		int num = 0;
		bool flag = floor >= startFloor && floor < maxFloor;
		if (flag)
		{
			float num2 = RollChanceWithOffset(32);
			float num3 = RollChanceWithOffset(82);
			float num4 = RollChanceWithOffset(19);
			stairJumpscare.walker.SetActive(false);
			wallJumpscare.walker.SetActive(false);
			walkerJumpscare.walker.SetActive(false);
			if (num2 <= RollChanceBasedOnFloorSeed(0.33f))
			{
				((Component)stairJumpscare).gameObject.SetActive(true);
				num++;
			}
			else
			{
				((Component)stairJumpscare).gameObject.SetActive(false);
			}
			if (num3 <= RollChanceBasedOnFloorSeed(0.33f))
			{
				((Component)wallJumpscare).gameObject.SetActive(true);
				num++;
			}
			else
			{
				((Component)wallJumpscare).gameObject.SetActive(false);
			}
			if (num4 <= RollChanceBasedOnFloorSeed(0.33f))
			{
				((Component)walkerJumpscare).gameObject.SetActive(true);
				num++;
			}
			else
			{
				((Component)walkerJumpscare).gameObject.SetActive(false);
			}
			if (goingUp)
			{
				stairJumpscare.triggered = true;
				wallJumpscare.triggered = true;
				walkerJumpscare.triggered = true;
			}
			else
			{
				stairJumpscare.triggered = false;
				wallJumpscare.triggered = false;
				walkerJumpscare.triggered = false;
			}
		}
		if (floor >= maxFloor)
		{
		}
		string text = "None";
		if (ambienceLevel == 0)
		{
			text = "None";
		}
		else if (ambienceLevel == 1)
		{
			text = "Low";
		}
		else if (ambienceLevel == 2)
		{
			text = "Mid";
		}
		else if (ambienceLevel >= 3)
		{
			text = "High";
		}
		SetAnomalies();
		SetStairsLayout();
		SetStairsObjects();
		escapeDoor.SetActive(floor == maxFloor);
		Diversity.mls.LogDebug((object)$"Current floor: {floor}");
		Diversity.mls.LogDebug((object)$"Current floor seed: {floorSeed}");
		Diversity.mls.LogDebug((object)("Setting ambience level to: " + text));
		Diversity.mls.LogDebug((object)$"Setting redness to: {rednessEnabled}");
		Diversity.mls.LogDebug((object)$"Setting player hindered to: {rednessEnabled}");
		Diversity.mls.LogDebug((object)$"ignoring jumpscares: {!flag}");
		Diversity.mls.LogDebug((object)$"Setting jumpscare amount to: {num}");
		settingFloor = false;
	}

	private void TryPlayingAmbiences()
	{
		if (ambienceLevel >= 1)
		{
			if (!lowAmbienceSource.isPlaying)
			{
				lowBaseCurrentInterval += Time.deltaTime;
				if (lowBaseCurrentInterval >= lowRandomInterval)
				{
					lowBaseCurrentInterval = 0f;
					AudioClip val = lowAmbience[Random.Range(0, lowAmbience.Length)];
					lowAmbienceSource.PlayOneShot(val);
				}
			}
			if (!shortAmbienceSource.isPlaying)
			{
				shortBaseCurrentInterval += Time.deltaTime;
				if (shortBaseCurrentInterval >= shortRandomInterval)
				{
					shortBaseCurrentInterval = 0f;
					AudioClip val2 = shortAmbience[Random.Range(0, shortAmbience.Length)];
					shortAmbienceSource.PlayOneShot(val2);
				}
			}
		}
		if (ambienceLevel >= 2 && !midAmbienceSource.isPlaying)
		{
			midBaseCurrentInterval += Time.deltaTime;
			if (midBaseCurrentInterval >= midRandomInterval)
			{
				midBaseCurrentInterval = 0f;
				AudioClip val3 = midAmbience[Random.Range(0, midAmbience.Length)];
				midAmbienceSource.PlayOneShot(val3);
			}
		}
		if (ambienceLevel >= 3 && !highAmbienceSource.isPlaying)
		{
			highBaseCurrentInterval += Time.deltaTime;
			if (highBaseCurrentInterval >= highRandomInterval)
			{
				highBaseCurrentInterval = 0f;
				AudioClip val4 = highAmbience[Random.Range(0, highAmbience.Length)];
				highAmbienceSource.PlayOneShot(val4);
			}
		}
	}

	private void DoStairsInterval()
	{
		if (((Object)(object)player) && !playerReset && !((Object)(object)player != (Object)(object)StartOfRound.Instance.localPlayerController) && started && !player.isPlayerDead)
		{
			Diversity.mls.LogMessage((object)"DOING STAIRS INTERVAL!");
			SetRandomAmbienceIntervals();
			if (Random.value <= 0.05f && ambienceLevel >= 1 && !rumbleSource.isPlaying)
			{
				DoRumble();
			}
			if (Random.value <= 0.05f && ambienceLevel >= 1)
			{
				CreateStatic();
			}
			if (Random.value <= 0.05f && ambienceLevel >= 1)
			{
				Flicker();
			}
		}
	}

	private void SetAnomalies()
	{
		Random.InitState(floorSeed);
		GameObject[] array = bloodAnomalies;
		foreach (GameObject val in array)
		{
			if (Random.value <= (float)floor / (float)maxFloor)
			{
				val.SetActive(true);
			}
			else
			{
				val.SetActive(false);
			}
		}
	}

	private void SetStairsLayout()
	{
		Random.InitState(floorSeed);
		int num = Random.Range(0, stairLayouts.Length);
		GameObject val = stairLayouts[num];
		GameObject[] array = stairLayouts;
		foreach (GameObject val2 in array)
		{
			if ((Object)(object)val2 != (Object)(object)val)
			{
				val2.SetActive(false);
			}
		}
		val.SetActive(true);
		if (((Object)val).name == "cracked")
		{
			float num2 = RollChanceWithOffset(383);
			if (num2 <= RollChanceBasedOnFloorSeed(0.33f))
			{
				eyes.SetActive(true);
			}
			else
			{
				eyes.SetActive(false);
			}
		}
		else
		{
			eyes.SetActive(false);
		}
	}

	private void SetStairsObjects()
	{
		Random.InitState(floorSeed);
		GameObject[] array = randomObjects;
		foreach (GameObject val in array)
		{
			if (Random.value <= 0.2f)
			{
				val.SetActive(true);
			}
			else
			{
				val.SetActive(false);
			}
		}
	}

	private void SetAmbienceIntervals()
	{
		lowBaseInterval = 15f + ((float)ambienceLevel - 1f) * 5f;
		midBaseInterval = 25f - ((float)ambienceLevel - 1f) * 5f;
		highBaseInterval = 15f - ((float)ambienceLevel - 1f) * 5f;
		shortBaseInterval = 40f - ((float)ambienceLevel - 1f) * 15f;
	}

	private void SetRandomAmbienceIntervals()
	{
		lowRandomInterval = lowBaseInterval + Random.Range(2f, 5f);
		midRandomInterval = midBaseInterval + Random.Range(2f, 15f);
		highRandomInterval = highBaseInterval + Random.Range(2f, 15f);
		shortRandomInterval = shortBaseInterval + Random.Range(1f, 10f);
	}

	private float RollChanceBasedOnFloorSeed(float maxCap)
	{
		Random.InitState(floorSeed);
		return Mathf.Clamp(Random.Range(0.05f, 0.1f) + 0.01f * (float)floor, 0f, maxCap);
	}

	private float RollChanceBasedOnFloorSeedOnSetFloor(float maxCap, int _floor)
	{
		Random.InitState(stairSeed + StartOfRound.Instance.randomMapSeed + _floor);
		return Mathf.Clamp(Random.Range(0.05f, 0.1f) + 0.01f * (float)_floor, 0f, maxCap);
	}

	private float RollChanceWithOffset(int offset)
	{
		Random.InitState(floorSeed + offset);
		return Random.value;
	}

	private float RollChanceWithOffsetOnSetFloor(int offset, int _floor)
	{
		Random.InitState(stairSeed + StartOfRound.Instance.randomMapSeed + _floor + offset);
		return Random.value;
	}

	public void SetStaticAmount()
	{
		DiversityManager.staticIntensity = GetStaticAmount();
	}

	public float GetStaticAmount()
	{
		return Mathf.Clamp01((float)floor / ((float)maxFloor - 20f) + 0.05f) * 0.075f;
	}

	private void SetMossAmount()
	{
		MeshRenderer[] array = meshes;
		foreach (MeshRenderer val in array)
		{
			Material[] materials = ((Renderer)val).materials;
			Material[] array2 = materials;
			foreach (Material val2 in array2)
			{
				val2.SetFloat("_moss", Mathf.Clamp01((float)floor / ((float)maxFloor - 20f)) * 0.9f);
			}
		}
	}

	private void DoRumble()
	{
		rumbleSource.PlayOneShot(rumbleSounds[Random.Range(0, rumbleSounds.Length)]);
		((MonoBehaviour)this).StartCoroutine(LongShake());
	}

	private void CreateStatic()
	{
		((MonoBehaviour)this).StartCoroutine(StaticNoise());
	}

	private void Flicker()
	{
		((MonoBehaviour)this).StartCoroutine(FlickeringCamera());
	}

	private IEnumerator LongShake()
	{
		yield return (object)new WaitForSeconds(0.25f);
		DiversityManager.shakeIntensity = 0.1f;
		yield return (object)new WaitForSeconds(3f);
		DiversityManager.shakeIntensity = 0f;
	}

	private IEnumerator StaticNoise()
	{
		doingStatic = true;
		DiversityManager.staticIntensity = 0.4f;
		yield return (object)new WaitForSeconds(1f);
		doingStatic = false;
		SetStaticAmount();
	}

	private IEnumerator FlickeringCamera()
	{
		doingFlickering = true;
		yield return (object)new WaitForSeconds(1f);
		doingFlickering = false;
	}
}
