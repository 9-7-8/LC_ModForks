using DiversityRemastered.Player;
using GameNetcodeStuff;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Misc;

public class Poster : MonoBehaviour
{
	private PlayerControllerB player = null;

	private bool beingUsed = false;

	private void Update()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)player != (Object)null && Vector3.Distance(((Component)this).transform.position, ((Component)player).transform.position) >= 4f)
		{
			Use(player);
		}
	}

	public void Use(PlayerControllerB playerr)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		PlayerRevamp playerRevamp = default(PlayerRevamp);
		if (((Component)playerr).TryGetComponent<PlayerRevamp>(out playerRevamp))
		{
			beingUsed = !beingUsed;
			if (beingUsed)
			{
				player = playerr;
			}
			else
			{
				player = null;
			}
			MeshCollider val = default(MeshCollider);
			if (((Component)this).TryGetComponent<MeshCollider>(out val))
			{
				((Collider)val).enabled = !beingUsed;
			}
			playerr.IsInspectingItem = beingUsed;
			playerRevamp.forceLook = beingUsed;
			playerRevamp.forceLookPosition = ((Component)this).transform.position;
		}
	}
}
