using DG.Tweening;
using TMPro;
using UnityEngine;

public class WarningObj : MonoBehaviour
{
    [SerializeField] SpriteRenderer icon;
    [SerializeField] SpriteRenderer arrow;
    [SerializeField] TextMeshPro tmp;

    float endTime;

    public void SetItem(int wave, float endTime)
    {
        this.endTime = endTime;

        int enemy = WaveData.GetEnemy(wave);

        icon.color = EnemyData.GetColor(enemy);
        tmp.text = CSVMgr.instance.GetString("WAVE_TXT_WARNING", EnemyData.GetName(enemy), WaveData.GetCount(wave));

        arrow.DOFade(0.2f, 0.25f).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
    }

    public float GetEndTime()
    {
        return endTime;
    }
}
