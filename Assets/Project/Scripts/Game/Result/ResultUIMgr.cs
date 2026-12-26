using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultUIMgr : Popup<ResultUIMgr>
{
    [Serializable]
    struct TMP
    {
        public TextMeshProUGUI title;
        public TextMeshProUGUI info;
        public TextMeshProUGUI retry;
    }

    [Serializable]
    struct Btn
    {
        public Button retry;
    }

    [SerializeField] TMP tmp;
    [SerializeField] Btn btn;

    bool win;
    bool clicked;

    public void Show(bool win)
    {
        this.win = win;

        base.Show();
    }

    public override void SetScreen()
    {
        clicked = false;

        UIMgr.instance.AddButtonAction(btn.retry, OnRetryClick, "SFX_UI_Click");

        tmp.title.text = CSVMgr.instance.GetString(win ? "RESULT_TITLE_WIN" : "RESULT_TITLE_LOSE");
        tmp.info.text = win ? CSVMgr.instance.GetString("RESULT_TXT_WIN", GetUpgradeText()) : CSVMgr.instance.GetString("RESULT_TXT_LOSE", BattleMgr.instance.GetBattle());
        tmp.retry.text = CSVMgr.instance.GetString("RESULT_BTN_RETRY");
    }

    string GetUpgradeText()
    {
        List<int> keys = UpgradeData.GetData();
        StringBuilder text = new StringBuilder();

        for (int i = 0; i < keys.Count; i++)
        {
            if (i > 0)
            {
                text.Append(", ");
            }

            text.Append(UpgradeData.GetName(keys[i]));
        }

        return text.ToString();
    }

    void OnRetryClick()
    {
        if (clicked)
        {
            return;
        }

        clicked = true;

        Hide();

        GameMgr.instance.Restart();
    }
}
