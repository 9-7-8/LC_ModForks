using GameNetcodeStuff;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Misc;

public class StairTeleporter : MonoBehaviour
{
	public StairsManager manager;

	public float offset;

	public bool floorIgnore = false;

	public int floorIndex = 0;

	public int offsetFloor = 0;

	private bool triggered;

	private int floorSeed = 0;

	private void OnTriggerEnter(Collider col)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		if (triggered)
		{
			return;
		}
		triggered = true;
		if (((Object)((Component)col).gameObject).name == "PlayerPhysicsBox")
		{
			PlayerControllerB component = ((Component)((Component)col).transform.parent).GetComponent<PlayerControllerB>();
			if (!((Object)(object)component))
			{
				return;
			}
			if ((Object)(object)component == (Object)(object)manager.player && (!floorIgnore || floorIndex != manager.floor))
			{
				Vector3 val = ((Component)component).transform.position + new Vector3(0f, offset, 0f);
				component.TeleportPlayer(val, false, 0f, false, true);
				manager.floor += offsetFloor;
				if (offsetFloor < 0)
				{
					manager.goingUp = true;
				}
				else
				{
					manager.goingUp = false;
				}
				manager.SetFloor();
			}
		}
		triggered = false;
	}
}
