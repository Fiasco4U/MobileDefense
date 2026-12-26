using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ReadyUIMgr : Popup<ReadyUIMgr>
{
    [Serializable]
    struct TMP
    {
        public TextMeshProUGUI title;
        public TextMeshProUGUI wave;
        public TextMeshProUGUI waves;
        public TextMeshProUGUI hint;
        public TextMeshProUGUI start;
        public TextMeshProUGUI dev;
    }

    [Serializable]
    struct Btn
    {
        public Button start;
        public Button dev;
    }

    [SerializeField] TMP tmp;
    [SerializeField] Btn btn;

    public override void SetScreen()
    {
        UIMgr.instance.AddButtonAction(btn.start, OnStartClick, "SFX_UI_Click");
        UIMgr.instance.AddButtonAction(btn.dev, OnDevClick, "SFX_UI_Click");

        btn.dev.gameObject.SetActive(Debug.isDebugBuild && !GameMgr.instance.IsDevLoop());

        tmp.title.text = CSVMgr.instance.GetString("READY_TITLE", BattleMgr.instance.GetBattle());
        tmp.wave.text = CSVMgr.instance.GetString("READY_TXT_WAVE");
        tmp.hint.text = CSVMgr.instance.GetString("READY_TXT_HINT", ConstValue.GetInt("SwapCount"));
        tmp.start.text = CSVMgr.instance.GetString("READY_BTN_START");
        tmp.dev.text = CSVMgr.instance.GetString("READY_BTN_DEV");

        tmp.waves.text = GetWaveText(BattleMgr.instance.GetWaves());
    }

    public static string GetWaveText(List<int> waves)
    {
        StringBuilder text = new StringBuilder();

        for (int i = 0; i < waves.Count; i++)
        {
            if (i > 0)
            {
                text.Append('\n');
            }

            text.Append(WaveData.GetDesc(waves[i]));
        }

        return text.ToString();
    }

    void OnStartClick()
    {
        GameMgr.instance.StartBattle();
    }

    void OnDevClick()
    {
        GameMgr.instance.StartDevLoop();
    }
}
