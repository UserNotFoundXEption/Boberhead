using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Boberhead;

internal class BasicProjectile_hook
{
    public void Init()
    {
        On.BasicProjectile.DealDamage += DealDamage;
    }

    public void DealDamage(On.BasicProjectile.orig_DealDamage orig, BasicProjectile self, object hit)
    {
        if (self.damageDealer != null)
        {
            orig(self, hit);
        }
    }
}
