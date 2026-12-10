using System.Collections;
using UnityEngine;

public class IntroDirector : MonoBehaviour
{
    [SerializeField] CanvasGroup backdrop;
    [SerializeField] string conversationId = "intro_01";
    [SerializeField] float fadeDuration = 0.5f;
    [SerializeField] bool playIntro = true;

    void Start()
    {
        if (playIntro) StartCoroutine(PlayIntro());
        else backdrop.gameObject.SetActive(false);
    }

    IEnumerator PlayIntro()
    {
        // Cover the screen and freeze the player before the first frame is drawn
        backdrop.gameObject.SetActive(true);
        backdrop.alpha = 1f;
        GameState.Current = GameState.Mode.Dialogue;

        // Wait one frame so every other Start() has run first
        yield return null;

        // Start the conversation; the callback runs when DialogueBox.Close() is called
        bool finished = false;
        DialogueBox.Instance.StartConversation(conversationId, () => finished = true);
        yield return new WaitUntil(() => finished);

        // Close() set the state back to Exploring; keep the player still during the fade
        GameState.Current = GameState.Mode.Dialogue;
        yield return StartCoroutine(FadeBackdrop(1f, 0f));

        backdrop.gameObject.SetActive(false);
        GameState.Current = GameState.Mode.Exploring;
    }

    IEnumerator FadeBackdrop(float from, float to)
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            backdrop.alpha = Mathf.Lerp(from, to, t / fadeDuration);
            yield return null;
        }
        backdrop.alpha = to;
    }
}