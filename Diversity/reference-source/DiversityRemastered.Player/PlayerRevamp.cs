using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DiversityRemastered.Misc;
using DiversityRemastered.Monsters;
using GameNetcodeStuff;
using GraphicsAPI.CustomPostProcessing;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;
using Object = UnityEngine.Object;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;

namespace DiversityRemastered.Player;

public class PlayerRevamp : NetworkBehaviour
{
	public PlayerControllerB player;

	public bool isLocalPlayer = false;

	public bool dressGirlHaunt = false;

	public float dressGirlHauntTime = 0f;

	public float filter = 0f;

	public Light lastLight;

	public int lastID = 0;

	public bool isHaunted = false;

	public float hauntProximity = 0f;

	private float flashlightRandomFlicker = 0f;

	private float flashlightTimer = 0f;

	public bool wasHaunted = false;

	public bool kidnapped = false;

	public bool kidnapSequence = false;

	public float kidnapSequenceTime = 0f;

	public float flashlightTimeElapsed = 0f;

	public float voicesTime = 0f;

	public float voicesInterval = 1f;

	public float heartBeatInterval = 1f;

	public float heartBeatTime = 0f;

	public float heartBeatCooldown = 0f;

	private static float timeElapsed;

	private bool playersHidden = false;

	public List<Vector3> nearbySounds = new List<Vector3>();

	private float soundCheckInterval = 0f;

	private bool instanciated = false;

	public bool updated = false;

	private bool unfinished = false;

	public bool sinkingFromWalker = false;

	private float sinkingTime = 0f;

	public float insaneMultiplier = 0f;

	public bool inStairs = false;

	public bool inMaze = false;

	public float mazeInterval;

	public bool goingInsane = false;

	public float intervalInsanityTime = 0f;

	public float intervalInsanityDuration = 5f;

	public bool forceLook = false;

	public Vector3 forceLookPosition = Vector3.zero;

	public Rigidbody rb;

	private void Awake()
	{
		player = ((Component)this).GetComponent<PlayerControllerB>();
		((MonoBehaviour)this).StartCoroutine(WaitForLocalPlayer());
	}

	private void Start()
	{
		rb = ((Component)this).GetComponent<Rigidbody>();
	}

	public IEnumerator WaitForLocalPlayer()
	{
		yield return (object)new WaitUntil((Func<bool>)(() => (Object)(object)StartOfRound.Instance.localPlayerController != (Object)null));
		isLocalPlayer = (Object)(object)player == (Object)(object)StartOfRound.Instance.localPlayerController;
	}

	public void OnDeath()
	{
		if (!player.isPlayerDead)
		{
			return;
		}
		if (inStairs)
		{
			inStairs = false;
		}
		if (inMaze)
		{
			inMaze = false;
		}
		if (dressGirlHaunt)
		{
			dressGirlHaunt = false;
		}
		DiversityManager.TogglePlayers(on: true);
		if (isLocalPlayer)
		{
			DiversityManager.fullscreenPass2.fullscreenPassMaterial.SetFloat("_intensity", 0f);
			((CustomPass)DiversityManager.walkerFSPass).enabled = false;
			DiversityManager.walkerFSPass.fullscreenPassMaterial.SetFloat("_Stain_Intensity", 20f);
			DiversityManager.black.weight = 0f;
			DiversityManager.hauntedIntensity = 0f;
			if ((Object)(object)DiversityManager.mazeAudio != (Object)null && DiversityManager.mazeAudio.isPlaying)
			{
				DiversityManager.mazeAudio.Stop();
			}
			if ((Object)(object)DiversityManager.ambience != (Object)null)
			{
				((Behaviour)DiversityManager.ambience).enabled = false;
			}
			DiversityManager.ToggleEffects(on: true);
		}
	}

	private void Update()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe2: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_085c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0871: Unknown result type (might be due to invalid IL or missing references)
		//IL_0876: Unknown result type (might be due to invalid IL or missing references)
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_088d: Unknown result type (might be due to invalid IL or missing references)
		//IL_088f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0894: Unknown result type (might be due to invalid IL or missing references)
		//IL_0898: Unknown result type (might be due to invalid IL or missing references)
		//IL_089f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f43: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ada: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be0: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)player) || !player.isPlayerControlled || (Object)(object)DiversityManager.black == (Object)null || (Object)(object)DiversityManager.haunted == (Object)null || !CustomPostProcessingManager.Initialized)
		{
			return;
		}
		if (inMaze)
		{
			if (Time.realtimeSinceStartup >= mazeInterval + 60f)
			{
				Diversity.mls.LogDebug((object)"Damaging player in maze!");
				if (((NetworkBehaviour)player).IsOwner)
				{
					player.DamagePlayer(5, false, true, (CauseOfDeath)10, 0, false, default(Vector3));
				}
				insaneMultiplier += 0.1f;
				mazeInterval = Time.realtimeSinceStartup;
			}
			if (isLocalPlayer)
			{
				if (!DiversityManager.playersHidden)
				{
					DiversityManager.TogglePlayers(on: false);
				}
				((CustomPass)DiversityManager.walkerFSPass).enabled = true;
				DiversityManager.walkerFSPass.fullscreenPassMaterial.SetFloat("_Stain_Intensity", 1.25f);
				if (!DiversityManager.mazeAudio.isPlaying)
				{
					DiversityManager.mazeAudio.Play();
				}
			}
		}
		else if (DiversityManager.playersHidden)
		{
			DiversityManager.TogglePlayers(on: true);
		}
		if (kidnapped)
		{
			player.sprintMeter = 1f;
		}
		if (inStairs && isLocalPlayer)
		{
			if (IngamePlayerSettings.Instance.playerInput.actions.FindAction("Sprint", false) != null)
			{
				IngamePlayerSettings.Instance.playerInput.actions.FindAction("Sprint", false).Disable();
			}
			if (IngamePlayerSettings.Instance.playerInput.actions.FindAction("Jump", false) != null)
			{
				IngamePlayerSettings.Instance.playerInput.actions.FindAction("Jump", false).Disable();
			}
			player.sprintMeter = 0f;
			((CustomPass)DiversityManager.cameraFSPass).enabled = true;
			((CustomPass)DiversityManager.walkerFSPass).enabled = false;
		}
		else if (isLocalPlayer)
		{
			if (IngamePlayerSettings.Instance.playerInput.actions.FindAction("Sprint", false) != null)
			{
				IngamePlayerSettings.Instance.playerInput.actions.FindAction("Sprint", false).Enable();
			}
			if (IngamePlayerSettings.Instance.playerInput.actions.FindAction("Jump", false) != null)
			{
				IngamePlayerSettings.Instance.playerInput.actions.FindAction("Jump", false).Enable();
			}
			((CustomPass)DiversityManager.cameraFSPass).enabled = false;
			if (intervalInsanityTime + intervalInsanityDuration <= Time.realtimeSinceStartup)
			{
				intervalInsanityTime = Time.realtimeSinceStartup;
				intervalInsanityDuration = Random.Range(10f, 60f - 45f * insaneMultiplier);
				if (Random.value < 0.85f * insaneMultiplier)
				{
					Diversity.mls.LogDebug((object)"You are going insane!");
					if (!goingInsane)
					{
						((MonoBehaviour)this).StartCoroutine(InsaneSequence());
					}
				}
				else
				{
					Diversity.mls.LogDebug((object)"You are not going insane... Yet...");
				}
			}
		}
		if (Configuration.dressGirlRevamp.Value && Configuration.dressGirlIsolation.Value)
		{
			if (dressGirlHaunt && isLocalPlayer && !player.isPlayerDead)
			{
				heartBeatTime += Time.deltaTime;
				heartBeatCooldown += Time.deltaTime;
				dressGirlHauntTime += Time.deltaTime;
				voicesTime += Time.deltaTime;
				DiversityManager.black.weight = Mathf.Lerp(0f, 1f, dressGirlHauntTime / 19f);
				filter = Mathf.Lerp(0f, 1f, dressGirlHauntTime / 19f);
				if (!DiversityManager.playersHidden)
				{
					DiversityManager.TogglePlayers(on: false);
				}
				heartBeatInterval = Mathf.Lerp(1.5f, 0.5f, dressGirlHauntTime / 19f);
				voicesInterval = Mathf.Lerp(3f, 0.75f, dressGirlHauntTime / 19f);
				if (heartBeatTime >= heartBeatInterval)
				{
					DiversitySoundManager.PlaySoundBypass(DiversitySoundManager.SoundType.HeartBeat, random: false, 1f, 0f);
					heartBeatTime = 0f;
				}
				if (voicesTime >= voicesInterval)
				{
					DiversitySoundManager.PlaySoundBypass(DiversitySoundManager.SoundType.DressGirlSpeech, random: true, Mathf.Lerp(0.6f, 0f, dressGirlHauntTime / 15f), 0f, loop: false, RoundManager.Instance.GetRandomPositionInRadius(((Component)player).transform.position, 6f, 11f, (System.Random)null));
					voicesTime = 0f;
				}
			}
			else if (isLocalPlayer && !dressGirlHaunt)
			{
				dressGirlHauntTime = 0f;
				DiversityManager.black.weight = 0f;
				DiversityManager.hauntedIntensity = 0f;
				filter = 0f;
				heartBeatTime = 0f;
				heartBeatCooldown = 0f;
				heartBeatInterval = 1f;
				voicesInterval = 1f;
				voicesTime = 0f;
				if (DiversityManager.playersHidden)
				{
					DiversityManager.TogglePlayers(on: true);
				}
			}
		}
		if (sinkingFromWalker)
		{
			sinkingTime += Time.deltaTime;
			if (sinkingTime > 8f)
			{
				sinkingTime = 8f;
			}
			player.sinkingSpeedMultiplier = 0.1f;
			player.sinkingValue = sinkingTime / 8f * 0.9f;
			if (isLocalPlayer)
			{
				DiversityManager.black.weight = Mathf.Lerp(0f, 1f, sinkingTime / 9f);
				DiversityManager.sinkingIntensity = Mathf.Lerp(0f, 1f, sinkingTime / 8f);
				filter = Mathf.Lerp(0f, 1f, sinkingTime / 8f);
			}
		}
		else if (!dressGirlHaunt)
		{
			sinkingTime -= Time.deltaTime;
			if (sinkingTime > 5f)
			{
				sinkingTime = 5f;
			}
			else if (sinkingTime < 0f)
			{
				sinkingTime = 0f;
			}
			if (isLocalPlayer)
			{
				DiversityManager.black.weight = Mathf.Lerp(0f, 1f, sinkingTime / 5f);
				DiversityManager.sinkingIntensity = 0f;
				filter = Mathf.Lerp(0f, 1f, sinkingTime / 5f);
			}
		}
		if (kidnapSequence && isLocalPlayer)
		{
			DiversityManager.black.weight = Mathf.Clamp01(Mathf.Lerp(1.3f, 0f, kidnapSequenceTime / 8f));
			filter = Mathf.Clamp01(Mathf.Lerp(1.3f, 0f, kidnapSequenceTime / 8f));
			kidnapSequenceTime += Time.deltaTime;
		}
		else
		{
			kidnapSequenceTime = 0f;
		}
		if (forceLook)
		{
			Vector3 val = forceLookPosition - ((Component)player.gameplayCamera).transform.position;
			Vector3 val2 = ((Component)player.gameplayCamera).transform.InverseTransformDirection(val);
			Vector2 val3 = default(Vector2);
			val3 = new(val2.x, val2.y);
			player.CalculateNormalLookingInput(val3);
		}
		if (isLocalPlayer)
		{
			Transform transform = ((Component)player.gameplayCamera).transform;
			Ray val4 = default(Ray);
			val4 = new(transform.position, transform.forward);
			RaycastHit val5 = default(RaycastHit);
			if (Physics.Raycast(val4, out val5, Configuration.interactRange.Value, LayerMask.GetMask(new string[4] { "Enemies", "Room", "Terrain", "Railing" })))
			{
				if (((Object)((Component)val5.transform).gameObject).name == "brackendoor")
				{
					BrackenDoor component = ((Component)val5.transform).gameObject.GetComponent<BrackenDoor>();
					if (!((Object)(object)component))
					{
						return;
					}
					((Behaviour)DiversityManager.tipText).enabled = true;
					((TMP_Text)DiversityManager.tipText).text = "Break out! : [E]";
					((Behaviour)DiversityManager.holderBar).enabled = true;
					((Behaviour)DiversityManager.clickBar).enabled = true;
					((Graphic)DiversityManager.clickBar).rectTransform.sizeDelta = new Vector2(8f * (float)component.clicks / 1.5f, 20f);
				}
				else
				{
					if (!((Object)(object)val5.collider) || !((Object)(object)((Component)val5.collider).transform.parent))
					{
						return;
					}
					CentipedeRevamp centipedeRevamp = default(CentipedeRevamp);
					if (((Component)((Component)val5.collider).transform.parent).gameObject.TryGetComponent<CentipedeRevamp>(out centipedeRevamp) && centipedeRevamp.clinging)
					{
						((Behaviour)DiversityManager.tipText).enabled = true;
						((TMP_Text)DiversityManager.tipText).text = "Free from head : [E]";
						((Behaviour)DiversityManager.holderBar).enabled = true;
						((Behaviour)DiversityManager.clickBar).enabled = true;
						((Graphic)DiversityManager.clickBar).rectTransform.sizeDelta = new Vector2((float)(200 / Configuration.clickAmount.Value * centipedeRevamp.clicks) / 1.5f, 20f);
					}
				}
				PlayerActions.MovementActions movement = player.playerActions.Movement;
				if (movement.Interact.WasPressedThisFrame())
				{
					try
					{
						CentipedeRevamp centipedeRevamp2 = default(CentipedeRevamp);
						if (((Object)((Component)val5.transform).gameObject).name == "brackendoor")
						{
							BrackenDoor component2 = ((Component)val5.transform).gameObject.GetComponent<BrackenDoor>();
							if (!((Object)(object)component2))
							{
								return;
							}
							component2.CheckClicks(player);
						}
						else if (Configuration.centipedeRevamp.Value && ((Component)((Component)val5.collider).transform.parent).gameObject.TryGetComponent<CentipedeRevamp>(out centipedeRevamp2) && centipedeRevamp2.clinging)
						{
							centipedeRevamp2.clicks++;
							float value = Random.value;
							if (value < (float)(Configuration.hurtChance.Value / 100))
							{
								player.DamagePlayer(5, true, true, (CauseOfDeath)6, 0, false, default(Vector3));
							}
						}
					}
					catch (Exception)
					{
						Diversity.mls.LogDebug((object)"Interactor found nothing...");
					}
				}
			}
			else
			{
				((Behaviour)DiversityManager.tipText).enabled = false;
				((Behaviour)DiversityManager.holderBar).enabled = false;
				((Behaviour)DiversityManager.clickBar).enabled = false;
			}
		}
		soundCheckInterval += Time.deltaTime;
		if (soundCheckInterval >= 0.5f)
		{
			if (!((Object)(object)StartOfRoundRevamp.Instance) || !((Object)(object)StartOfRound.Instance) || !((Object)(object)StartOfRound.Instance.localPlayerController))
			{
				return;
			}
			foreach (GameObject item in DiversityManager.steamSounds.ToList())
			{
				if (!((Object)(object)item))
				{
					return;
				}
				bool flag = false;
				foreach (Vector3 item2 in nearbySounds.ToList())
				{
					if (item2 == item.transform.position)
					{
						flag = true;
					}
				}
				if (!flag && !instanciated)
				{
					DiversitySoundManager.CheckPosition(StartOfRound.Instance.localPlayerController);
					if (false)
					{
						return;
					}
					float num = Vector3.Distance(item.transform.position, DiversitySoundManager.CheckPosition(StartOfRound.Instance.localPlayerController));
					if (num < 32f)
					{
						DiversitySoundManager.PlaySound(DiversitySoundManager.SoundType.SteamLeak, random: false, 0.1f, 0f, loop: true, item.transform.position);
						nearbySounds.Add(item.transform.position);
						instanciated = true;
					}
				}
			}
			foreach (GameObject item3 in DiversityManager.lightBuzz.ToList())
			{
				if (!((Object)(object)item3))
				{
					return;
				}
				bool flag2 = false;
				foreach (Vector3 item4 in nearbySounds.ToList())
				{
					if (item4 == item3.transform.position)
					{
						flag2 = true;
					}
				}
				if (!flag2 && !instanciated)
				{
					DiversitySoundManager.CheckPosition(StartOfRound.Instance.localPlayerController);
					if (false)
					{
						return;
					}
					float num2 = Vector3.Distance(item3.transform.position, DiversitySoundManager.CheckPosition(StartOfRound.Instance.localPlayerController));
					if (num2 < 32f)
					{
						DiversitySoundManager.PlaySound(DiversitySoundManager.SoundType.LightBuzz, random: false, 0.4f, 0f, loop: true, item3.transform.position);
						nearbySounds.Add(item3.transform.position);
						instanciated = true;
					}
				}
			}
			foreach (GameObject item5 in DiversitySoundManager.Instance.current3Daudios.ToList())
			{
				if (!((Object)(object)item5))
				{
					return;
				}
				DiversitySoundManager.CheckPosition(StartOfRound.Instance.localPlayerController);
				if (false)
				{
					return;
				}
				float num3 = Vector3.Distance(item5.transform.position, DiversitySoundManager.CheckPosition(StartOfRound.Instance.localPlayerController));
				if (num3 > 36f)
				{
					Object.Destroy((Object)(object)item5);
					DiversitySoundManager.Instance.current3Daudios.Remove(item5);
				}
			}
			soundCheckInterval = 0f;
			instanciated = false;
		}
		if (dressGirlHaunt)
		{
			if (isLocalPlayer)
			{
				DiversityManager.hauntedIntensity = 1f;
			}
		}
		else if (isLocalPlayer)
		{
			DiversityManager.hauntedIntensity = 0f;
		}
		if (player.currentlyHeldObject is FlashlightItem || player.currentlyHeldObjectServer is FlashlightItem)
		{
			if (((Object)(object)player.currentlyHeldObject))
			{
				ref int reference = ref lastID;
				GrabbableObject currentlyHeldObject = player.currentlyHeldObject;
				reference = ((FlashlightItem)((currentlyHeldObject is FlashlightItem) ? currentlyHeldObject : null)).flashlightTypeID;
			}
			else if (((Object)(object)player.currentlyHeldObjectServer))
			{
				ref int reference2 = ref lastID;
				GrabbableObject currentlyHeldObjectServer = player.currentlyHeldObjectServer;
				reference2 = ((FlashlightItem)((currentlyHeldObjectServer is FlashlightItem) ? currentlyHeldObjectServer : null)).flashlightTypeID;
			}
		}
		if (Configuration.brakenFlashight.Value)
		{
			CheckFlashlight();
		}
	}

	public void CheckFlashlight()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		if (!isHaunted)
		{
			return;
		}
		foreach (FlashlightItem item in player.ItemSlots.Where((GrabbableObject x) => x is FlashlightItem))
		{
			FlashlightItem flashlightIntensity = item;
			SetFlashlightIntensity(flashlightIntensity);
			flashlightTimer += Time.deltaTime;
			if (flashlightTimer >= 0.2f)
			{
				flashlightRandomFlicker = Random.value;
			}
		}
	}

	private void SetFlashlightIntensity(FlashlightItem flashlight)
	{
		if (!((Object)(object)flashlight.flashlightBulb))
		{
			return;
		}
		if (isHaunted)
		{
			switch (flashlight.flashlightTypeID)
			{
			case 0:
				flashlight.flashlightBulb.intensity = Mathf.Clamp(486.8536f * (1f - flashlightRandomFlicker * hauntProximity - hauntProximity * 0.5f), 0f, 486.8536f);
				flashlight.flashlightBulb.range = Mathf.Clamp(55f * (1f - flashlightRandomFlicker * hauntProximity - hauntProximity * 0.5f), 0f, 55f);
				if (((Object)(object)player.helmetLight))
				{
					player.helmetLight.intensity = Mathf.Clamp(486.8536f * (1f - flashlightRandomFlicker * hauntProximity - hauntProximity * 0.5f), 0f, 486.8536f);
				}
				break;
			case 1:
				flashlight.flashlightBulb.intensity = Mathf.Clamp(397.9603f * (1f - flashlightRandomFlicker * hauntProximity - hauntProximity * 0.5f), 0f, 397.9603f);
				flashlight.flashlightBulb.range = Mathf.Clamp(17f * (1f - flashlightRandomFlicker * hauntProximity - hauntProximity * 0.5f), 0f, 17f);
				if (((Object)(object)player.helmetLight))
				{
					player.helmetLight.intensity = Mathf.Clamp(397.9603f * (1f - flashlightRandomFlicker * hauntProximity - hauntProximity * 0.5f), 0f, 397.9603f);
				}
				break;
			}
			return;
		}
		switch (flashlight.flashlightTypeID)
		{
		case 0:
			flashlight.flashlightBulb.intensity = 486.8536f;
			flashlight.flashlightBulb.range = 55f;
			if (((Object)(object)player.helmetLight))
			{
				player.helmetLight.intensity = 486.8536f;
			}
			break;
		case 1:
			flashlight.flashlightBulb.intensity = 397.9603f;
			flashlight.flashlightBulb.range = 17f;
			if (((Object)(object)player.helmetLight))
			{
				player.helmetLight.intensity = 397.9603f;
			}
			break;
		}
	}

	public IEnumerator InsaneSequence()
	{
		PlayerControllerB player = ((Component)this).gameObject.GetComponent<PlayerControllerB>();
		if (!((NetworkBehaviour)player).IsOwner || inStairs || kidnapped || inMaze || !player.isInsideFactory)
		{
			yield break;
		}
		goingInsane = true;
		yield return (object)new WaitUntil((Func<bool>)(() => !DiversityManager.blinking));
		((MonoBehaviour)this).StartCoroutine(DiversityManager.Blink());
		yield return (object)new WaitUntil((Func<bool>)(() => DiversityManager.blinkingTime == 1f));
		if ((double)insaneMultiplier < 0.5)
		{
			DiversitySoundManager.PlaySoundBypass(DiversitySoundManager.SoundType.LowEerie, random: true, 1f, 0f, loop: false, Vector3.zero, 0f);
		}
		else
		{
			DiversitySoundManager.PlaySoundBypass(DiversitySoundManager.SoundType.Eerie, random: true, 1f, 0f, loop: false, Vector3.zero, 0f);
		}
		((CustomPass)DiversityManager.walkerFSPass).enabled = true;
		DiversityManager.walkerFSPass.fullscreenPassMaterial.SetFloat("_Stain_Intensity", 3.5f - 1.5f * insaneMultiplier);
		PlayerControllerB[] allPlayerScripts = StartOfRound.Instance.allPlayerScripts;
		foreach (PlayerControllerB _player in allPlayerScripts)
		{
			if ((Object)(object)_player != (Object)null && _player.actualClientId != StartOfRound.Instance.localPlayerController.actualClientId && _player.isPlayerControlled)
			{
				((Component)((Component)_player).transform.Find("ScavengerModel")).gameObject.SetActive(false);
				((Component)((Component)_player).transform.Find("PlayerPhysicsBox")).gameObject.SetActive(false);
			}
		}
		DiversitySoundManager.PlaySoundBypass(DiversitySoundManager.SoundType.HeartBeat, random: false, 1f, 0f);
		if (insaneMultiplier >= 0.65f)
		{
			DiversityManager.ToggleWalkerDoor(state: true);
		}
		yield return (object)new WaitForSeconds(4f);
		yield return (object)new WaitUntil((Func<bool>)(() => !DiversityManager.blinking));
		((MonoBehaviour)this).StartCoroutine(DiversityManager.Blink());
		yield return (object)new WaitUntil((Func<bool>)(() => DiversityManager.blinkingTime == 1f));
		((CustomPass)DiversityManager.walkerFSPass).enabled = false;
		DiversitySoundManager.walkerEerie.volume = 0f;
		DiversitySoundManager.StopSound(DiversitySoundManager.walkerEerie);
		if (insaneMultiplier >= 0.65f)
		{
			DiversityManager.ToggleWalkerDoor(state: false);
		}
		PlayerControllerB[] allPlayerScripts2 = StartOfRound.Instance.allPlayerScripts;
		foreach (PlayerControllerB _player2 in allPlayerScripts2)
		{
			if ((Object)(object)_player2 != (Object)null && _player2.actualClientId != StartOfRound.Instance.localPlayerController.actualClientId)
			{
				((Component)((Component)_player2).transform.Find("ScavengerModel")).gameObject.SetActive(true);
				((Component)((Component)_player2).transform.Find("PlayerPhysicsBox")).gameObject.SetActive(true);
			}
		}
		goingInsane = false;
	}

	public void ToggleRadarDot(bool on)
	{
		((Component)player.mapRadarDotAnimator).gameObject.SetActive(on);
	}

	public void ResetPlayer()
	{
		updated = false;
		nearbySounds.ToList().Clear();
		kidnapped = false;
		inStairs = false;
		inMaze = false;
		insaneMultiplier = 0f;
		if (isLocalPlayer)
		{
			DiversityManager.fullscreenPass2.fullscreenPassMaterial.SetFloat("_intensity", 0f);
		}
		ToggleRadarDot(on: true);
	}

	public IEnumerator KidnapSequence(FlowermanAI bracken)
	{
		yield return (object)new WaitForSeconds(0.7f);
		kidnapSequence = true;
		((MonoBehaviour)bracken).StopCoroutine(bracken.killAnimation());
	}

	public override void __initializeVariables()
	{
		((NetworkBehaviour)this).__initializeVariables();
	}

	public override void __initializeRpcs()
	{
		((NetworkBehaviour)this).__initializeRpcs();
	}

	public override string __getTypeName()
	{
		return "PlayerRevamp";
	}
}
