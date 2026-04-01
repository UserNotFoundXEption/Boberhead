using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Boberhead;

public class BoberLevelStick : CustomProjectile
{
    public static new BoberLevelStick Create(Vector2 pos, float rotation)
    {
        BoberLevelStick stick = Create<BoberLevelStick>(prefab);
        stick.transform.position = pos;
        stick.transform.SetEulerAngles(0f, 0f, rotation);
        stick.baseAngle = rotation;

        return stick;
    }

    public float baseAngle;

    public static GameObject prefab;
}
