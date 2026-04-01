using System;
using System.Collections;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Boberhead;

public class BoberLevelLeaf : CustomProjectile
{
    public static BoberLevelLeaf Create(GameObject prefab, Vector2 pos)
    {
        BoberLevelLeaf leaf = Create<BoberLevelLeaf>(prefab);
        leaf.transform.position = pos;
        leaf.StartCoroutine(leaf.Leaf_cr());

        if(prefab == BoberLevelLeafManager.parryableLeafPrefab)
        {
            leaf.SetParryable(true);
        }

        return leaf;
    }

    private IEnumerator Leaf_cr()
    {
        Vector2 center = transform.position;
        float t = 0f;
        while (transform.position.y > -500f)
        {
            t += CupheadTime.FixedDelta;
            center.y -= p.ySpeed * CupheadTime.FixedDelta;

            float xDiff = Mathf.Sin(t * p.windSpeed) * p.windStrength;
            float yDiff = xDiff * xDiff / 200f;

            Vector2 pos = center + new Vector2(xDiff, yDiff);
            _rb.MovePosition(pos);

            yield return waitForFixed;
        }

        Die();
    }

    private static WaitForFixedUpdate waitForFixed = new();
    private static BoberProperties.Leaf p = new();
}
