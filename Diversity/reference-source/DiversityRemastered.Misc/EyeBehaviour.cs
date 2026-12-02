using DiversityRemastered.Player;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Misc;

public class EyeBehaviour : MonoBehaviour
{
	public StairsManager manager;

	public Transform eyes;

	private float timeLooking = 0f;

	private bool disabled = false;

	private void Update()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		PlayerRevamp component = ((Component)manager.player).GetComponent<PlayerRevamp>();
		if (disabled)
		{
			component.forceLook = false;
			component.forceLookPosition = Vector3.zero;
		}
		if (!((Object)(object)component) || manager.player.isPlayerDead || disabled)
		{
			return;
		}
		float num = Vector3.Distance(eyes.position, ((Component)manager.player.gameplayCamera).transform.position);
		eyes.LookAt(((Component)manager.player.gameplayCamera).transform.position);
		if (num < 8f && manager.player.HasLineOfSightToPosition(eyes.position, 45f, 60, -1f))
		{
			timeLooking += Time.deltaTime;
			component.forceLook = true;
			component.forceLookPosition = eyes.position;
			manager.player.JumpToFearLevel(Mathf.Clamp01(timeLooking / 10f), true);
			DiversityManager.staticIntensity = Mathf.Lerp(manager.GetStaticAmount(), 1f, Mathf.Clamp01(timeLooking / 10f));
			if (timeLooking >= 10f)
			{
				manager.player.KillPlayer(Vector3.zero, true, (CauseOfDeath)10, 1, default(Vector3));
				timeLooking = 0f;
				component.forceLook = false;
				component.forceLookPosition = Vector3.zero;
				disabled = true;
			}
		}
		else
		{
			timeLooking = 0f;
			component.forceLook = false;
			component.forceLookPosition = Vector3.zero;
			manager.SetStaticAmount();
		}
	}
}
