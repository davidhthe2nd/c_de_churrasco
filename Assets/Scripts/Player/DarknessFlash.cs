using System.Collections;
using UnityEngine;

public class DarknessFlash : MonoBehaviour
{
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] CanvasGroup overlay;

    // Each value is shown for one step. Edit the list in the Inspector to try other patterns.
    [SerializeField] float[] steps = { 1f, 0f, 1f, 0f, 0.66f, 0.33f, 0f };
    [SerializeField] float stepTime = 0.07f;

    [Header("Optional shake")]
    [SerializeField] RectTransform screen;      // the Screen RawImage on FrameCanvas
    [SerializeField] float shakePixels = 4f;    // 1 Game Boy pixel at your current scale; adjust

    Coroutine running;
    Vector2 screenHome;

    void Awake()
    {
        if (screen != null) screenHome = screen.anchoredPosition;
    }

    void OnEnable() => playerHealth.DarknessIncreased += Play;
    void OnDisable() => playerHealth.DarknessIncreased -= Play;

    void Play()
    {
        if (running != null) StopCoroutine(running);   // restart if triggered twice in a row
        running = StartCoroutine(Flash());
    }

    IEnumerator Flash()
    {
        foreach (float a in steps)
        {
            overlay.alpha = a;
            if (screen != null)
                screen.anchoredPosition = screenHome + new Vector2(
                    Random.Range(-1, 2) * shakePixels,
                    Random.Range(-1, 2) * shakePixels);
            yield return new WaitForSeconds(stepTime);
        }
        overlay.alpha = 0f;
        if (screen != null) screen.anchoredPosition = screenHome;
        running = null;
    }
}