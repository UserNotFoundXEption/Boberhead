using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.U2D;

namespace Boberhead;

public class ShopScene_hook
{
    public void Init()
    {
        On.ShopScene.Awake += Awake;
    }

    void Awake(On.ShopScene.orig_Awake orig, ShopScene self)
    {
        orig(self);
        bool assetLoaded = AssetLoader<UnityEngine.Object>.Instance.tryGetAsset(Utils.spritesAtlasPath, out UnityEngine.Object obj);
        if (assetLoaded)
        {
            SpriteAtlas atlas = obj as SpriteAtlas;
            GameObject zabkaGo = new("Zabka");
            zabkaGo.transform.SetPosition(0f, 310f);
            SpriteRenderer zabkaSr = zabkaGo.AddComponent<SpriteRenderer>();
            zabkaSr.sprite = atlas.GetSprite("Zabka");
            Utils.FixShader(zabkaGo);
        }
    }
}
