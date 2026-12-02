using DiversityRemastered.Player;
using GameNetcodeStuff;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Misc;

public class ShipTeleporterRevamp : MonoBehaviour
{
	private void Update()
	{
		if (!((Object)(object)StartOfRound.Instance.mapScreen))
		{
			return;
		}
		PlayerControllerB targetedPlayer = StartOfRound.Instance.mapScreen.targetedPlayer;
		ShipTeleporter component = ((Component)this).gameObject.GetComponent<ShipTeleporter>();
		if (!((Object)(object)targetedPlayer == (Object)null) && ((Object)(object)component) && ((Object)(object)((Component)targetedPlayer).gameObject) && !component.isInverseTeleporter)
		{
			PlayerRevamp component2 = ((Component)targetedPlayer).gameObject.GetComponent<PlayerRevamp>();
			if ((Object)(object)component2 != (Object)null && (component2.kidnapped || component2.inStairs) && component.beamUpPlayerCoroutine != null)
			{
				((MonoBehaviour)this).StopCoroutine(component.beamUpPlayerCoroutine);
			}
		}
	}
}
