using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class UnitData
{
    class CSV
    {
        public readonly int key;
        public readonly float hp;
        public readonly float damage;
        public readonly float interval;
        public readonly float range;
        public readonly int block;
        public readonly int hits;
        public readonly float shield;
        public readonly float shieldInterval;
        public readonly Color color;

        public CSV(string[] fields)
        {
            int column = 0;

            key = int.Parse(fields[column++]);
            hp = float.Parse(fields[column++], CultureInfo.InvariantCulture);
            damage = float.Parse(fields[column++], CultureInfo.InvariantCulture);
            interval = float.Parse(fields[column++], CultureInfo.InvariantCulture);
            range = float.Parse(fields[column++], CultureInfo.InvariantCulture);
            block = int.Parse(fields[column++]);
            hits = int.Parse(fields[column++]);
            shield = float.Parse(fields[column++], CultureInfo.InvariantCulture);
            shieldInterval = float.Parse(fields[column++], CultureInfo.InvariantCulture);
            ColorUtility.TryParseHtmlString(string.Format("#{0}", fields[column++]), out color);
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

    public static List<int> GetKeys()
    {
        return new List<int>(csv.Keys);
    }

    public static string GetName(int key)
    {
        return CSVMgr.instance.GetString(string.Format("UNIT_NAME_{0}", key));
    }

    public static float GetHp(int key)
    {
        return csv[key].hp;
    }

    public static float GetDamage(int key)
    {
        return csv[key].damage;
    }

    public static float GetInterval(int key)
    {
        return csv[key].interval;
    }

    public static float GetRange(int key)
    {
        return csv[key].range;
    }

    public static int GetBlock(int key)
    {
        return csv[key].block;
    }

    public static int GetHits(int key)
    {
        return csv[key].hits;
    }

    public static float GetShield(int key)
    {
        return csv[key].shield;
    }

    public static float GetShieldInterval(int key)
    {
        return csv[key].shieldInterval;
    }

    public static Color GetColor(int key)
    {
        return csv[key].color;
    }
}
