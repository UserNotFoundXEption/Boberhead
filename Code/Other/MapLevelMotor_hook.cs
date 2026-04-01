using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Boberhead;

public class MapLevelMotor_hook
{
    public void Init()
    {
        On.MapPlayerMotor.MoveWalking += MoveWalking;
    }

    private void MoveWalking(On.MapPlayerMotor.orig_MoveWalking orig, MapPlayerMotor self)
    {
        self.velocity = Vector2.Lerp(self.velocity, new Vector2(self.axis.x * 5f, self.axis.y * 5f), CupheadTime.Delta * 100f);
        self.rigidbody2D.velocity = self.velocity;
    }
}
