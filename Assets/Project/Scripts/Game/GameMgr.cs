using System.Collections;
using System.IO;
using System.Text;
using Unity.Profiling;
using UnityEngine;

public class GameMgr : Singleton<GameMgr>
{
    const int PhaseCnt = 3;
    const float BaseCameraSize = 960f;
    const float BaseHalfWidth = 540f;

    int battle;

    bool isDevLoop;
    int devLoop;
    DevPhase devPhase;
    ProfilerRecorder gcRecorder;
    ProfilerRecorder memoryRecorder;
    long[] devPeakMemory = new long[PhaseCnt];
    long[] devGcAlloc = new long[PhaseCnt];
    float[] devFrameMax = new float[PhaseCnt];
    float[] devFrameSum = new float[PhaseCnt];
    int[] devFrameCnt = new int[PhaseCnt];
    StringBuilder devLog = new StringBuilder();

    void Start()
    {
        Camera mainCamera = BattleMgr.instance.GetCamera();

        mainCamera.orthographicSize = Mathf.Max(BaseCameraSize, BaseHalfWidth / mainCamera.aspect);

        UpgradeData.Reset();

        battle = 1;

        GameUIMgr.instance.Show();

        SetReady();
    }

    void Update()
    {
        if (isDevLoop)
        {
            ProcessDevMeasure();
        }
    }

    #region 흐름

    void SetReady()
    {
        BattleMgr.instance.SetBattle(battle);

        ReadyUIMgr.instance.Show();

        if (isDevLoop)
        {
            StartCoroutine("DevStart");
        }
    }

    public void StartBattle()
    {
        if (BattleMgr.instance.GetState() != BattleState.Ready)
        {
            return;
        }

        ReadyUIMgr.instance.Hide();

        BattleMgr.instance.StartBattle();
    }

    public void EndBattle(bool win)
    {
        if (!win)
        {
            ResultUIMgr.instance.Show(false);
        }
        else if (battle >= ConstValue.GetInt("BattleCount"))
        {
            ResultUIMgr.instance.Show(true);
        }
        else
        {
            UpgradeUIMgr.instance.Show(battle + 1);
        }

        if (isDevLoop)
        {
            EndDevBattle(win);
        }
    }

    public void SelectUpgrade(int key)
    {
        UpgradeData.AddData(key);

        battle++;

        SetReady();
    }

    public void Restart()
    {
        UpgradeData.Reset();

        battle = 1;

        SetReady();
    }

    #endregion

    #region 개발용 반복

    public void StartDevLoop()
    {
        if (isDevLoop || BattleMgr.instance.GetState() != BattleState.Ready)
        {
            return;
        }

        isDevLoop = true;
        devLoop = 0;
        devPhase = DevPhase.Ready;

        for (int i = 0; i < PhaseCnt; i++)
        {
            devPeakMemory[i] = 0;
            devGcAlloc[i] = 0;
            devFrameMax[i] = 0f;
            devFrameSum[i] = 0f;
            devFrameCnt[i] = 0;
        }

        devLog.Length = 0;

        gcRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
        memoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Total Used Memory");

        SystemMgr.instance.SetTimeScale(ConstValue.GetFloat("DevLoopTimeScale"));

        Restart();
    }

    public bool IsDevLoop()
    {
        return isDevLoop;
    }

    IEnumerator DevStart()
    {
        ToastMgr.instance.Show("TOAST_TXT_DEV_LOOP", devLoop + 1, ConstValue.GetInt("DevLoopCount"));

        yield return new WaitForSecondsRealtime(0.5f);

        AddDevLog(string.Format("DEV_LOOP {0} ready field={1} elapsed={2:F2} cargo={3} swap={4}", devLoop + 1, BattleMgr.instance.GetFieldCnt(), BattleMgr.instance.GetElapsed(), BattleMgr.instance.GetCargoHp(), BattleMgr.instance.GetSwapCnt()));

        devPhase = DevPhase.Battle;

        StartBattle();
    }

    void EndDevBattle(bool win)
    {
        AddDevLog(string.Format("DEV_LOOP {0} end win={1} elapsed={2:F2} cargo={3} checksum={4}", devLoop + 1, win, BattleMgr.instance.GetElapsed(), BattleMgr.instance.GetCargoHp(), BattleMgr.instance.GetChecksum()));

        devPhase = DevPhase.Return;

        StartCoroutine("DevNext");
    }

    IEnumerator DevNext()
    {
        yield return new WaitForSecondsRealtime(0.5f);

        if (UpgradeUIMgr.instance.IsActive())
        {
            UpgradeUIMgr.instance.Hide();
        }

        if (ResultUIMgr.instance.IsActive())
        {
            ResultUIMgr.instance.Hide();
        }

        devLoop++;

        if (devLoop >= ConstValue.GetInt("DevLoopCount"))
        {
            EndDevLoop();
        }

        Restart();

        yield return null;

        devPhase = DevPhase.Ready;
    }

    void EndDevLoop()
    {
        isDevLoop = false;

        SystemMgr.instance.SetTimeScale(1f);

        for (int i = 0; i < PhaseCnt; i++)
        {
            AddDevLog(string.Format("DEV_LOOP phase={0} peakMemoryMB={1:F2} gcAllocKB={2:F1} gcAllocPerFrameB={3:F0} frameAvgMs={4:F2} frameMaxMs={5:F2} frames={6}", (DevPhase)i, devPeakMemory[i] / 1048576f, devGcAlloc[i] / 1024f, devFrameCnt[i] > 0 ? (float)devGcAlloc[i] / devFrameCnt[i] : 0f, devFrameCnt[i] > 0 ? devFrameSum[i] / devFrameCnt[i] : 0f, devFrameMax[i], devFrameCnt[i]));
        }

        gcRecorder.Dispose();
        memoryRecorder.Dispose();

        File.WriteAllText(Path.Combine(Application.persistentDataPath, "dev_loop.txt"), devLog.ToString());
    }

    void ProcessDevMeasure()
    {
        int index = (int)devPhase;
        float frame = Time.unscaledDeltaTime * 1000f;

        devPeakMemory[index] = System.Math.Max(devPeakMemory[index], memoryRecorder.LastValue);
        devGcAlloc[index] += gcRecorder.LastValue;
        devFrameMax[index] = Mathf.Max(devFrameMax[index], frame);
        devFrameSum[index] += frame;
        devFrameCnt[index]++;
    }

    void AddDevLog(string line)
    {
        devLog.AppendLine(line);

        Debug.Log(line);
    }

    #endregion
}
