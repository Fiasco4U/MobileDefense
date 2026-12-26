using System.Collections.Generic;
using System.Globalization;

public class UpgradeData
{
    class CSV
    {
        public readonly int key;
        public readonly float value;

        public CSV(string[] fields)
        {
            int column = 0;

            key = int.Parse(fields[column++]);
            value = float.Parse(fields[column++], CultureInfo.InvariantCulture);
        }
    }

    const int CandidateCnt = 3;

    static Dictionary<int, CSV> csv = new Dictionary<int, CSV>();

    public static void Clear()
    {
        csv.Clear();
    }

    public static void ADD(string[] fields)
    {
        csv.Add(int.Parse(fields[0]), new CSV(fields));
    }

    public static string GetName(int key)
    {
        return CSVMgr.instance.GetString(string.Format("UPGRADE_NAME_{0}", key));
    }

    public static string GetDesc(int key)
    {
        return CSVMgr.instance.GetString(string.Format("UPGRADE_DESC_{0}", key), csv[key].value);
    }

    public static List<int> GetCandidates()
    {
        List<int> keys = new List<int>(csv.Keys);
        List<int> candidates = new List<int>();

        keys.Sort();

        for (int i = 0; i < keys.Count && candidates.Count < CandidateCnt; i++)
        {
            if (!data.Contains(keys[i]))
            {
                candidates.Add(keys[i]);
            }
        }

        return candidates;
    }

    static List<int> data = new List<int>();

    public static void Reset()
    {
        data.Clear();
    }

    public static void AddData(int key)
    {
        if (!data.Contains(key))
        {
            data.Add(key);
        }
    }

    public static List<int> GetData()
    {
        return data;
    }

    public static bool Has(UpgradeType type)
    {
        return data.Contains((int)type);
    }

    public static float GetValue(UpgradeType type)
    {
        if (!Has(type))
        {
            return 0f;
        }

        return csv[(int)type].value;
    }
}
