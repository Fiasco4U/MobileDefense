using DG.Tweening;
using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    [SerializeField] protected SpriteRenderer body;
    [SerializeField] protected Transform view;
    [SerializeField] Transform hpFill;

    protected int key;
    protected int lane;
    protected float hp;
    protected float maxHp;
    protected float attackTimer;
    protected UnitBase blocker;
    protected bool passed;
    bool isDying;
    bool reached;

    public virtual void SetItem(int key, int lane)
    {
        this.key = key;
        this.lane = lane;

        maxHp = EnemyData.GetHp(key);
        hp = maxHp;

        body.color = EnemyData.GetColor(key);

        float scale = EnemyData.GetSize(key) / body.sprite.rect.width;

        view.localScale = Vector3.one * scale;
        view.DOScale(new Vector3(scale * 1.08f, scale * 0.92f, 1f), 0.25f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);

        UpdateBar();
    }

    public virtual void Tick(float deltaTime)
    {
        if (blocker != null)
        {
            ProcessAttack(deltaTime);

            return;
        }

        Move(deltaTime);
    }

    protected void Move(float deltaTime)
    {
        Vector3 position = transform.position;
        float blockY = BattleMgr.instance.GetBlockY();
        float nextY = position.y - EnemyData.GetSpeed(key) * deltaTime;

        if (!passed && position.y >= blockY && nextY <= blockY)
        {
            if (BattleMgr.instance.TryBlock(this))
            {
                nextY = blockY;
                attackTimer = EnemyData.GetInterval(key) * ConstValue.GetFloat("FirstAttackRate");
            }
            else
            {
                passed = true;
            }
        }

        position.y = nextY;
        transform.position = position;

        if (position.y <= ConstValue.GetFloat("CargoY"))
        {
            ReachCargo();
        }
    }

    void ProcessAttack(float deltaTime)
    {
        attackTimer -= deltaTime;

        if (attackTimer > 0f)
        {
            return;
        }

        attackTimer = EnemyData.GetInterval(key);

        blocker.Hit(EnemyData.GetDamage(key));

        view.DOComplete();
        view.DOPunchPosition(Vector3.down * 18f, 0.15f, 4).SetLink(gameObject);
    }

    void ReachCargo()
    {
        if (isDying)
        {
            return;
        }

        isDying = true;
        reached = true;

        BattleMgr.instance.DamageCargo(EnemyData.GetCargoDamage(key), transform.position);
    }

    public void Hit(float damage)
    {
        if (isDying)
        {
            return;
        }

        hp -= damage;

        body.DOComplete();
        body.color = Color.white;
        body.DOColor(EnemyData.GetColor(key), 0.12f).SetLink(gameObject);

        UpdateBar();

        if (hp <= 0f)
        {
            isDying = true;
        }
    }

    public void PlayDie()
    {
        if (!reached)
        {
            BattleMgr.instance.PlayEffect(transform.position, false, EnemyData.GetColor(key), EnemyData.GetSize(key) * 1.8f);
        }

        Destroy(gameObject);
    }

    void UpdateBar()
    {
        hpFill.localScale = new Vector3(Mathf.Max(0f, hp / maxHp), 1f, 1f);
    }

    public void SetBlocker(UnitBase blocker)
    {
        this.blocker = blocker;
    }

    public UnitBase GetBlocker()
    {
        return blocker;
    }

    public int GetKey()
    {
        return key;
    }

    public int GetLane()
    {
        return lane;
    }

    public bool IsDying()
    {
        return isDying;
    }
}
