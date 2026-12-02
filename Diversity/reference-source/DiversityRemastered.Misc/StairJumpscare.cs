using System.Collections;
using GameNetcodeStuff;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Misc;

public class StairJumpscare : MonoBehaviour
{
	public StairsManager manager;

	public GameObject walker;

	public bool needsLOS = false;

	public Transform LOSPos;

	public bool triggered = false;

	private void OnTriggerEnter(Collider col)
	{
		if (!(((Object)((Component)col).gameObject).name == "PlayerPhysicsBox"))
		{
			return;
		}
		PlayerControllerB component = ((Component)((Component)col).transform.parent).GetComponent<PlayerControllerB>();
		if (!((Object)(object)component) || !((Object)(object)component == (Object)(object)manager.player))
		{
			return;
		}
		if (needsLOS && !triggered)
		{
			if (!walker.activeSelf)
			{
				walker.SetActive(true);
			}
		}
		else if (!triggered)
		{
			triggered = true;
			((MonoBehaviour)this).StartCoroutine(Jumpscare());
		}
	}

	private void Update()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (!triggered && needsLOS && manager.player.HasLineOfSightToPosition(LOSPos.position, 45f, 60, -1f) && walker.activeSelf)
		{
			triggered = true;
			((MonoBehaviour)this).StartCoroutine(Jumpscare());
		}
	}

	private IEnumerator Jumpscare()
	{
		yield return (object)new WaitForSeconds(0.15f);
		walker.SetActive(true);
		DiversityManager.fullscreenPass2.fullscreenPassMaterial.SetFloat("_intensity", 1f);
		yield return (object)new WaitForSeconds(0.1f);
		DiversityManager.fullscreenPass2.fullscreenPassMaterial.SetFloat("_intensity", 0f);
		((MonoBehaviour)this).StartCoroutine(DiversityManager.Blink());
		DiversitySoundManager.PlaySoundBypass(DiversitySoundManager.SoundType.HeartBeat, random: false, 1f, 0f);
		walker.SetActive(false);
	}
}
