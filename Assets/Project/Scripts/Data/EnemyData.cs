using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class EnemyData
{
    class CSV
    {
        public readonly int key;
        public readonly float hp;
        public readonly float speed;
        public readonly float damage;
        public readonly float interval;
        public readonly int cargoDamage;
        public readonly float size;
        public readonly float warn;
        public readonly float stopY;
        public readonly Color color;

        public CSV(string[] fields)
        {
            int column = 0;

            key = int.Parse(fields[column++]);
            hp = float.Parse(fields[column++], CultureInfo.InvariantCulture);
            speed = float.Parse(fields[column++], CultureInfo.InvariantCulture);
            damage = float.Parse(fields[column++], CultureInfo.InvariantCulture);
            interval = float.Parse(fields[column++], CultureInfo.InvariantCulture);
            cargoDamage = int.Parse(fields[column++]);
            size = float.Parse(fields[column++], CultureInfo.InvariantCulture);
            warn = float.Parse(fields[column++], CultureInfo.InvariantCulture);
            stopY = float.Parse(fields[column++], CultureInfo.InvariantCulture);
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

    public static string GetName(int key)
    {
        return CSVMgr.instance.GetString(string.Format("ENEMY_NAME_{0}", key));
    }

    public static string GetPrefabName(int key)
    {
        return ((EnemyType)key).ToString();
    }

    public static float GetHp(int key)
    {
        return csv[key].hp;
    }

    public static float GetSpeed(int key)
    {
        return csv[key].speed;
    }

    public static float GetDamage(int key)
    {
        return csv[key].damage;
    }

    public static float GetInterval(int key)
    {
        return csv[key].interval;
    }

    public static int GetCargoDamage(int key)
    {
        return csv[key].cargoDamage;
    }

    public static float GetSize(int key)
    {
        return csv[key].size;
    }

    public static float GetWarn(int key)
    {
        return csv[key].warn;
    }

    public static float GetStopY(int key)
    {
        return csv[key].stopY;
    }

    public static Color GetColor(int key)
    {
        return csv[key].color;
    }
}
