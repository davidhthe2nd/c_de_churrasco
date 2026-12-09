using System.Collections;
using UnityEngine;

public class ScreenFader : MonoBehaviour
{
    [SerializeField] CanvasGroup group;
    [SerializeField] float stepTime = 0.06f;

    public IEnumerator FadeOut()
    {
        for (int i = 1; i <= 4; i++) { group.alpha = i / 4f; yield return new WaitForSeconds(stepTime); }
    }

    public IEnumerator FadeIn()
    {
        for (int i = 3; i >= 0; i--) { group.alpha = i / 4f; yield return new WaitForSeconds(stepTime); }
    }
}