using Blender.Content;
using System;
using System.Collections;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Boberhead;

public class Bober
{
    public void Init()
    {
        boberScene = SceneRegistries.Levels.Register("scene_level_bober",
    new LevelInfo(typeof(BoberLevel), bundle, levelName)
        .SetActualType(Level.Type.Battle)
        .SetPlayerMode(PlayerMode.Level)
        .SetSetupAction((level) => {
        }));
    }

    public static void Load(MonoBehaviour self)
    {
        self.StartCoroutine(WaitAndLoad_cr(self));
    }

    private static IEnumerator WaitAndLoad_cr(MonoBehaviour self)
    {
        yield return CupheadTime.WaitForSeconds(self, 2f);
        Levels level = SceneRegistries.GetLevel(boberScene);
        SceneLoader.LoadLevel(level, SceneLoader.Transition.Fade);
    }

    private static string levelName = "BoberLevel";
    private static string bundle = "Boberhead:bober";
    private static Scenes boberScene;
}
