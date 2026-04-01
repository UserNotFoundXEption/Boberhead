using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Boberhead;

public class BoberLevelBober : AbstractLevelEntity
{
    public override void Awake()
    {
        base.Awake();
        GetComponent<DamageReceiver>().OnDamageTaken += OnDamageTaken;
        damageDealer = DamageDealer.NewEnemy();
        damageDealer.SetDirection(DamageDealer.Direction.Neutral, transform);
        hp = p.totalHp;
        _instance = this;
        phase = 1;
    }

    private void Update()
    {
        if (damageDealer != null)
        {
            damageDealer.Update();
        }
    }

    public void OnPhase2()
    {
        BoberLevelLeafManager.StartLeaves(this);
        phase = 2;
        StartCoroutine(ScreenShake_cr());
        StartCoroutine(Eyes_cr());
        Utils.PlayCustomSfx(roarAudipClip, 1.6f);
    }

    private IEnumerator ScreenShake_cr()
    {
        CupheadLevelCamera.Current.StartShake(10f);
        yield return CupheadTime.WaitForSeconds(this, 2f);
        CupheadLevelCamera.Current.EndShake(5f);
    }

    private IEnumerator Eyes_cr()
    {
        SpriteRenderer sr = eyes.GetComponent<SpriteRenderer>();
        float t = 0f;
        while(t < 0.5f)
        {
            t += CupheadTime.delta;
            sr.color = new Color(1f, 1f, 1f, t * 2f);
            yield return null;
        }

        yield return CupheadTime.WaitForSeconds(this, 2f);

        t = 0f;
        while(t < 1f)
        {
            t += CupheadTime.delta;
            sr.color = new Color(1f, 1f, 1f, 1f - t);
            yield return null;
        }
    }

    public override void OnCollisionPlayer(GameObject hit, CollisionPhase phase)
    {
        base.OnCollisionPlayer(hit, phase);
        if (phase != CollisionPhase.Exit)
        {
            damageDealer.DealDamage(hit);
        }
    }

    private void OnDamageTaken(DamageDealer.DamageInfo info)
    {
        hp -= info.damage;
        Level.Current.timeline.DealDamage(info.damage);
        if(phase == 1 && hp <= p.totalHp - p.phase1Hp)
        {
            OnPhase2();
        }
        if (hp <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        StopAllCoroutines();
        GetComponent<PolygonCollider2D>().enabled = false;
        BoberLevel._instance.zHack_OnWin();
    }

    public void Attack(BoberAttacks attack)
    {
        switch (attack)
        {
            case BoberAttacks.LogBober:
                StartCoroutine(BoberAttackLogBober.Attack_cr(this));
                break;
            case BoberAttacks.Waves:
                StartCoroutine(BoberAttackWave.Attack_cr(this));
                break;
        }
    }

    public float hp;
    public States state;

    public static BoberLevelBober _instance;
    public static AudioClip roarAudipClip;
    public static GameObject eyes;

    private static BoberProperties.Bober p = new();

    private DamageDealer damageDealer;
    private int phase;

    public enum States
    {
        Idle,
        Attacking
    }
}
