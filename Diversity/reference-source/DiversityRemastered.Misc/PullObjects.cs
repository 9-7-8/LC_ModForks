using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DiversityRemastered.Misc;

public class PullObjects : MonoBehaviour
{
	public List<GameObject> props = new List<GameObject>();

	private void Start()
	{
		DiversityManager.currentBlobs.Add(this);
	}

	private void Update()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		foreach (GameObject item in props.ToList())
		{
			bool flag = false;
			foreach (PullObjects item2 in DiversityManager.currentBlobs.ToList())
			{
				if ((Object)(object)item2 != (Object)(object)this && item2.props.Contains(item))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				item.transform.position = ((Component)this).transform.position;
			}
		}
	}
}
