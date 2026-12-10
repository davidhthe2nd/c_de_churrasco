using UnityEngine;
using UnityEngine.UI;

public class CharacterHUD : MonoBehaviour
{
    [SerializeField] Image[] heartIcons;
    [SerializeField] Image[] darknessIcons;

    [SerializeField] Color fullColor = new Color32(0x0F, 0x38, 0x0F, 255);  // darkest green
    [SerializeField] Color emptyColor = new Color32(0x8B, 0xAC, 0x0F, 255);  // light green, barely visible

    PlayerHealth health;

    void Awake() => health = FindFirstObjectByType<PlayerHealth>();
    void OnEnable() => health.Changed += Refresh;    // subscribe
    void OnDisable() => health.Changed -= Refresh;   // always unsubscribe
    void Start() => Refresh();

    void Refresh()
    {
        for (int i = 0; i < heartIcons.Length; i++)
            heartIcons[i].color = i < health.Hearts ? fullColor : emptyColor;

        for (int i = 0; i < darknessIcons.Length; i++)
            darknessIcons[i].color = i < health.Darkness ? fullColor : emptyColor;
    }
}