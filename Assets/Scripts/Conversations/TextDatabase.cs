using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class TextDatabase : MonoBehaviour
{
    [SerializeField] TextAsset conversationsTxt;
    [SerializeField] TextAsset uiTxt;
    [SerializeField] string language = "gl";
    Dictionary<string, List<DialogueLine>> conversations = new();
    Dictionary<string, string> uiTexts = new();

    //handling languages
    public static TextDatabase Instance { get; private set; }
    static readonly string[] Languages = { "gl", "es", "en", "fr" };
    public event System.Action LanguageChanged;
    const string LanguageKey = "language";

    void Awake()
    {
        Instance = this;
        language = PlayerPrefs.GetString("language", "gl");
        LoadConversations();
        LoadUi();
        foreach (var line in GetConversation("scene_01"))
            Debug.Log($"{GetUI("char_" + line.speakerId)}: {line.text}");
    }

    private void LoadConversations()
    {
        string[] rows = conversationsTxt.text.Split('\n');
        string[] header = rows[0].TrimEnd('\r').Split('\t');
        int langCol = System.Array.IndexOf(header, language);
        int glCol = System.Array.IndexOf(header, "gl");

        for (int i = 1; i < rows.Length; i++)
        {
            string row = rows[i].TrimEnd('\r');
            if (string.IsNullOrWhiteSpace(row)) continue;
            string[] cols = row.Split('\t');
            string chosenText = cols[glCol];
            if (langCol >= 0 && langCol < cols.Length && cols[langCol] != "")
                chosenText = cols[langCol];
            string id = cols[0];
            int cut = id.LastIndexOf('_');
            if (cut < 0) { Debug.LogWarning($"Bad id: {id}"); continue; }
            string convId = id.Substring(0, cut);
            if (!conversations.TryGetValue(convId, out var list))
            {
                list = new List<DialogueLine>();
                conversations[convId] = list;
            }
            list.Add(new DialogueLine { speakerId = cols[1], text = chosenText });
        }
    }

    private void LoadUi()
    {
        string[] rows = uiTxt.text.Split('\n');
        string[] header = rows[0].TrimEnd('\r').Split('\t');
        int langCol = System.Array.IndexOf(header, language);
        int glCol = System.Array.IndexOf(header, "gl");

        for (int i = 1; i < rows.Length; i++)
        {
            string row = rows[i].TrimEnd('\r');
            if (string.IsNullOrWhiteSpace(row)) continue;
            string[] cols = row.Split('\t');
            string chosenText = cols[glCol];
            if (langCol >= 0 && langCol < cols.Length && cols[langCol] != "")
                chosenText = cols[langCol];
            uiTexts[cols[0]] = chosenText;
        }
    }

    //method to find a specific line in conversations
    public List<DialogueLine> GetConversation(string id)
    {
        if (conversations.TryGetValue(id, out var lines)) return lines;
        Debug.LogWarning($"Conversation not found: {id}");
        return null;
    }

    //method to find string keys
    public string GetUI(string key)
    {
        if (uiTexts.TryGetValue(key, out var text)) return text;
        //to help detect missing keys in case it's needed
        return key;
    }

    public void SetLanguage(string code)
    {
        if (System.Array.IndexOf(Languages, code) < 0)
        {
            Debug.LogWarning($"Unknown language: {code}");
            return;
        }

        language = code;
        PlayerPrefs.SetString(LanguageKey, code);
        PlayerPrefs.Save();

        conversations.Clear();
        uiTexts.Clear();
        LoadConversations();
        LoadUi();

        LanguageChanged?.Invoke();
    }

    public void CycleLanguage()
    {
        Debug.Log($"Cycle called on {name}, same as Instance: {this == Instance}", this);
        int current = System.Array.IndexOf(Languages, language);
        int next = (current + 1) % Languages.Length;
        SetLanguage(Languages[next]);
    }

}
