using System.Collections.Generic;
using _Hourglass.Scripts.Core.System.ScriptableObject;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System
{
    // staticを付けることで、アタッチ不要の「便利ツール箱」になります
    public static class LotteryHandler
    {
        public static SpawnObjectData Lottery(List<SpawnObjectData> spawnObjects)
        {
            if (spawnObjects == null || spawnObjects.Count == 0) return null;

            int totalWeight = 0;
            foreach (var candidate in spawnObjects)
            {
                totalWeight += candidate.spawnWeight;
            }

            int randomValue = Random.Range(0, totalWeight);

            int currentRangeMax = 0;
            foreach (var candidate in spawnObjects)
            {
                currentRangeMax += candidate.spawnWeight;
                if (randomValue < currentRangeMax)
                {
                    return candidate;
                }
            }
            return null;
        }
    }
}