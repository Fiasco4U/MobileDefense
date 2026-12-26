using DG.Tweening;
using UnityEngine;

public class CargoObj : MonoBehaviour
{
    [SerializeField] SpriteRenderer body;
    [SerializeField] SpriteRenderer[] pips;

    public void SetItem(int hp)
    {
        transform.DOComplete();
        body.DOComplete();

        UpdatePips(hp);
    }

    public void PlayHit(int hp, int damage)
    {
        UpdatePips(hp);

        transform.DOComplete();
        transform.DOPunchPosition(Vector3.right * 20f, 0.25f, 8).SetLink(gameObject);

        body.DOComplete();
        body.color = new Color(1f, 0.4f, 0.35f);
        body.DOColor(new Color(0.72f, 0.52f, 0.33f), 0.3f).SetLink(gameObject);

        BattleMgr.instance.ShowFloatText(transform.position + new Vector3(0f, 90f, 0f), CSVMgr.instance.GetString("FLOAT_TXT_DAMAGE", damage), new Color(1f, 0.4f, 0.35f));
    }

    void UpdatePips(int hp)
    {
        for (int i = 0; i < pips.Length; i++)
        {
            pips[i].color = i < hp ? new Color(1f, 0.85f, 0.3f) : new Color(0.25f, 0.25f, 0.28f);
        }
    }
}
