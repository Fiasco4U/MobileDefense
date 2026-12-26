using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class BattleMgr : Singleton<BattleMgr>
{
    struct Spawn
    {
        public float time;
        public int lane;
        public int enemy;
    }

    [SerializeField] Camera mainCamera;
    [SerializeField] Transform baseUnit;
    [SerializeField] Transform baseEnemy;
    [SerializeField] Transform baseBullet;
    [SerializeField] Transform baseEffect;
    [SerializeField] CargoObj cargo;
    [SerializeField] CellObj[] cells;

    List<UnitBase> units = new List<UnitBase>();
    UnitBase[] slots = new UnitBase[6];
    List<EnemyBase> enemies = new List<EnemyBase>();
    List<EnemyBase> targets = new List<EnemyBase>();
    List<Spawn> spawns = new List<Spawn>();
    List<int> waves = new List<int>();
    List<WarningObj> warnings = new List<WarningObj>();
    Dictionary<string, List<GameObject>> pools = new Dictionary<string, List<GameObject>>();

    BattleState state = BattleState.Result;
    int battle;
    int tick;
    float accumulator;
    float tickTime;
    int spawnIndex;
    int warningIndex;
    int cargoHp;
    int swapCnt;
    bool swapShieldUsed;
    int checksum;

    void Update()
    {
        if (state != BattleState.Battle)
        {
            return;
        }

        accumulator += Time.deltaTime;

        while (accumulator >= tickTime && state == BattleState.Battle)
        {
            accumulator -= tickTime;

            Tick();
        }
    }

    #region 전투 준비·정리

    public void SetBattle(int battle)
    {
        ClearBattle();

        this.battle = battle;

        tickTime = ConstValue.GetFloat("TickTime");
        cargoHp = ConstValue.GetInt("CargoHp");
        swapCnt = ConstValue.GetInt("SwapCount");
        swapShieldUsed = false;

        SetSpawns();
        SetUnits();
        SetCells();

        cargo.SetItem(cargoHp);

        state = BattleState.Ready;

        GameUIMgr.instance.Refresh();
    }

    public void StartBattle()
    {
        if (state != BattleState.Ready)
        {
            return;
        }

        state = BattleState.Battle;

        ResourceMgr.instance.PlayFX("SFX_Round");

        GameUIMgr.instance.Refresh();
    }

    void ClearBattle()
    {
        DragMgr.instance.CancelDrag();

        for (int i = 0; i < enemies.Count; i++)
        {
            enemies[i].transform.DOKill();
        }

        baseEnemy.DestroyChildren();
        baseBullet.DestroyChildren();
        baseEffect.DestroyChildren();

        enemies.Clear();
        targets.Clear();
        spawns.Clear();
        warnings.Clear();
        pools.Clear();

        tick = 0;
        checksum = 0;
        accumulator = 0f;
        spawnIndex = 0;
        warningIndex = 0;
    }

    void SetSpawns()
    {
        waves = WaveData.GetKeys(battle);

        for (int i = 0; i < waves.Count; i++)
        {
            for (int j = 0; j < WaveData.GetCount(waves[i]); j++)
            {
                Spawn spawn = new Spawn();

                spawn.time = WaveData.GetTime(waves[i]) + WaveData.GetGap(waves[i]) * j;
                spawn.lane = WaveData.GetLane(waves[i]);
                spawn.enemy = WaveData.GetEnemy(waves[i]);

                spawns.Add(spawn);
            }
        }

        spawns.Sort((a, b) => a.time.CompareTo(b.time));
    }

    void SetUnits()
    {
        if (units.Count == 0)
        {
            List<int> keys = UnitData.GetKeys();

            for (int i = 0; i < keys.Count; i++)
            {
                UnitBase unit = ResourceMgr.instance.GetPrefab("Game", ((UnitType)keys[i]).ToString()).GetComponent<UnitBase>();

                unit.transform.SetParent(baseUnit);
                unit.transform.localScale = Vector3.one;

                unit.SetItem(keys[i]);

                units.Add(unit);
            }
        }

        for (int i = 0; i < slots.Length; i++)
        {
            slots[i] = null;
        }

        for (int i = 0; i < units.Count; i++)
        {
            int cell = ConstValue.GetInt(string.Format("StartCell{0}", units[i].GetKey()));

            slots[cell] = units[i];

            units[i].ResetUnit(cell);
        }
    }

    void SetCells()
    {
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i].SetItem(GetCellPosition(i), new Vector2(ConstValue.GetFloat("CellWidth"), ConstValue.GetFloat("CellHeight")), i < 3);
        }
    }

    public void EndBattle(bool win)
    {
        if (state != BattleState.Battle)
        {
            return;
        }

        state = BattleState.Result;

        DragMgr.instance.CancelDrag();

        ResourceMgr.instance.PlayFX(win ? "SFX_Round" : "SFX_Defeat");

        GameUIMgr.instance.Refresh();

        GameMgr.instance.EndBattle(win);
    }

    #endregion

    #region 틱

    void Tick()
    {
        tick++;

        float time = GetElapsed();

        ProcessWarning(time);
        ProcessSpawn(time);

        for (int i = 0; i < enemies.Count; i++)
        {
            enemies[i].Tick(tickTime);
        }

        RemoveDeadEnemies();

        for (int i = 0; i < units.Count; i++)
        {
            units[i].Tick(tickTime);
        }

        RemoveDeadEnemies();

        if (state != BattleState.Battle)
        {
            return;
        }

        if (time >= ConstValue.GetFloat("BattleTime"))
        {
            EndBattle(true);
        }
    }

    void ProcessWarning(float time)
    {
        while (warningIndex < waves.Count && time >= WaveData.GetTime(waves[warningIndex]) - ConstValue.GetFloat("WarningTime"))
        {
            int key = waves[warningIndex];

            WarningObj warning = ResourceMgr.instance.GetEffect("Game", "WarningObj").GetComponent<WarningObj>();

            warning.transform.SetParent(baseEffect);
            warning.transform.localScale = Vector3.one;
            warning.transform.position = new Vector3(GetLaneX(WaveData.GetLane(key)), ConstValue.GetFloat("SpawnY") - 90f, 0f);

            warning.SetItem(key, WaveData.GetTime(key) + WaveData.GetGap(key) * (WaveData.GetCount(key) - 1));

            warnings.Add(warning);

            warningIndex++;
        }

        for (int i = warnings.Count - 1; i >= 0; i--)
        {
            if (time >= warnings[i].GetEndTime())
            {
                Destroy(warnings[i].gameObject);

                warnings.RemoveAt(i);
            }
        }
    }

    void ProcessSpawn(float time)
    {
        while (spawnIndex < spawns.Count && time >= spawns[spawnIndex].time)
        {
            SpawnEnemy(spawns[spawnIndex].enemy, spawns[spawnIndex].lane);

            spawnIndex++;
        }
    }

    void SpawnEnemy(int key, int lane)
    {
        EnemyBase enemy = ResourceMgr.instance.GetPrefab("Game", EnemyData.GetPrefabName(key)).GetComponent<EnemyBase>();

        enemy.transform.SetParent(baseEnemy);
        enemy.transform.localScale = Vector3.one;
        enemy.transform.position = new Vector3(GetLaneX(lane) + (spawnIndex % 3 - 1) * ConstValue.GetFloat("SpawnOffset"), ConstValue.GetFloat("SpawnY"), 0f);

        enemy.SetItem(key, lane);

        enemies.Add(enemy);

        AddChecksum(key * 10 + lane);
    }

    void RemoveDeadEnemies()
    {
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            if (enemies[i].IsDying())
            {
                enemies[i].PlayDie();

                enemies.RemoveAt(i);
            }
        }
    }

    public float GetElapsed()
    {
        return tick * tickTime;
    }

    public float GetRemainTime()
    {
        return Mathf.Max(0f, ConstValue.GetFloat("BattleTime") - GetElapsed());
    }

    #endregion

    #region 규칙

    public List<EnemyBase> GetTargets(int lane, float minY, float maxY, int count)
    {
        targets.Clear();

        for (int i = 0; i < enemies.Count; i++)
        {
            EnemyBase enemy = enemies[i];
            float y = enemy.transform.position.y;

            if (enemy.GetLane() != lane || enemy.IsDying() || y < minY || y > maxY)
            {
                continue;
            }

            int index = targets.Count;

            while (index > 0 && targets[index - 1].transform.position.y > y)
            {
                index--;
            }

            targets.Insert(index, enemy);
        }

        if (targets.Count > count)
        {
            targets.RemoveRange(count, targets.Count - count);
        }

        return targets;
    }

    public UnitBase GetShooterTarget(int lane)
    {
        UnitBase front = slots[lane];

        if (front != null && !front.IsDown())
        {
            return front;
        }

        UnitBase back = slots[lane + 3];

        if (back != null && !back.IsDown())
        {
            return back;
        }

        return null;
    }

    public UnitBase GetLaneAlly(int lane, UnitBase self)
    {
        for (int row = 0; row < 2; row++)
        {
            UnitBase unit = slots[row * 3 + lane];

            if (unit != null && unit != self && !unit.IsDown())
            {
                return unit;
            }
        }

        return null;
    }

    public bool TryBlock(EnemyBase enemy)
    {
        UnitBase front = slots[enemy.GetLane()];

        if (front == null || front.IsDown())
        {
            return false;
        }

        if (GetBlockCnt(front) >= front.GetBlockMax())
        {
            return false;
        }

        enemy.SetBlocker(front);

        return true;
    }

    public int GetBlockCnt(UnitBase unit)
    {
        int count = 0;

        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i].GetBlocker() == unit && !enemies[i].IsDying())
            {
                count++;
            }
        }

        return count;
    }

    public void RefreshBlock()
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            UnitBase blocker = enemies[i].GetBlocker();

            if (blocker == null)
            {
                continue;
            }

            if (blocker.IsDown() || slots[enemies[i].GetLane()] != blocker)
            {
                enemies[i].SetBlocker(null);
            }
        }
    }

    public void DamageCargo(int damage, Vector3 position)
    {
        if (state != BattleState.Battle)
        {
            return;
        }

        cargoHp = Mathf.Max(0, cargoHp - damage);

        AddChecksum(1000 + damage);

        cargo.PlayHit(cargoHp, damage);

        PlayEffect(position, true, new Color(1f, 0.3f, 0.25f), 160f);

        ResourceMgr.instance.PlayFX("SFX_Hurt");

        mainCamera.transform.DOComplete();
        mainCamera.transform.DOShakePosition(0.2f, 18f, 20);

        GameUIMgr.instance.UpdateCargo();

        if (cargoHp <= 0)
        {
            EndBattle(false);
        }
    }

    #endregion

    #region 배치·교대

    public bool CanDrag(UnitBase unit)
    {
        if (unit == null || unit.IsDown())
        {
            return false;
        }

        if (state == BattleState.Ready)
        {
            return true;
        }

        return state == BattleState.Battle && swapCnt > 0;
    }

    public bool DropUnit(UnitBase unit, int cell)
    {
        if (!CanDrag(unit) || cell < 0 || cell == unit.GetCell())
        {
            return false;
        }

        UnitBase target = slots[cell];

        if (target != null && target.IsDown())
        {
            ToastMgr.instance.Show("TOAST_TXT_DOWN");

            return false;
        }

        int from = unit.GetCell();

        if (state == BattleState.Battle)
        {
            swapCnt--;

            if (UpgradeData.Has(UpgradeType.SwapShield) && !swapShieldUsed)
            {
                swapShieldUsed = true;

                unit.AddShield(UpgradeData.GetValue(UpgradeType.SwapShield));
            }
        }

        slots[from] = target;
        slots[cell] = unit;

        unit.SetCell(cell);

        if (target != null)
        {
            target.SetCell(from);
        }

        RefreshBlock();

        ResourceMgr.instance.PlayFX("SFX_Load");

        GameUIMgr.instance.UpdateSwap();

        return true;
    }

    public int GetCellIndex(Vector3 position)
    {
        for (int i = 0; i < 6; i++)
        {
            Vector3 center = GetCellPosition(i);

            if (Mathf.Abs(position.x - center.x) <= ConstValue.GetFloat("CellWidth") * 0.5f && Mathf.Abs(position.y - center.y) <= ConstValue.GetFloat("CellHeight") * 0.5f)
            {
                return i;
            }
        }

        return -1;
    }

    public UnitBase GetUnit(int cell)
    {
        if (cell < 0)
        {
            return null;
        }

        return slots[cell];
    }

    public void SetCellHighlight(int cell)
    {
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i].SetHighlight(i == cell);
        }
    }

    public Vector3 GetCellPosition(int cell)
    {
        return new Vector3(GetLaneX(cell % 3), cell < 3 ? ConstValue.GetFloat("FrontY") : ConstValue.GetFloat("BackY"), 0f);
    }

    public float GetLaneX(int lane)
    {
        return (lane - 1) * ConstValue.GetFloat("LaneWidth");
    }

    public float GetBlockY()
    {
        return ConstValue.GetFloat("FrontY") + ConstValue.GetFloat("BlockOffset");
    }

    public int GetSwapCnt()
    {
        return swapCnt;
    }

    #endregion

    #region 조회

    public BattleState GetState()
    {
        return state;
    }

    public int GetBattle()
    {
        return battle;
    }

    public int GetCargoHp()
    {
        return cargoHp;
    }

    public int GetEnemyCnt()
    {
        return enemies.Count;
    }

    public int GetFieldCnt()
    {
        return baseEnemy.childCount + baseBullet.childCount + baseEffect.childCount;
    }

    public void AddChecksum(int value)
    {
        checksum = unchecked(checksum * 31 + tick * 7 + value);
    }

    public int GetChecksum()
    {
        return checksum;
    }

    public int GetNextWave()
    {
        float time = GetElapsed();

        for (int i = 0; i < waves.Count; i++)
        {
            float waveTime = WaveData.GetTime(waves[i]);

            if (tick == 0 ? waveTime >= time : waveTime > time)
            {
                return waves[i];
            }
        }

        return 0;
    }

    public List<int> GetWaves()
    {
        return waves;
    }

    public Camera GetCamera()
    {
        return mainCamera;
    }

    #endregion

    #region 연출

    public void PlayBullet(Vector3 from, Vector3 to, Color color, float width)
    {
        BulletObj bullet = GetPooled("BulletObj", baseBullet).GetComponent<BulletObj>();

        bullet.SetItem(from, to, color, width);
    }

    public void PlayEffect(Vector3 position, bool ring, Color color, float size)
    {
        EffectObj effect = GetPooled("EffectObj", baseEffect).GetComponent<EffectObj>();

        effect.transform.position = position;

        effect.SetItem(ring, color, size);
    }

    GameObject GetPooled(string key, Transform parent)
    {
        if (!pools.ContainsKey(key))
        {
            pools.Add(key, new List<GameObject>());
        }

        List<GameObject> pool = pools[key];

        if (pool.Count > 0)
        {
            GameObject pooled = pool[pool.Count - 1];

            pool.RemoveAt(pool.Count - 1);
            pooled.SetActive(true);

            return pooled;
        }

        GameObject created = ResourceMgr.instance.GetEffect("Game", key);

        created.transform.SetParent(parent);
        created.transform.localScale = Vector3.one;

        return created;
    }

    public void ReturnPooled(string key, GameObject pooled)
    {
        if (!pools.ContainsKey(key))
        {
            return;
        }

        pooled.SetActive(false);

        pools[key].Add(pooled);
    }

    public void ShowFloatText(Vector3 position, string text, Color color)
    {
        FloatTextObj floatText = ResourceMgr.instance.GetEffect("Game", "FloatTextObj").GetComponent<FloatTextObj>();

        floatText.transform.SetParent(baseEffect);
        floatText.transform.position = position;

        floatText.SetItem(text, color);
    }

    #endregion
}
