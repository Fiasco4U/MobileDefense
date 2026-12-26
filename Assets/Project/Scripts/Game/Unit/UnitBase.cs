using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class UnitBase : MonoBehaviour
{
    [SerializeField] protected SpriteRenderer body;
    [SerializeField] SpriteRenderer shieldRing;
    [SerializeField] Transform hpFill;
    [SerializeField] TextMeshPro title;
    [SerializeField] TextMeshPro info;
    [SerializeField] SortingGroup sortingGroup;

    protected int key;
    protected int cell;
    protected float hp;
    protected float maxHp;
    protected float shield;
    protected float attackTimer;

    public void SetItem(int key)
    {
        this.key = key;

        maxHp = UnitData.GetHp(key);

        title.text = UnitData.GetName(key);
    }

    public virtual void ResetUnit(int cell)
    {
        this.cell = cell;

        hp = maxHp;
        shield = 0f;
        attackTimer = 0f;

        transform.DOKill();
        body.DOKill();
        transform.position = BattleMgr.instance.GetCellPosition(cell);
        transform.localScale = Vector3.one;
        body.color = UnitData.GetColor(key);

        SetDrag(false);
        UpdateBar();
        UpdateInfo();
    }

    public virtual void Tick(float deltaTime)
    {
        if (IsDown())
        {
            return;
        }

        attackTimer -= deltaTime;

        if (attackTimer > 0f)
        {
            return;
        }

        if (Attack())
        {
            attackTimer = UnitData.GetInterval(key);
        }
    }

    protected virtual bool Attack()
    {
        Vector3 origin = BattleMgr.instance.GetCellPosition(cell);
        List<EnemyBase> targets = BattleMgr.instance.GetTargets(GetLane(), ConstValue.GetFloat("CargoY") - ConstValue.GetFloat("TargetBottomOffset"), origin.y + UnitData.GetRange(key), GetHits());

        if (targets.Count == 0)
        {
            return false;
        }

        Vector3 end = targets[targets.Count - 1].transform.position;
        float damage = GetDamage();

        for (int i = 0; i < targets.Count; i++)
        {
            targets[i].Hit(damage);
        }

        BattleMgr.instance.PlayBullet(origin, end, UnitData.GetColor(key), GetHits() > 1 ? 10f + GetHits() * 6f : 10f);

        body.transform.DOComplete();
        body.transform.DOPunchScale(Vector3.one * 0.12f, 0.15f, 4).SetLink(gameObject);

        ResourceMgr.instance.PlayFX("SFX_Shot");

        BattleMgr.instance.AddChecksum(2000 + key * 10 + targets.Count);

        return true;
    }

    public void Hit(float damage)
    {
        if (IsDown())
        {
            return;
        }

        float absorb = Mathf.Min(shield, damage);

        shield -= absorb;
        hp = Mathf.Max(0f, hp - (damage - absorb));

        body.DOComplete();
        body.color = Color.white;
        body.DOColor(UnitData.GetColor(key), 0.15f).SetLink(gameObject);

        ResourceMgr.instance.PlayFX("SFX_Hit");

        BattleMgr.instance.AddChecksum(3000 + key * 100 + (int)hp);

        if (hp <= 0f)
        {
            body.DOKill();
            body.color = new Color(0.35f, 0.35f, 0.38f);

            BattleMgr.instance.RefreshBlock();
            BattleMgr.instance.PlayEffect(transform.position, true, new Color(0.6f, 0.6f, 0.6f), 220f);
        }

        UpdateBar();
        UpdateInfo();
    }

    public void AddShield(float value)
    {
        if (IsDown())
        {
            return;
        }

        shield = Mathf.Max(shield, value);

        BattleMgr.instance.PlayEffect(transform.position, true, new Color(0.5f, 0.9f, 1f), 200f);

        UpdateBar();
    }

    public void SetCell(int cell)
    {
        this.cell = cell;

        ReturnToCell();
        UpdateInfo();
    }

    public void ReturnToCell()
    {
        transform.DOKill();
        transform.DOMove(BattleMgr.instance.GetCellPosition(cell), 0.12f).SetEase(Ease.OutQuad).SetLink(gameObject);
    }

    public void SetDrag(bool drag)
    {
        sortingGroup.sortingOrder = drag ? 40 : 20;
        transform.localScale = Vector3.one * (drag ? 1.15f : 1f);
    }

    public void MoveDrag(Vector3 position)
    {
        transform.DOKill();
        transform.position = position;
    }

    void UpdateBar()
    {
        hpFill.localScale = new Vector3(hp / maxHp, 1f, 1f);

        shieldRing.gameObject.SetActive(shield > 0f);
    }

    protected void UpdateInfo()
    {
        if (IsDown())
        {
            info.text = CSVMgr.instance.GetString("UNIT_TXT_DOWN");

            return;
        }

        info.text = GetInfo();
    }

    protected virtual string GetInfo()
    {
        if (cell < 3)
        {
            return CSVMgr.instance.GetString("UNIT_TXT_BLOCK", GetBlockMax());
        }

        return "";
    }

    public virtual int GetBlockMax()
    {
        if (cell >= 3)
        {
            return 0;
        }

        return UnitData.GetBlock(key);
    }

    protected virtual int GetHits()
    {
        return UnitData.GetHits(key);
    }

    protected virtual float GetDamage()
    {
        return UnitData.GetDamage(key);
    }

    public int GetKey()
    {
        return key;
    }

    public int GetCell()
    {
        return cell;
    }

    public int GetLane()
    {
        return cell % 3;
    }

    public float GetHp()
    {
        return hp;
    }

    public float GetShield()
    {
        return shield;
    }

    public bool IsDown()
    {
        return hp <= 0f;
    }
}
