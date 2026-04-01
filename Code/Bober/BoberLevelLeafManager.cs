using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Boberhead;

public class BoberLevelLeafManager
{
    public static void StartLeaves(MonoBehaviour self)
    {
        self.StartCoroutine(Leaves_cr(self));
    }

    private static IEnumerator Leaves_cr(MonoBehaviour self)
    {
        while (true)
        {
            GameObject prefab = GetPrefab();
            float x = GetX();
            BoberLevelLeaf.Create(prefab, new Vector2(x, 500f));

            yield return CupheadTime.WaitForSeconds(self, p.delay);
        }
    }

    private static GameObject GetPrefab()
    {
        if (leavesToSpawnParryable.Count == 0)
        {
            leavesToSpawnParryable.AddRange(p.leavesToSpawnParryable);
            leavesToSpawnParryable.Shuffle();
        }

        if (leavesToSpawnParryable[0] == 0)
        {
            leavesToSpawnParryable.RemoveAt(0);
            return parryableLeafPrefab;
        }
        else
        {
            leavesToSpawnParryable[0]--;
            return leafPrefab;
        }
    }

    private static float GetX()
    {
        if(possibleX.Count == 0)
        {
            possibleX.AddRange(p.possibleX);
            possibleX.Shuffle();
        }

        float x = possibleX[0] + UnityEngine.Random.Range(-p.xDiff, p.xDiff);
        possibleX.RemoveAt(0);
        return x;
    }


    public static GameObject leafPrefab;
    public static GameObject parryableLeafPrefab;

    private static BoberProperties.Leaf p = new();
    private static List<int> leavesToSpawnParryable = [];
    private static List<float> possibleX = [];
}
