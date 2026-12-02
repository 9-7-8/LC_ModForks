using System.Collections.Generic;
using System.Linq;
using DiversityRemastered.Monsters;
using DiversityRemastered.Patches;
using DiversityRemastered.ScriptableObjects;
using GameNetcodeStuff;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;
using Object = UnityEngine.Object;
using UnityEngine.SceneManagement;

namespace DiversityRemastered.Misc;

public class DiversityAIManager : NetworkBehaviour
{
	private static List<GameObject> RegisteredEnemies = new List<GameObject>();

	private static List<DiversityLevel> levels = new List<DiversityLevel>();

	public List<DiversityAI> currentEnemies = new List<DiversityAI>();

	public List<Light> lights = new List<Light>();

	public List<SteamValveHazard> valves = new List<SteamValveHazard>();

	public static DiversityAIManager Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
		levels = new List<DiversityLevel>();
	}

	public static void RegisterEnemy(GameObject prefab)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Scene scene = prefab.scene;
		if (scene.name == null)
		{
			if (!((Object)(object)prefab.GetComponent<NetworkObject>()))
			{
				Diversity.mls.LogError((object)(((Object)prefab).name + " must have a Network Object!"));
			}
			if (((Object)(object)prefab.GetComponent<DiversityAI>()))
			{
				if ((Object)(object)prefab.GetComponent<DiversityAI>().diversityEnemy == (Object)null)
				{
					Diversity.mls.LogDebug((object)(((Object)prefab).name + " is incorrectly setup!"));
					return;
				}
				RegisteredEnemies.Add(prefab);
				GameNetworkManagerPatch.RegisterPrefab(prefab);
				Diversity.mls.LogDebug((object)(((Object)prefab).name + " as been registered!"));
			}
			else
			{
				Diversity.mls.LogError((object)(((Object)prefab).name + " must be a DiversityAI!"));
			}
		}
		else
		{
			Diversity.mls.LogError((object)(((Object)prefab).name + " must not be an instance of a prefab!"));
		}
	}

	public static void AddEnemyToLevel(DiversityEnemy enemy, SelectableLevel level, int weight)
	{
		if (RegisteredEnemies.All((GameObject x) => (Object)(object)x.GetComponent<DiversityAI>().diversityEnemy == (Object)(object)enemy))
		{
			if (levels.Where((DiversityLevel x) => (Object)(object)x.level == (Object)(object)level).ToArray().Length != 0 && levels.Where((DiversityLevel x) => (Object)(object)x.level == (Object)(object)level).ToArray()[0].enemiesWithWeight.All((DiversityEnemyWithWeight x) => (Object)(object)x.enemy == (Object)(object)enemy))
			{
				Diversity.mls.LogError((object)(((Object)enemy).name + " already has been registered to " + level.PlanetName + "!"));
				return;
			}
			DiversityLevel diversityLevel = new DiversityLevel();
			DiversityEnemyWithWeight diversityEnemyWithWeight = new DiversityEnemyWithWeight();
			diversityEnemyWithWeight.enemy = enemy;
			diversityEnemyWithWeight.weight = weight;
			if (levels.Where((DiversityLevel x) => (Object)(object)x.level == (Object)(object)level).ToArray().Length != 0)
			{
				foreach (DiversityLevel level2 in levels)
				{
					if ((Object)(object)level2.level == (Object)(object)level)
					{
						level2.enemiesWithWeight.Add(diversityEnemyWithWeight);
					}
				}
			}
			else
			{
				diversityLevel.level = level;
				diversityLevel.enemiesWithWeight.Add(diversityEnemyWithWeight);
				levels.Add(diversityLevel);
			}
			float num = GetCalculatedChance(diversityEnemyWithWeight, level, ignoreLog: true) * 100f;
			Diversity.mls.LogDebug((object)$"{((Object)enemy).name} has been registered to {level.PlanetName} with a weight of {weight}! Calculated spawn chance: {num}%");
		}
		else
		{
			Diversity.mls.LogError((object)(((Object)enemy).name + " must be registered!"));
		}
	}

	public void SpawnRandomEnemy()
	{
		if (CurrentLevelExist() && RegisteredEnemies.Count > 0)
		{
			SpawnBatch(SelectBatchOfEnemy());
		}
		else
		{
			Diversity.mls.LogDebug((object)"Current level doesn't exist in Diversity's registery! Spawning will revert to vanilla and no DiversityAI enemies will spawn.");
		}
	}

	public bool CurrentLevelExist()
	{
		return levels.Where((DiversityLevel x) => (Object)(object)x.level == (Object)(object)StartOfRound.Instance.currentLevel).ToArray().Length != 0;
	}

	public DiversityLevel CurrentLevel()
	{
		return levels.Where((DiversityLevel x) => (Object)(object)x.level == (Object)(object)StartOfRound.Instance.currentLevel).ToArray()[0];
	}

	private void SpawnBatch(DiversityEnemyWithWeight[] batch)
	{
		Diversity.mls.LogDebug((object)"Spawning batch of enemies!");
		foreach (DiversityEnemyWithWeight diversityEnemyWithWeight in batch)
		{
			if (EnemyCanSpawn(diversityEnemyWithWeight.enemy) && Random.value < GetCalculatedChance(diversityEnemyWithWeight))
			{
				SpawnEnemy(diversityEnemyWithWeight);
			}
		}
	}

	public void SpawnEnemy(DiversityEnemyWithWeight enemy)
	{
		if (((NetworkBehaviour)this).IsHost)
		{
			GameObject val = Object.Instantiate<GameObject>(RegisteredEnemies.Where((GameObject x) => (Object)(object)x.GetComponent<DiversityAI>().diversityEnemy == (Object)(object)enemy.enemy).ToArray()[0]);
			val.GetComponent<NetworkObject>().Spawn(false);
			DiversityAI component = val.GetComponent<DiversityAI>();
			currentEnemies.Add(component);
			component.OnSpawn();
			Diversity.mls.LogDebug((object)(component.enemyName + " just spawned!"));
		}
	}

	public void SpawnEnemy(DiversityEnemy enemy)
	{
		if (((NetworkBehaviour)this).IsHost)
		{
			GameObject val = Object.Instantiate<GameObject>(RegisteredEnemies.Where((GameObject x) => (Object)(object)x.GetComponent<DiversityAI>().diversityEnemy == (Object)(object)enemy).ToArray()[0]);
			val.GetComponent<NetworkObject>().Spawn(false);
			DiversityAI component = val.GetComponent<DiversityAI>();
			currentEnemies.Add(component);
			component.OnSpawn();
			Diversity.mls.LogDebug((object)(component.enemyName + " just spawned!"));
		}
	}

	public void ClearEnemies()
	{
		if (!((NetworkBehaviour)this).IsHost)
		{
			return;
		}
		foreach (DiversityAI currentEnemy in currentEnemies)
		{
			((Component)currentEnemy).gameObject.GetComponent<NetworkObject>().Despawn(true);
		}
		currentEnemies.Clear();
	}

	private DiversityEnemyWithWeight[] SelectBatchOfEnemy()
	{
		int num = 0;
		string text = StartOfRound.Instance.currentLevel.riskLevel.ToLower().Replace("-", "").Replace("+", "");
		num = ((!(text == "d") && !(text == "c")) ? ((text == "b") ? (num + 2) : ((!(text == "a") && !(text == "s")) ? (num + 1) : (num + 3))) : (num + 1));
		num += Mathf.FloorToInt((TimeOfDay.Instance.normalizedTimeOfDay - 0.5f) * 5f);
		List<DiversityEnemyWithWeight> list = new List<DiversityEnemyWithWeight>();
		int num2 = 0;
		List<DiversityEnemyWithWeight> enemiesWithWeight = CurrentLevel().enemiesWithWeight;
		for (int i = 0; i < num; i++)
		{
			if (enemiesWithWeight.Count < 1)
			{
				Diversity.mls.LogDebug((object)"No enemies available to spawn! Canceling the pick...");
				break;
			}
			DiversityEnemyWithWeight diversityEnemyWithWeight = enemiesWithWeight[Random.Range(0, enemiesWithWeight.Count)];
			if (EnemyCanSpawn(diversityEnemyWithWeight.enemy))
			{
				list.Add(diversityEnemyWithWeight);
			}
			else
			{
				i--;
				enemiesWithWeight.Remove(diversityEnemyWithWeight);
			}
			num2++;
			if (num2 >= 50)
			{
				Diversity.mls.LogDebug((object)"Attemps to pick an enemy for a batch exceeded 50! Canceling the pick...");
				break;
			}
		}
		return list.ToArray();
	}

	private bool EnemyCanSpawn(DiversityEnemy enemy)
	{
		return currentEnemies.Where((DiversityAI x) => (Object)(object)x.diversityEnemy == (Object)(object)enemy).ToArray().Length < enemy.enemyMaxAmount;
	}

	private static float GetCalculatedChance(DiversityEnemyWithWeight enemyWithWeight, bool ignoreLog = false)
	{
		float num = 1f;
		float num2 = 0f;
		DiversityEnemy enemy = enemyWithWeight.enemy;
		if (enemy.spawnAffectedByHazardLevel)
		{
			num = StartOfRound.Instance.currentLevel.riskLevel.ToLower().Replace("-", "").Replace("+", "") switch
			{
				"d" => num + 0.05f, 
				"c" => num + 0.1f, 
				"b" => num + 0.15f, 
				"a" => num + 0.2f, 
				"s" => num + 0.25f, 
				_ => 1f, 
			};
		}
		if (enemy.spawnAffectedByCurrentTime)
		{
			num2 = TimeOfDay.Instance.normalizedTimeOfDay / 2f;
		}
		int num3 = 0;
		num3 += enemyWithWeight.weight;
		foreach (SpawnableEnemyWithRarity enemy2 in StartOfRound.Instance.currentLevel.Enemies)
		{
			num3 += enemy2.rarity;
		}
		float num4 = (float)enemyWithWeight.weight / (float)num3;
		float num5 = num4 * num + num4 * num2;
		float num6 = Mathf.Clamp01(enemy.spawnAffectedAverageInsanity ? (num5 + num5 * GetAverageInsanity(ignoreLog)) : num5);
		if (!ignoreLog)
		{
			Diversity.mls.LogDebug((object)$"Calculated chance of {((Object)enemyWithWeight.enemy).name} in {StartOfRound.Instance.currentLevel.PlanetName}: {num6 * 100f}%");
		}
		return num6;
	}

	private static float GetCalculatedChance(DiversityEnemyWithWeight enemyWithWeight, SelectableLevel level, bool ignoreLog = false)
	{
		float num = 1f;
		float num2 = 0f;
		DiversityEnemy enemy = enemyWithWeight.enemy;
		if (enemy.spawnAffectedByHazardLevel)
		{
			num = StartOfRound.Instance.currentLevel.riskLevel.ToLower().Replace("-", "").Replace("+", "") switch
			{
				"d" => num + 0.05f, 
				"c" => num + 0.1f, 
				"b" => num + 0.15f, 
				"a" => num + 0.2f, 
				"s" => num + 0.25f, 
				_ => 1f, 
			};
		}
		if (enemy.spawnAffectedByCurrentTime)
		{
			num2 = TimeOfDay.Instance.normalizedTimeOfDay / 2f;
		}
		int num3 = 0;
		num3 += enemyWithWeight.weight;
		foreach (SpawnableEnemyWithRarity enemy2 in level.Enemies)
		{
			num3 += enemy2.rarity;
		}
		float num4 = (float)enemyWithWeight.weight / (float)num3;
		float num5 = num4 * num + num4 * num2;
		float num6 = Mathf.Clamp01(enemy.spawnAffectedAverageInsanity ? (num5 + num5 * GetAverageInsanity(ignoreLog)) : num5);
		if (!ignoreLog)
		{
			Diversity.mls.LogDebug((object)$"Calculated chance of {((Object)enemyWithWeight.enemy).name} in {level.PlanetName}: {num6 * 100f}%");
		}
		return num6;
	}

	private static float GetAverageInsanity(bool ignoreLog = false)
	{
		PlayerControllerB[] array = StartOfRound.Instance.allPlayerScripts.Where((PlayerControllerB x) => x.isPlayerControlled && !x.isPlayerDead).ToArray();
		if (array.Length < 1)
		{
			if (!ignoreLog)
			{
				Diversity.mls.LogDebug((object)"Calculated average insanity: 0");
			}
			return 0f;
		}
		float num = 0f;
		float num2 = 50f;
		PlayerControllerB[] array2 = array;
		foreach (PlayerControllerB val in array2)
		{
			num += val.insanityLevel;
			num2 = val.maxInsanityLevel;
		}
		if (!ignoreLog)
		{
			Diversity.mls.LogDebug((object)$"Calculated average insanity: {num / (float)array.Length / num2}");
		}
		return num / (float)array.Length / num2;
	}

	public override void __initializeVariables()
	{
		((NetworkBehaviour)this).__initializeVariables();
	}

	public override void __initializeRpcs()
	{
		((NetworkBehaviour)this).__initializeRpcs();
	}

	public override string __getTypeName()
	{
		return "DiversityAIManager";
	}
}
