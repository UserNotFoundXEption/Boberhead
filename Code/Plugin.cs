using BepInEx;
using Blender.Patching;
using Blender.Utility;
using System.Collections;
using UnityEngine;

namespace Boberhead;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    private static Plugin instance;
    
    private void Awake()
    {
        LocalizationPatcher.RegisterLocalization(new Identifier("Boberhead", "localization.json"));
        instance = this;
        InitiateScriptPhysics();

        new Level_hook().Init();
        new LevelGameOverGUI_hook().Init();
        new AbstractMapSceneStartUI_hook().Init();
        new MapLevelMotor_hook().Init();
        new AbstractParryEffect_hook().Init();
        new WeaponCrackshotExProjectile_hook().Init();
        new Bober().Init();
        new CharmPierog().Init();
        new CustomNpc().Init();
        new HouseLevel_hook().Init();
        new ShopSceneItem_hook().Init();
        new ShopScene_hook().Init();
        new LocalizationHelper_hook().Init();
        new BasicProjectile_hook().Init();
    }

    private void InitiateScriptPhysics()
    {
        Physics2D.autoSimulation = false;
        StartCoroutine(PhysicsSimulation_cr());
    }

    private IEnumerator PhysicsSimulation_cr()
    {
        while (true)
        {
            yield return waitForFixed;
            Physics2D.Simulate(CupheadTime.FixedDelta);
        }
    }

    public static void Log(object data)
    {
        instance.Logger.LogInfo(data);
    }

    private static WaitForFixedUpdate waitForFixed = new();
}
