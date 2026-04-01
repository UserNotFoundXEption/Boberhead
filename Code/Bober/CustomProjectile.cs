using UnityEngine;

namespace Boberhead;

public abstract class CustomProjectile : AbstractProjectile
{
    public static T Create<T>(GameObject prefab) where T : CustomProjectile
    {
        GameObject projObj = Instantiate<GameObject>(prefab);
        T proj = projObj.AddComponent<T>();
        proj.Init();

        return proj;
    }

    public void Init()
    {
        Utils.FixShader(gameObject);

        DamagesType = new DamageDealer.DamageTypesManager();
        DamagesType.OnlyPlayer();
        CollisionDeath = new CollisionProperties();
        CollisionDeath.None();
        tag = "EnemyProjectile";
        _rb = GetComponent<Rigidbody2D>();
    }

    public override void Start()
    {
        base.Start();
        damageDealer.damageRate = 0.2f;
    }

    public override void Update()
    {
        base.Update();
        if (damageDealer != null)
        {
            damageDealer.Update();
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

    public override void SetParryable(bool parryable)
    {
        _canParry = parryable;
        //SetBool(AbstractProjectile.Parry, parryable);
    }

    public override void RandomizeVariant()
    {
    }

    public override void SetTrigger(string trigger)
    {
    }

    public override void Die()
    {
        if(gameObject != null)
        {
           Destroy(gameObject);
        }
    }

    public override float DestroyLifetime => 60f;

    public Rigidbody2D _rb;
}
