using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Monsters;

public class CentipedeRevamp : MonoBehaviour
{
	private CentipedeAI centipede;

	public bool clinging = false;

	public int clicks = 0;

	private void Start()
	{
		centipede = ((Component)this).gameObject.GetComponent<CentipedeAI>();
	}

	private void Update()
	{
		if ((Object)(object)centipede.clingingToPlayer != (Object)null)
		{
			clinging = true;
		}
		else
		{
			clinging = false;
		}
		if (clicks >= Configuration.clickAmount.Value)
		{
			clicks = 0;
			clinging = false;
			centipede.StopClingingServerRpc(false);
			centipede.StopClingingClientRpc(false);
		}
	}
}
