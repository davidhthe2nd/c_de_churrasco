using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] string key;

    TMP_Text label;

    void Awake()
    {
        label = GetComponent<TMP_Text>();
    }

    void Start()
    {
        if (TextDatabase.Instance == null)
        {
            Debug.LogError("LocalizedText: no TextDatabase in this scene", this);
            return;
        }

        Refresh();
        TextDatabase.Instance.LanguageChanged += Refresh;
    }

    void OnDestroy()
    {
        if (TextDatabase.Instance != null)
            TextDatabase.Instance.LanguageChanged -= Refresh;
    }

    void Refresh()
    {
        label.text = TextDatabase.Instance.GetUI(key);
    }
}