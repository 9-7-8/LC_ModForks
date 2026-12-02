using DiversityRemastered.Player;
using GameNetcodeStuff;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Misc;

public class BrackenDoor : MonoBehaviour
{
	public int clicks = 0;

	public void CheckClicks(PlayerControllerB player)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		clicks++;
		if (clicks < 25)
		{
			return;
		}
		StartOfRoundRevamp component = ((Component)StartOfRound.Instance).gameObject.GetComponent<StartOfRoundRevamp>();
		PlayerRevamp component2 = ((Component)player).gameObject.GetComponent<PlayerRevamp>();
		if (((Object)(object)component) && ((Object)(object)component2))
		{
			player.TeleportPlayer(component.lastPosition, false, 0f, false, true);
			if (!player.isInsideFactory)
			{
				TimeOfDay.Instance.SetWeatherEffects();
			}
			component2.kidnapped = false;
			player.JumpToFearLevel(1f, true);
			((Component)((Component)player).gameObject.transform.Find("Misc").Find("MapDot")).gameObject.SetActive(true);
			clicks = 0;
		}
	}
}
