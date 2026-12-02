using UnityEngine;

namespace DiversityRemastered.Items;

public class RadarBoosterItemRevamp : MonoBehaviour
{
	private RadarBoosterItem item;

	private void Start()
	{
		item = ((Component)this).gameObject.GetComponent<RadarBoosterItem>();
		DiversityManager.radarBoosters.Add(item);
	}

	private void OnDestroy()
	{
		DiversityManager.radarBoosters.Remove(item);
	}
}
