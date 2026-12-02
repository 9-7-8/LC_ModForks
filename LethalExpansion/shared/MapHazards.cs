// v81 fork (GPL-3.0): shared by the LethalExpansion and LethalExpansionCore forks.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LethalExpansionV81Fork
{
    /// <summary>v81 spawns indoor hazards (turrets, landmines, spike traps...) from <c>SelectableLevel.indoorMapHazards</c>
    /// instead of <c>spawnableMapObjects</c>. LethalSDK moons only describe the old list, so the moon's level is given the
    /// new one too, built from the game's own hazard types wherever the prefab matches.</summary>
    internal static class MapHazards
    {
        private static readonly Dictionary<string, IndoorMapHazardType> known = new Dictionary<string, IndoorMapHazardType>();

        /// <summary>Remembers a vanilla level's hazard types; returns their prefabs so the caller can gather them.</summary>
        internal static IEnumerable<GameObject> Remember(SelectableLevel level)
        {
            if (level?.indoorMapHazards == null)
            {
                yield break;
            }
            foreach (IndoorMapHazard hazard in level.indoorMapHazards)
            {
                GameObject prefab = hazard?.hazardType?.prefabToSpawn;
                if (prefab == null)
                {
                    continue;
                }
                if (!known.ContainsKey(prefab.name))
                {
                    known.Add(prefab.name, hazard.hazardType);
                }
                yield return prefab;
            }
        }

        internal static IndoorMapHazard[] FromSpawnable(SpawnableMapObject[] objects)
        {
            if (objects == null)
            {
                return new IndoorMapHazard[0];
            }
            return objects.Where(o => o?.prefabToSpawn != null).Select(o =>
            {
                if (!known.TryGetValue(o.prefabToSpawn.name, out IndoorMapHazardType type))
                {
                    type = ScriptableObject.CreateInstance<IndoorMapHazardType>();
                    type.name = o.prefabToSpawn.name;
                    type.prefabToSpawn = o.prefabToSpawn;
                    type.spawnFacingAwayFromWall = o.spawnFacingAwayFromWall;
                    type.spawnFacingWall = o.spawnFacingWall;
                    type.spawnWithBackToWall = o.spawnWithBackToWall;
                    type.spawnWithBackFlushAgainstWall = o.spawnWithBackFlushAgainstWall;
                    type.requireDistanceBetweenSpawns = o.requireDistanceBetweenSpawns;
                    type.disallowSpawningNearEntrances = o.disallowSpawningNearEntrances;
                    known.Add(type.name, type);
                }
                return new IndoorMapHazard { hazardType = type, numberToSpawn = o.numberToSpawn };
            }).ToArray();
        }
    }
}
