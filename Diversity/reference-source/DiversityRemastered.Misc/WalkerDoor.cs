using DiversityRemastered.Player;
using DunGen;
using GameNetcodeStuff;
using UnityEngine;
using Random = UnityEngine.Random;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Misc;

public class WalkerDoor : MonoBehaviour
{
	public static Vector3 lastPos = Vector3.zero;

	public void UseDoor(PlayerControllerB player)
	{
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)player != (Object)null))
		{
			return;
		}
		PlayerRevamp component = ((Component)player).GetComponent<PlayerRevamp>();
		((MonoBehaviour)this).StartCoroutine(DiversityManager.Blink());
		if (component.inMaze || component.inStairs)
		{
			component.inMaze = false;
			DiversityManager.mazeAudio.Stop();
			if (component.inStairs)
			{
				Diversity.mls.LogDebug((object)"Was in the stairs!");
				Door[] array = Object.FindObjectsOfType<Door>();
				Door val = array[Random.Range(0, array.Length)];
				player.TeleportPlayer(((Component)val).transform.position + ((Component)val).transform.forward, false, 0f, false, true);
				Diversity.mls.LogDebug((object)"Teleporting back to a random door!");
				component.inStairs = false;
				StairsManager stairsManager = Object.FindObjectOfType<StairsManager>();
				if (((Object)(object)stairsManager))
				{
					stairsManager.hasLeft = true;
				}
			}
			else
			{
				Diversity.mls.LogDebug((object)"Was in the maze!");
				player.TeleportPlayer(lastPos, false, 0f, false, true);
				Diversity.mls.LogDebug((object)"Teleporting back to the door!");
			}
		}
		else
		{
			component.mazeInterval = Time.realtimeSinceStartup;
			component.inMaze = true;
			DiversityManager.mazeAudio.Play();
			lastPos = ((Component)player).transform.position;
			player.TeleportPlayer(DiversityManager.startTile.transform.Find("StartPoint").position, false, 0f, false, true);
			Diversity.mls.LogDebug((object)"Teleporting to the maze!");
		}
	}
}
