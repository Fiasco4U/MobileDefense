using DG.Tweening;
using UnityEngine;

public class Charger : EnemyBase
{
    [SerializeField] SpriteRenderer warn;

    float warnTimer;

    public override void SetItem(int key, int lane)
    {
        base.SetItem(key, lane);

        warnTimer = EnemyData.GetWarn(key);

        float top = transform.position.y;
        float bottom = ConstValue.GetFloat("CargoY");

        warn.gameObject.SetActive(true);
        warn.transform.position = new Vector3(transform.position.x, (top + bottom) * 0.5f, 0f);
        warn.size = new Vector2(ConstValue.GetFloat("CellWidth") - 40f, top - bottom);
        warn.color = new Color(1f, 0.15f, 0.25f, 0.45f);
        warn.DOFade(0.1f, 0.15f).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);

        body.transform.DOShakePosition(warnTimer, 8f, 30).SetLink(gameObject);
    }

    public override void Tick(float deltaTime)
    {
        if (warnTimer > 0f)
        {
            warnTimer -= deltaTime;

            if (warnTimer <= 0f)
            {
                warn.DOKill();
                warn.gameObject.SetActive(false);
            }

            return;
        }

        base.Tick(deltaTime);
    }

    public bool IsWarning()
    {
        return warnTimer > 0f;
    }
}
