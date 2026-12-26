using System;
using System.Collections.Generic;
using System.Text;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class GameUIMgr : Popup<GameUIMgr>
{
    [Serializable]
    struct TMP
    {
        public TextMeshProUGUI battle;
        public TextMeshProUGUI timeLabel;
        public TextMeshProUGUI time;
        public TextMeshProUGUI cargo;
        public TextMeshProUGUI swap;
        public TextMeshProUGUI next;
        public TextMeshProUGUI upgrade;
    }

    [SerializeField] TMP tmp;

    int second = -1;
    int nextWave = -1;

    void Update()
    {
        if (!IsActive())
        {
            return;
        }

        UpdateTime();
        UpdateNext();
    }

    public override void SetScreen()
    {
        tmp.timeLabel.text = CSVMgr.instance.GetString("GAME_TXT_TIME_LABEL");

        Refresh();
    }

    public void Refresh()
    {
        second = -1;
        nextWave = -1;

        tmp.battle.text = CSVMgr.instance.GetString("GAME_TXT_BATTLE", BattleMgr.instance.GetBattle(), ConstValue.GetInt("BattleCount"));

        UpdateTime();
        UpdateNext();
        UpdateCargo();
        UpdateSwap();
        UpdateUpgrade();
    }

    void UpdateTime()
    {
        int value = Mathf.CeilToInt(BattleMgr.instance.GetRemainTime());

        if (value == second)
        {
            return;
        }

        second = value;

        tmp.time.text = CSVMgr.instance.GetString("GAME_TXT_TIME", value);
        tmp.time.color = value <= 10 && BattleMgr.instance.GetState() == BattleState.Battle ? new Color(1f, 0.85f, 0.3f) : Color.white;
    }

    void UpdateNext()
    {
        int wave = BattleMgr.instance.GetNextWave();

        if (wave == nextWave)
        {
            return;
        }

        nextWave = wave;

        tmp.next.text = wave == 0 ? CSVMgr.instance.GetString("GAME_TXT_NEXT_NONE") : CSVMgr.instance.GetString("GAME_TXT_NEXT", WaveData.GetDesc(wave));
    }

    public void UpdateCargo()
    {
        tmp.cargo.text = CSVMgr.instance.GetString("GAME_TXT_CARGO", BattleMgr.instance.GetCargoHp(), ConstValue.GetInt("CargoHp"));

        tmp.cargo.transform.DOComplete();
        tmp.cargo.transform.DOPunchScale(Vector3.one * 0.15f, 0.2f, 4);
    }

    public void UpdateSwap()
    {
        bool locked = BattleMgr.instance.GetState() == BattleState.Battle && BattleMgr.instance.GetSwapCnt() <= 0;

        tmp.swap.text = locked ? CSVMgr.instance.GetString("GAME_TXT_SWAP_LOCK") : CSVMgr.instance.GetString("GAME_TXT_SWAP", BattleMgr.instance.GetSwapCnt());
        tmp.swap.color = locked ? new Color(1f, 0.45f, 0.4f) : Color.white;

        tmp.swap.transform.DOComplete();
        tmp.swap.transform.DOPunchScale(Vector3.one * 0.15f, 0.2f, 4);
    }

    void UpdateUpgrade()
    {
        List<int> keys = UpgradeData.GetData();

        if (keys.Count == 0)
        {
            tmp.upgrade.text = CSVMgr.instance.GetString("GAME_TXT_UPGRADE_NONE");

            return;
        }

        StringBuilder names = new StringBuilder();

        for (int i = 0; i < keys.Count; i++)
        {
            if (i > 0)
            {
                names.Append(", ");
            }

            names.Append(UpgradeData.GetName(keys[i]));
        }

        tmp.upgrade.text = CSVMgr.instance.GetString("GAME_TXT_UPGRADE", names.ToString());
    }
}
