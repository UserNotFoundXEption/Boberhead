using System;
using System.Collections;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Boberhead;

public static class BoberAttackLogBober
{
    public static IEnumerator Attack_cr(MonoBehaviour self)
    {
        for(int i = 0; i < p.count; i++)
        {
            BoberLevelLogBober.Create(new Vector2(800f, -100f));
            yield return CupheadTime.WaitForSeconds(self, p.delay);
        }
        BoberLevelBober._instance.state = BoberLevelBober.States.Idle;
    }

    private static BoberProperties.LogBober p = new();
}
