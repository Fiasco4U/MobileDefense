using UnityEngine;

public class Shooter : EnemyBase
{
    [SerializeField] SpriteRenderer aim;

    public override void SetItem(int key, int lane)
    {
        base.SetItem(key, lane);

        passed = true;
        attackTimer = EnemyData.GetInterval(key) * 0.6f;

        aim.gameObject.SetActive(false);
    }

    public override void Tick(float deltaTime)
    {
        UnitBase target = BattleMgr.instance.GetShooterTarget(lane);

        if (target == null || transform.position.y > EnemyData.GetStopY(key))
        {
            aim.gameObject.SetActive(false);

            Move(deltaTime);

            return;
        }

        attackTimer -= deltaTime;

        Vector3 from = transform.position;
        Vector3 to = BattleMgr.instance.GetCellPosition(target.GetCell());

        if (attackTimer <= EnemyData.GetWarn(key))
        {
            aim.gameObject.SetActive(true);
            aim.transform.position = (from + to) * 0.5f;
            aim.size = new Vector2(6f, Mathf.Abs(from.y - to.y));
        }

        if (attackTimer > 0f)
        {
            return;
        }

        attackTimer = EnemyData.GetInterval(key);

        aim.gameObject.SetActive(false);

        target.Hit(EnemyData.GetDamage(key));

        BattleMgr.instance.PlayBullet(from, to, EnemyData.GetColor(key), 14f);
    }
}
