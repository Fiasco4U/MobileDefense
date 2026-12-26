using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeUIMgr : Popup<UpgradeUIMgr>
{
    [Serializable]
    struct TMP
    {
        public TextMeshProUGUI title;
        public TextMeshProUGUI threat;
        public TextMeshProUGUI threatInfo;
        public TextMeshProUGUI waves;
        public TextMeshProUGUI pick;
        public TextMeshProUGUI[] names;
        public TextMeshProUGUI[] descs;
    }

    [Serializable]
    struct Btn
    {
        public Button[] picks;
    }

    [SerializeField] TMP tmp;
    [SerializeField] Btn btn;

    int nextBattle;
    bool picked;

    public void Show(int nextBattle)
    {
        this.nextBattle = nextBattle;

        base.Show();
    }

    public override void SetScreen()
    {
        picked = false;

        List<int> candidates = UpgradeData.GetCandidates();

        for (int i = 0; i < btn.picks.Length; i++)
        {
            btn.picks[i].gameObject.SetActive(i < candidates.Count);

            if (i >= candidates.Count)
            {
                continue;
            }

            int key = candidates[i];

            UIMgr.instance.AddButtonAction(btn.picks[i], () => OnPickClick(key), "SFX_UI_Click");

            tmp.names[i].text = UpgradeData.GetName(key);
            tmp.descs[i].text = UpgradeData.GetDesc(key);
        }

        tmp.title.text = CSVMgr.instance.GetString("UPGRADE_TITLE", nextBattle - 1);
        tmp.threat.text = CSVMgr.instance.GetString("UPGRADE_TXT_THREAT", nextBattle);
        tmp.threatInfo.text = CSVMgr.instance.GetString(string.Format("THREAT_TXT_{0}", nextBattle));
        tmp.waves.text = ReadyUIMgr.GetWaveText(WaveData.GetKeys(nextBattle));
        tmp.pick.text = CSVMgr.instance.GetString("UPGRADE_TXT_PICK");
    }

    void OnPickClick(int key)
    {
        if (picked)
        {
            return;
        }

        picked = true;

        Hide();

        GameMgr.instance.SelectUpgrade(key);
    }
}
