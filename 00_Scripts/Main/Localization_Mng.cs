using System.Collections.Generic;
using UnityEngine;

public enum TableType
{
    Dialogue,
    Speaker,
    Choice,
    Ending,
    UI
}
public enum LanguageType
{
    kr,
    en
}
public class Localization_Mng : MonoBehaviour
{
    public static Localization_Mng Instance;

    private Dictionary<string, Dictionary<string, string>> Dialogue = new Dictionary<string, Dictionary<string, string>>();
    private Dictionary<string, Dictionary<string, string>> Speaker = new Dictionary<string, Dictionary<string, string>>();
    private Dictionary<string, Dictionary<string, string>> Choice = new Dictionary<string, Dictionary<string, string>>();
    private Dictionary<string, Dictionary<string, string>> Ending = new Dictionary<string, Dictionary<string, string>>();
    private Dictionary<string, Dictionary<string, string>> UI = new Dictionary<string, Dictionary<string, string>>();

    public LanguageType CurrentLanguage;

    public System.Action OnLanguageChanged;

    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(this.gameObject);
        
        LoadCSV(TableType.Dialogue);
        LoadCSV(TableType.Speaker);
        LoadCSV(TableType.Choice);
        LoadCSV(TableType.Ending);
        LoadCSV(TableType.UI);
    }
    public void SetLanguage(LanguageType lang)
    {
        if (CurrentLanguage == lang) return;

        CurrentLanguage = lang;
        OnLanguageChanged?.Invoke();
    }
    private void LoadCSV(TableType temp)
    {
        Dictionary<string, Dictionary<string, string>> table = null;

        switch(temp)
        {
            case TableType.Dialogue: table = Dialogue; break;
            case TableType.Speaker: table = Speaker; break;
            case TableType.Choice:  table = Choice; break;
            case TableType.Ending: table = Ending; break;
            case TableType.UI: table = UI; break;
        }

        table.Clear();
        var data = CSVReader.Read($"CSV/{temp}");

        foreach (var row in data)
        {
            string key = row["Key"].ToString();
            if (!table.ContainsKey(key))
                table[key] = new Dictionary<string, string>();

            foreach(var col in row)
            {
                table[key][col.Key] = col.Value.ToString();
            }
        }
    }

    public string Get(TableType type,string key)
    {
        Dictionary<string, Dictionary<string, string>> table = null;
        switch (type)
        {
            case TableType.Dialogue: table = Dialogue; break;
            case TableType.Speaker: table = Speaker; break;
            case TableType.Choice: table = Choice; break;
            case TableType.Ending: table = Ending; break;
            case TableType.UI: table = UI; break;
        }
        if (!table.ContainsKey(key))
        {
            Debug.LogWarning("Ű�� �����ֽ��ϴ�.");
            return "MISSING KEY";
        }

        string langKey = CurrentLanguage.ToString();

        if (!table[key].ContainsKey(langKey))
        {
            Debug.LogWarning("�ش��ϴ� Ű�� ���� �������� �ʽ��ϴ�.");
            return "NONE LANG";
        }

        return table[key][langKey];
    }

    public string ReverseGet(TableType type, string key)
    {
        Dictionary<string, Dictionary<string, string>> table = null;
        switch (type)
        {
            case TableType.Dialogue: table = Dialogue; break;
            case TableType.Speaker: table = Speaker; break;
            case TableType.Choice: table = Choice; break;
            case TableType.Ending: table = Ending; break;
            case TableType.UI: table = UI; break;
        }
        if (!table.ContainsKey(key))
        {
            Debug.LogWarning("Ű�� �����ֽ��ϴ�.");
            return "MISSING KEY";
        }

        string langKey = CurrentLanguage == LanguageType.kr ? "en" : "kr";

        if (!table[key].ContainsKey(langKey))
        {
            Debug.LogWarning("�ش��ϴ� Ű�� ���� �������� �ʽ��ϴ�.");
            return "NONE LANG";
        }

        return table[key][langKey];
    }

}
