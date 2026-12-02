using DiversityRemastered.Misc;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Patches;

public class BlobRevamp : MonoBehaviour
{
	public PullObjects pull;

	private void OnTriggerEnter(Collider col)
	{
		if (((Component)col).gameObject.CompareTag("PhysicsProp") && !pull.props.Contains(((Component)col).gameObject) && !((Object)(object)((Component)col).gameObject.GetComponent<CaveDwellerPhysicsProp>()))
		{
			pull.props.Add(((Component)col).gameObject);
		}
	}
}
