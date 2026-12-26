using UnityEngine;

public class Mechanic : UnitBase
{
    float shieldTimer;

    public override void ResetUnit(int cell)
    {
        base.ResetUnit(cell);

        shieldTimer = UnitData.GetShieldInterval(key);
    }

    public override void Tick(float deltaTime)
    {
        base.Tick(deltaTime);

        if (IsDown())
        {
            return;
        }

        shieldTimer -= deltaTime;

        if (shieldTimer > 0f)
        {
            return;
        }

        UnitBase ally = BattleMgr.instance.GetLaneAlly(GetLane(), this);

        if (ally == null)
        {
            shieldTimer = 0f;

            return;
        }

        shieldTimer = UnitData.GetShieldInterval(key);

        ally.AddShield(UnitData.GetShield(key) + UpgradeData.GetValue(UpgradeType.MechanicShield));

        BattleMgr.instance.PlayBullet(transform.position, ally.transform.position, new Color(0.5f, 0.9f, 1f), 8f);
    }
}
