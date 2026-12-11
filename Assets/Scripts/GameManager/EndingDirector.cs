using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class EndingDirector : MonoBehaviour
{
    [SerializeField] ScreenFader fader;
    [SerializeField] GameObject endPanel;
    [SerializeField] GameObject mainMenuButton;
    [SerializeField] string menuSceneName = "Intro";
    [SerializeField] float fadeStep = 0.2f;      // slower than doors; tune in the Inspector
    [SerializeField] float holdBlack = 0.5f;     // pause on the dark screen before the panel appears

    bool leaving;

    public void ShowEnding() => StartCoroutine(EndSequence());

    IEnumerator EndSequence()
    {
        GameState.Current = GameState.Mode.Ending;

        yield return StartCoroutine(fader.FadeOut(fadeStep));
        yield return new WaitForSeconds(holdBlack);

        endPanel.SetActive(true);
        yield return StartCoroutine(fader.FadeIn(fadeStep));

        // Select the button only after the fades, so the A press that closed
        // the conversation can't also press "Main Menu"
        EventSystem.current.SetSelectedGameObject(mainMenuButton);
    }

    void Update()
    {
        // Safety net
        if (endPanel.activeSelf && !leaving && EventSystem.current.currentSelectedGameObject == null)
            EventSystem.current.SetSelectedGameObject(mainMenuButton);
    }

    public void GoToMainMenu()
    {
        if (leaving) return;     // ignore double presses
        leaving = true;
        StartCoroutine(LeaveSequence());
    }

    IEnumerator LeaveSequence()
    {
        yield return StartCoroutine(fader.FadeOut(fadeStep));
        SceneManager.LoadSceneAsync(menuSceneName);
    }
}