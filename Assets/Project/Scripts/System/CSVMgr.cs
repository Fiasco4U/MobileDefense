using UnityEngine;

public class CSVMgr : Singleton<CSVMgr>
{
    static readonly string[] CSVList = { "StringData", "ConstValue", "UnitData", "EnemyData", "WaveData", "UpgradeData" };

    public void LoadCSV()
    {
        for (int i = 0; i < CSVList.Length; i++)
        {
            TextAsset textAsset = Resources.Load<TextAsset>(string.Format("CSV/{0}", CSVList[i]));
            string[] lines = textAsset.text.Split(new char[] { '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);

            LoadCSV(CSVList[i], lines);
        }
    }

    void LoadCSV(string csvName, string[] lines)
    {
        switch (csvName)
        {
            case "StringData":
                StringData.Clear();

                for (int i = 1; i < lines.Length; i++)
                {
                    StringData.ADD(lines[i].Split(new char[] { ',' }, 2));
                }
                break;
            case "ConstValue":
                ConstValue.Clear();

                for (int i = 1; i < lines.Length; i++)
                {
                    ConstValue.ADD(lines[i].Split(','));
                }
                break;
            case "UnitData":
                UnitData.Clear();

                for (int i = 1; i < lines.Length; i++)
                {
                    UnitData.ADD(lines[i].Split(','));
                }
                break;
            case "EnemyData":
                EnemyData.Clear();

                for (int i = 1; i < lines.Length; i++)
                {
                    EnemyData.ADD(lines[i].Split(','));
                }
                break;
            case "WaveData":
                WaveData.Clear();

                for (int i = 1; i < lines.Length; i++)
                {
                    WaveData.ADD(lines[i].Split(','));
                }
                break;
            case "UpgradeData":
                UpgradeData.Clear();

                for (int i = 1; i < lines.Length; i++)
                {
                    UpgradeData.ADD(lines[i].Split(','));
                }

                UpgradeData.Reset();
                break;
        }
    }

    public string GetString(string key, params object[] parameters)
    {
        return string.Format(StringData.GetString(key), parameters);
    }
}
