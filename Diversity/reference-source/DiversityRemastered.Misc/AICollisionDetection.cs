using DiversityRemastered.Monsters;
using GameNetcodeStuff;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Misc;

public class AICollisionDetection : MonoBehaviour, IHittable
{
	[HideInInspector]
	public DiversityAI mainScript;

	public string sourceName;

	public bool recieveDamage = true;

	public bool Hit(int force, Vector3 hitDirection, PlayerControllerB player = null, bool playHitSFX = false, int hitID = -1)
	{
		mainScript.OnHit(player, force, this);
		return true;
	}

	private void OnTriggerEnter(Collider col)
	{
		Debug.Log((object)("Diversity AI collision detection: " + ((Object)((Component)col).gameObject).name));
		PlayerControllerB player = default(PlayerControllerB);
		if (((Component)col).gameObject.TryGetComponent<PlayerControllerB>(out player) && ((Object)(object)mainScript))
		{
			mainScript.OnPlayerCollide(player, this);
		}
	}
}
