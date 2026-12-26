using System.Collections.Generic;
using System.Globalization;

public class WaveData
{
    class CSV
    {
        public readonly int key;
        public readonly int battle;
        public readonly float time;
        public readonly int lane;
        public readonly int enemy;
        public readonly int count;
        public readonly float gap;

        public CSV(string[] fields)
        {
            int column = 0;

            key = int.Parse(fields[column++]);
            battle = int.Parse(fields[column++]);
            time = float.Parse(fields[column++], CultureInfo.InvariantCulture);
            lane = int.Parse(fields[column++]);
            enemy = int.Parse(fields[column++]);
            count = int.Parse(fields[column++]);
            gap = float.Parse(fields[column++], CultureInfo.InvariantCulture);
        }
    }

    static Dictionary<int, CSV> csv = new Dictionary<int, CSV>();

    public static void Clear()
    {
        csv.Clear();
    }

    public static void ADD(string[] fields)
    {
        csv.Add(int.Parse(fields[0]), new CSV(fields));
    }

    public static List<int> GetKeys(int battle)
    {
        List<int> keys = new List<int>();

        foreach (CSV row in csv.Values)
        {
            if (row.battle == battle)
            {
                keys.Add(row.key);
            }
        }

        keys.Sort((a, b) => csv[a].time != csv[b].time ? csv[a].time.CompareTo(csv[b].time) : a.CompareTo(b));

        return keys;
    }

    public static float GetTime(int key)
    {
        return csv[key].time;
    }

    public static int GetLane(int key)
    {
        return csv[key].lane;
    }

    public static int GetEnemy(int key)
    {
        return csv[key].enemy;
    }

    public static int GetCount(int key)
    {
        return csv[key].count;
    }

    public static float GetGap(int key)
    {
        return csv[key].gap;
    }

    public static string GetDesc(int key)
    {
        return CSVMgr.instance.GetString("WAVE_TXT_ROW", (int)csv[key].time, GetLaneName(csv[key].lane), EnemyData.GetName(csv[key].enemy), csv[key].count);
    }

    public static string GetLaneName(int lane)
    {
        return CSVMgr.instance.GetString(string.Format("LANE_NAME_{0}", lane));
    }
}
