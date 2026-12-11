using System.Collections;
using UnityEngine;

public class ScreenFader : MonoBehaviour
{
    [SerializeField] CanvasGroup group;
    [SerializeField] float stepTime = 0.06f;

    public IEnumerator FadeOut(float step = -1f)
    {
        float s = step > 0 ? step : stepTime;
        for (int i = 1; i <= 4; i++) { group.alpha = i / 4f; yield return new WaitForSeconds(s); }
    }

    public IEnumerator FadeIn(float step = -1f)
    {
        float s = step > 0 ? step : stepTime;
        for (int i = 3; i >= 0; i--) { group.alpha = i / 4f; yield return new WaitForSeconds(s); }
    }
}