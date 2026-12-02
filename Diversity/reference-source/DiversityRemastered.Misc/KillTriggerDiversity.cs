using GameNetcodeStuff;
using UnityEngine;

namespace DiversityRemastered.Misc;

internal class KillTriggerDiversity : MonoBehaviour
{
	public bool move = false;

	public CauseOfDeath cause = (CauseOfDeath)10;

	private void OnTriggerEnter(Collider col)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		PlayerControllerB val = default(PlayerControllerB);
		if (((Component)col).gameObject.TryGetComponent<PlayerControllerB>(out val))
		{
			Diversity.mls.LogInfo((object)"Player fell in a hole!");
			if ((int)cause != 10)
			{
				val.KillPlayer(Vector3.zero, false, cause, 0, default(Vector3));
			}
			else
			{
				val.KillPlayer(Vector3.zero, false, (CauseOfDeath)10, 0, default(Vector3));
			}
			((Behaviour)DiversityManager.ambience).enabled = false;
		}
	}
}
