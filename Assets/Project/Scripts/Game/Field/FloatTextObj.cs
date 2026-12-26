using DG.Tweening;
using TMPro;
using UnityEngine;

public class FloatTextObj : MonoBehaviour
{
    [SerializeField] TextMeshPro tmp;

    public void SetItem(string text, Color color)
    {
        tmp.text = text;
        tmp.color = color;

        transform.DOMoveY(transform.position.y + 70f, 0.7f).SetEase(Ease.OutQuad).SetLink(gameObject);
        tmp.DOFade(0f, 0.7f).SetEase(Ease.InQuad).SetLink(gameObject).OnComplete(() => Destroy(gameObject));
    }
}
