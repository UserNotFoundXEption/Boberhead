using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.U2D;

namespace Boberhead;

public class ShopSceneItem_hook
{
    public void Init()
    {
        On.ShopSceneItem.SetSprite += SetSprite;
    }

    public void SetSprite(On.ShopSceneItem.orig_SetSprite orig, ShopSceneItem self, ShopSceneItem.SpriteState spriteState)
    {
        orig(self, spriteState);
        if(harnasSprite == null)
        {
            bool assetLoaded = AssetLoader<UnityEngine.Object>.Instance.tryGetAsset(Utils.spritesAtlasPath, out UnityEngine.Object obj);
            if (assetLoaded)
            {
                SpriteAtlas atlas = obj as SpriteAtlas;
                harnasSprite = atlas.GetSprite("Harnas");
            }
        }

        self.spriteInactive.sprite = harnasSprite;
        self.spriteSelected.sprite = harnasSprite;
        self.spriteSelected.GetComponent<Animator>().enabled = false;
        self.spritePurchased.sprite = harnasSprite;
    }

    private static Sprite harnasSprite;
}
