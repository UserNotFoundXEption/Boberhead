using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Boberhead;

public class AbstractParryEffect_hook
{
    public void Init()
    {
        On.AbstractParryEffect.hit_cr += hit_cr;
    }

    private IEnumerator hit_cr(On.AbstractParryEffect.orig_hit_cr orig, AbstractParryEffect self, bool hitEnemy = false)
    {
        yield return orig(self, hitEnemy);
        if(self.player.stats.Loadout.charm == CharmPierog.pierog)
        {
            WeaponCrackshotExProjectile_hook.pierogProjectile = true;
            WeaponCrackshotExProjectile proj = WeaponCrackshotExProjectile_hook.crackshot.exPrefab.Create(self.transform.position) as WeaponCrackshotExProjectile;
            proj.DamageRate = 0f;
            proj.PlayerId = self.player.id;
        }
    }
}
