using DiversityRemastered.Monsters;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Misc;

public class DoorCollisionDetection : MonoBehaviour
{
	public LongBoiAI mainScript;

	private void OnTriggerEnter(Collider other)
	{
		if (((Component)other).CompareTag("InteractTrigger") && ((Object)((Component)other).transform.parent).name == "DoorMesh")
		{
			Diversity.mls.LogDebug((object)(((Object)((EnemyAI)mainScript).enemyType).name + " collided with a door!"));
			InteractTrigger component = ((Component)other).gameObject.GetComponent<InteractTrigger>();
			Animator component2 = ((Component)((Component)other).transform.parent).gameObject.GetComponent<Animator>();
			if (((Object)(object)component) && ((Object)(object)component2))
			{
				mainScript.OnCollideWithDoor(component);
			}
		}
	}
}
