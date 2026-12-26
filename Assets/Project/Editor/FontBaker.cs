using System.Collections.Generic;
using System.IO;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class FontBaker : IPreprocessBuildWithReport, IPostprocessBuildWithReport
{
    const string FontPath = "Assets/Project/Fonts/NotoSansKR SDF.asset";
    const string StringPath = "Assets/Resources/CSV/StringData.csv";
    const int DynamicAtlasSize = 1024;

    static readonly int[] AtlasSizes = { 256, 512, 1024, 2048 };

    public int callbackOrder
    {
        get
        {
            return 100;
        }
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        Bake();

        EditorApplication.delayCall += Restore;
    }

    public void OnPostprocessBuild(BuildReport report)
    {
        Restore();
    }

    [MenuItem("MobileDefense/Fonts/Bake Static")]
    public static void Bake()
    {
        TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        string characters = GetCharacters(File.ReadAllLines(StringPath));

        fontAsset.atlasPopulationMode = AtlasPopulationMode.Dynamic;
        fontAsset.isMultiAtlasTexturesEnabled = false;

        SetAtlasSize(fontAsset, AtlasSizes[AtlasSizes.Length - 1]);

        fontAsset.ClearFontAssetData(true);
        fontAsset.TryAddCharacters(characters, out string missing);

        for (int i = 0; i < missing.Length; i++)
        {
            characters = characters.Replace(missing[i].ToString(), "");
        }

        for (int i = 0; i < AtlasSizes.Length; i++)
        {
            SetAtlasSize(fontAsset, AtlasSizes[i]);

            fontAsset.ClearFontAssetData(true);

            if (fontAsset.TryAddCharacters(characters))
            {
                break;
            }
        }

        fontAsset.atlasPopulationMode = AtlasPopulationMode.Static;

        EditorUtility.SetDirty(fontAsset);
        AssetDatabase.SaveAssets();

        Debug.Log(string.Format("FONT_BAKE {0} characters, atlas {1}, missing {2}", characters.Length, fontAsset.atlasWidth, missing.Length));
    }

    [MenuItem("MobileDefense/Fonts/Restore Dynamic")]
    public static void Restore()
    {
        TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);

        if (fontAsset.atlasPopulationMode == AtlasPopulationMode.Dynamic)
        {
            return;
        }

        fontAsset.atlasPopulationMode = AtlasPopulationMode.Dynamic;
        fontAsset.isMultiAtlasTexturesEnabled = true;

        SetAtlasSize(fontAsset, DynamicAtlasSize);

        fontAsset.ClearFontAssetData(true);

        EditorUtility.SetDirty(fontAsset);
        AssetDatabase.SaveAssets();
    }

    static string GetCharacters(string[] lines)
    {
        HashSet<char> characters = new HashSet<char>();

        for (char c = ' '; c <= '~'; c++)
        {
            characters.Add(c);
        }

        for (int i = 1; i < lines.Length; i++)
        {
            string[] fields = lines[i].Split(new char[] { ',' }, 2);

            if (fields.Length < 2)
            {
                continue;
            }

            foreach (char c in fields[1].Replace("\\n", ""))
            {
                characters.Add(c);
            }
        }

        StringBuilder result = new StringBuilder();

        foreach (char c in characters)
        {
            result.Append(c);
        }

        return result.ToString();
    }

    static void SetAtlasSize(TMP_FontAsset fontAsset, int size)
    {
        SerializedObject so = new SerializedObject(fontAsset);

        so.FindProperty("m_AtlasWidth").intValue = size;
        so.FindProperty("m_AtlasHeight").intValue = size;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
