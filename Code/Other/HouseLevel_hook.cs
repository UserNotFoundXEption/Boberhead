using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.U2D;

namespace Boberhead;

public class HouseLevel_hook
{
    public void Init()
    {
        On.HouseLevel.Start += Start;
    }

    public void Start(On.HouseLevel.orig_Start orig, HouseLevel self)
    {
        orig(self);

        bool assetLoaded = AssetLoader<UnityEngine.Object>.Instance.tryGetAsset(Utils.spritesAtlasPath, out UnityEngine.Object obj);
        if (assetLoaded)
        {
            SpriteAtlas atlas = obj as SpriteAtlas;
            GameObject monsterGo = new("MonsterCan");
            monsterGo.transform.SetPosition(90f, -110f);
            monsterGo.transform.SetScale(0.4f, 0.4f);
            SpriteRenderer monsterSr = monsterGo.AddComponent<SpriteRenderer>();
            monsterSr.sprite = atlas.GetSprite("MonsterCan");
            Utils.FixShader(monsterGo);

            GameObject kettleGo = GameObject.Find("Elder Kettle");
            kettleGo.GetComponent<SpriteRenderer>().enabled = false;

            GameObject femboyGo = new("ElderFemboy");
            femboyGo.transform.SetPosition(450f, -130f);
            SpriteRenderer femboySr = femboyGo.AddComponent<SpriteRenderer>();
            femboySr.sprite = atlas.GetSprite("ElderKettle");
            Utils.FixShader(femboyGo);
        }
    }
}
