using System;
using System.Collections;
using System.Linq;
using System.Text;
using UnityEngine;
using static PlatformingLevel;

namespace Boberhead;

public class BoberLevel : Level
{
    public override Levels CurrentLevel => (Levels)Enum.Parse(typeof(Levels), "BoberLevel");
    public override Scenes CurrentScene => (Scenes)Enum.Parse(typeof(Scenes), "scene_level_bober");
    public override Sprite BossPortrait => portrait.GetComponent<SpriteRenderer>().sprite;
    public override string BossQuote
    {
        get
        {
            return "QuoteBober";
        }
    }

    public override void PartialInit()
    {
        timeline = new();
        timeline.health = p.totalHp;
        timeline.AddEventAtHealth("Phase2", (int)p.phase1Hp);

        float time = 120f;
        goalTimes = new GoalTimes(time, time, time);

        base.PartialInit();
        Level.ScoringData.difficulty = Level.Mode.Hard;
    }

    public override void OnLevelStart()
    {
        base.OnLevelStart();
        DestroyNonGroundColliders();
        GetPrefabs();
        StartCoroutine(Pattern_cr());
        PlayMusic();
    }

    private void DestroyNonGroundColliders()
    {
        GameObject.Destroy(GameObject.Find("Level_Wall_Left").gameObject);
        GameObject.Destroy(GameObject.Find("Level_Wall_Right").gameObject);
        GameObject.Destroy(GameObject.Find("Level_Ceiling").gameObject);
    }

    public override void Awake()
    {
        base.Awake();
        FixSpriteShaders();
        AddBoberBehaviour();
        _instance = this;
    }

    private void AddBoberBehaviour()
    {
        bober = GameObject.Find("Bober").AddComponent<BoberLevelBober>();
    }

    private void PlayMusic()
    {
        musicAudioSource = Utils.PlayCustomSfx(musicAudioClip, musicVolume, true);
        musicAudioSource.loop = true;
        musicAudioSource.ignoreListenerPause = true;
    }

    private void FixSpriteShaders()
    {
        GameObject[] gameObjects = GameObject.FindObjectsOfType<GameObject>();
        foreach (GameObject gameObject in gameObjects)
        {
            Utils.FixShader(gameObject);
        }
    }

    private void GetPrefabs()
    {
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        foreach(GameObject obj in allObjects)
        {
            switch(obj.name)
            {
                case "LogBober":
                    BoberLevelLogBober.prefab = obj;
                    break;
                case "Portrait":
                    portrait = obj;
                    break;
                case "Stick":
                    BoberLevelStick.prefab = obj;
                    break;
                case "Leaf":
                    BoberLevelLeafManager.leafPrefab = obj;
                    break;
                case "LeafParryable":
                    BoberLevelLeafManager.parryableLeafPrefab = obj;
                    break;
                case "RoarSfx":
                    BoberLevelBober.roarAudipClip = obj.GetComponent<AudioSource>().clip;
                    break;
                case "BoberEyes":
                    BoberLevelBober.eyes = obj;
                    break;
                case "BloodOnTheCobblestones":
                    musicAudioClip = obj.GetComponent<AudioSource>().clip;
                    break;
            }
        }
    }

    private IEnumerator Pattern_cr()
    {
        yield return CupheadTime.WaitForSeconds(this, 2f);
        bool log = UnityEngine.Random.Range(0f, 100f) < 50f;
        for(; ; )
        {
            if (log)
            {
                bober.Attack(BoberAttacks.LogBober);
            }
            else
            {
                bober.Attack(BoberAttacks.Waves);
            }
            log = !log;

            bober.state = BoberLevelBober.States.Attacking;
            while (bober.state != BoberLevelBober.States.Idle)
            {
                yield return null;
            }
        }
    }

    private IEnumerator PatternMock_cr(BoberAttacks attack)
    {
        yield return CupheadTime.WaitForSeconds(this, 2f);
        for (; ; )
        {
            bober.Attack(attack);
            yield return CupheadTime.WaitForSeconds(this, 20f);
        }
    }

    public override void OnLevelEnd()
    {
        if (this != null)
        {
            StopAllCoroutines();
            StartCoroutine(EndMusic_cr());
        }
    }

    private IEnumerator EndMusic_cr()
    {
        float t = 0f;
        while (t < 3f)
        {
            t += Time.deltaTime;
            musicAudioSource.volume = Mathf.Lerp(Utils.GetSfxVolumeMultiplier(true) * musicVolume, 0f, t / 3f);
            yield return null;
        }
    }

    public static BoberLevel _instance;

    private AudioClip musicAudioClip;
    private AudioSource musicAudioSource;
    private float musicVolume = 0.5f;
    private GameObject portrait;
    private BoberProperties.Bober p = new();
    private BoberLevelBober bober;
}
