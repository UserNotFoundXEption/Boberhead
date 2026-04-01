using System;
using System.Collections;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Boberhead;

public class AbstractMapSceneStartUI_hook
{
    public void Init()
    {
        On.AbstractMapSceneStartUI.Awake += Awake;
    }

    protected void Awake(On.AbstractMapSceneStartUI.orig_Awake orig, AbstractMapSceneStartUI self)
    {
        orig(self);
        CharmPierog.CheckIfUnlocked();
        CharmPierog.GiftOrRemove();
        self.StartCoroutine(Pope_cr(self));
    }

    private IEnumerator Pope_cr(MonoBehaviour self)
    {
        yield return CupheadTime.WaitForSeconds(self, 2f);
        GameObject.Find("Pope(Clone)").GetComponent<SpriteRenderer>().sortingOrder = 1;
    }
}
