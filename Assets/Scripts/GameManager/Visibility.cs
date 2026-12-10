using UnityEngine;

public class Visibility : MonoBehaviour
{
    [SerializeField] int minDarkness = 3;       // visible from this much darkness...
    [SerializeField] int maxDarkness = 99;      // ...up to this much (lower it for things only the sane see)
    [SerializeField] bool stayOnceShown = false;

    Renderer[] renderers;
    Collider2D[] colliders;
    PlayerHealth health;
    bool shownBefore;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        colliders = GetComponentsInChildren<Collider2D>(true);
        health = FindFirstObjectByType<PlayerHealth>();
    }

    void OnEnable() => health.Changed += Refresh;
    void OnDisable() => health.Changed -= Refresh;
    void Start() => Refresh();

    void Refresh()
    {
        bool visible = health.Darkness >= minDarkness && health.Darkness <= maxDarkness;
        if (stayOnceShown && shownBefore) visible = true;
        if (visible) shownBefore = true;

        foreach (var r in renderers) r.enabled = visible;
        foreach (var c in colliders) c.enabled = visible;
    }
}
