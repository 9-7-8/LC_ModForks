using GameNetcodeStuff;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Monsters;

public class BrackenV2 : MonoBehaviour
{
	public bool move = false;

	private void OnTriggerEnter(Collider col)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (((Object)((Component)col).gameObject).name == "PlayerPhysicsBox")
		{
			PlayerControllerB component = ((Component)((Component)col).transform.parent).GetComponent<PlayerControllerB>();
			Diversity.mls.LogDebug((object)"BrakenV2 collided with a player!");
			component.KillPlayer(Vector3.back * 4f, false, (CauseOfDeath)0, 0, default(Vector3));
		}
		else if (((Object)((Component)col).gameObject).name == "RoomCollider")
		{
			Animator component2 = ((Component)((Component)col).gameObject.transform.parent).GetComponent<Animator>();
			if (((Object)(object)component2))
			{
				component2.SetBool("lights", false);
			}
		}
	}

	private void Update()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (move)
		{
			((Component)this).transform.Translate(Vector3.forward * 8f * Time.deltaTime);
		}
	}
}
