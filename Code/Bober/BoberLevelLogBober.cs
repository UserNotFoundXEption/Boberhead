using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using System.Collections;

namespace Boberhead;

public class BoberLevelLogBober : CustomProjectile
{
    public static new BoberLevelLogBober Create(Vector2 pos)
    {
        BoberLevelLogBober logBober = Create<BoberLevelLogBober>(prefab);
        logBober.transform.position = pos;
        logBober._rb.velocity = new Vector2(-p.speed, 0f);

        GameObject logChildGo = logBober.transform.GetChild(0).gameObject;
        CustomProjectile logChild = logChildGo.AddComponent<BoberLevelLogBober>();
        logChild.Init();

        return logBober;
    }

    public override void Update()
    {
        base.Update();
        if(transform.position.x < -800f && transform.parent == null)
        {
            Die();
        }
    }

    public static GameObject prefab;

    private static BoberProperties.LogBober p = new();
}
