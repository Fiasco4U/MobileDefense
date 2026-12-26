using DG.Tweening;
using UnityEngine;

public class BulletObj : MonoBehaviour
{
    [SerializeField] SpriteRenderer line;

    public void SetItem(Vector3 from, Vector3 to, Color color, float width)
    {
        Vector3 direction = to - from;

        transform.position = (from + to) * 0.5f;
        transform.rotation = Quaternion.FromToRotation(Vector3.up, direction.sqrMagnitude > 0f ? direction : Vector3.up);

        line.size = new Vector2(width, direction.magnitude);
        line.color = color;

        line.DOFade(0f, 0.15f).SetEase(Ease.InQuad).SetLink(gameObject).OnComplete(Return);
    }

    void Return()
    {
        BattleMgr.instance.ReturnPooled("BulletObj", gameObject);
    }
}
