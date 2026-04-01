using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Boberhead;

public class Level_hook
{
    public void Init()
    {
        On.Level.Awake += Awake;
    }

    void Awake(On.Level.orig_Awake orig, Level self)
    {
        orig(self);
        _instance = self;
        Utils.levelSelf = self;

        if (WeaponCrackshotExProjectile_hook.crackshot == null)
        {
            self.StartCoroutine(FUCKTHISPIEROGPLEASEWORKITS2AM_cr(self));
        }

        WeaponCrackshotExProjectile_hook.pierogProjectile = false;
    }

    private IEnumerator FUCKTHISPIEROGPLEASEWORKITS2AM_cr(Level self)
    {
        AbstractPlayerController playerOne;
        do
        {
            playerOne = PlayerManager.GetPlayer(PlayerId.PlayerOne);
            yield return null;
        } while (playerOne == null);

        AbstractPlayerController playerTwo = PlayerManager.GetPlayer(PlayerId.PlayerTwo);
        bool playerOneHasPierog = playerOne != null
            && playerOne.stats.Loadout.charm == CharmPierog.pierog;
        bool playerTwoHasPierog = playerTwo != null
            && playerTwo.stats.Loadout.charm == CharmPierog.pierog;

        bool isFlyingLevel = false;
        Type[] flyingLevels = [typeof(FlyingBlimpLevel), typeof(FlyingGenieLevel), typeof(FlyingBirdLevel), typeof(FlyingMermaidLevel), typeof(RobotLevel), typeof(DicePalaceFlyingHorseLevel), typeof(DicePalaceFlyingMemoryLevel), typeof(FlyingCowboyLevel), typeof(AirplaneLevel), typeof(ShmupTutorialLevel)];
        foreach (Type level in flyingLevels)
        {
            if (level.IsInstanceOfType(self))
            {
                isFlyingLevel = true;
            }
        }

        if ((playerOneHasPierog || playerTwoHasPierog))
        {
            if (isFlyingLevel)
            {
                previousLevel = Level.Current.CurrentLevel;
                returnToPreviousLevel = true;
                Load(Levels.Slime);
            }
            else
            {
                WeaponCrackshotExProjectile_hook.crackshot = playerOne.GetComponent<LevelPlayerWeaponManager>().weaponPrefabs.crackshot;
                if (returnToPreviousLevel)
                {
                    returnToPreviousLevel = false;
                    Load(previousLevel);
                }
            }
        }
    }

    public static void Load(Levels level)
    {
        _instance.StartCoroutine(waitAndLoad_cr(level));
    }

    public static IEnumerator waitAndLoad_cr(Levels level)
    {
        while (SceneLoader.currentlyLoading)
        {
            yield return null;
        }
        SceneLoader.CurrentLevel = level;
        SceneLoader.LoadScene(LevelProperties.GetLevelScene(level), SceneLoader.Transition.None, SceneLoader.Transition.None);
    }

    public static Level _instance;

    private Levels previousLevel;
    private bool returnToPreviousLevel;
}
