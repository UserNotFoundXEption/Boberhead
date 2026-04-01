using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Boberhead;

public class WeaponCrackshotExProjectile_hook
{
    public void Init()
    {
        On.WeaponCrackshotExProjectile.LaunchAtTarget += LaunchAtTarget;
        On.WeaponCrackshotExProjectile.Start += Start;
    }

    public void Start(On.WeaponCrackshotExProjectile.orig_Start orig, WeaponCrackshotExProjectile self)
    {
        orig(self);
        if (pierogProjectile)
        {
            self.LaunchAtTarget();
        }
    }

    public void LaunchAtTarget(On.WeaponCrackshotExProjectile.orig_LaunchAtTarget orig, WeaponCrackshotExProjectile self)
    {
        orig(self);
        if (pierogProjectile)
        {
            self.damageDealer.SetDamage(67f);
            pierogProjectile = false;
        }
    }

    public static bool pierogProjectile;
    public static WeaponCrackshot crackshot;
}
