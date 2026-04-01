using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Boberhead;

public class BoberAttackWave
{
    public static IEnumerator Attack_cr(MonoBehaviour self)
    {
        for (int i = 0; i < p.waveCount; i++)
        {
            bool fromLeft = UnityEngine.Random.Range(0f, 100f) < 50f;
            self.StartCoroutine(Wave_cr(fromLeft));
            yield return CupheadTime.WaitForSeconds(self, p.delay);
        }
        yield return CupheadTime.WaitForSeconds(self, 5f);
        BoberLevelBober._instance.state = BoberLevelBober.States.Idle;
    }

    private static IEnumerator Wave_cr(bool fromLeft)
    {
        float baseAngle = fromLeft ? -10f : 190f;
        int sticksPerWave = (int)(180f / p.angleBetweenSticks);
        Vector2 center = new(fromLeft ? -1200f : 1200f, 0f);
        List<BoberLevelStick> sticks = [];
        for (int i = 0; i < sticksPerWave / 2 - 1; i++)
        {
            sticks.Add(BoberLevelStick.Create(
                center,
                baseAngle + p.angleEmpty / 2f + i * p.angleBetweenSticks));
            sticks.Add(BoberLevelStick.Create(
                center,
                baseAngle - p.angleEmpty / 2f - i * p.angleBetweenSticks));
        }

        float distance = 0f;
        float t = UnityEngine.Random.Range(8f, 10f);
        float tAngleShift = UnityEngine.Random.Range(0f, 2f);
        while (distance < 2000f)
        {
            t += CupheadTime.FixedDelta;
            distance = p.radialIncreaseSpeed * t;
            center += new Vector2(fromLeft ?
                p.horizontalSpeed * CupheadTime.FixedDelta :
                -p.horizontalSpeed * CupheadTime.FixedDelta, 0f);

            foreach (BoberLevelStick stick in sticks)
            {
                float sinAngle = Mathf.Sin(t * 2f + tAngleShift) * p.angleSin;
                float angle = stick.baseAngle + sinAngle;
                Vector2 pos = new(
                    Mathf.Cos(angle * Mathf.Deg2Rad),
                    Mathf.Sin(angle * Mathf.Deg2Rad));

                if(stick != null && stick._rb != null)
                {
                    stick._rb.MovePosition(center + pos.normalized * distance);
                    stick._rb.MoveRotation(angle);
                }
            }
            yield return waitForFixed;
        }

        foreach(BoberLevelStick stick in sticks)
        {
            if(stick != null && stick.gameObject != null)
            {
                stick.Die();
            }
        }
    }

    private static BoberProperties.Waves p = new();
    private static readonly WaitForFixedUpdate waitForFixed = new();
}
