using UnityEngine;

namespace DiversityRemastered.ScriptableObjects;

[CreateAssetMenu(fileName = "Diversity Enemy", menuName = "ScriptableObjects/DiversityEnemy")]
public class DiversityEnemy : ScriptableObject
{
	public int enemyMaxAmount;

	public bool spawnAffectedByHazardLevel = true;

	public bool spawnAffectedByCurrentTime = true;

	public bool spawnAffectedAverageInsanity = true;
}
