using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class TitleController : MonoBehaviour
{
    [SerializeField] GameObject logoPanel;
    [SerializeField] GameObject menuPanel;
    [SerializeField] GameObject startButton;
    [SerializeField] GameObject exitButton;
    float logoDuration = 2f;
    string gameSceneName = "Main";

    [SerializeField] AudioSource sfxSource;
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioClip logoSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logoPanel.SetActive(false);
        menuPanel.SetActive(false);
        StartCoroutine(LogoScreen());
    }

    void ShowMenu() {
        logoPanel.SetActive(false);
        menuPanel.SetActive(true);
        musicSource.Play();
        EventSystem.current.SetSelectedGameObject(startButton);
    }

    public void StartGame() {
        Debug.Log("Start pressed");
        SceneManager.LoadSceneAsync(gameSceneName);
    }

    public void ExitGame() { 
        Application.Quit();
    }

    IEnumerator LogoScreen() {
        logoPanel.SetActive(true);
        yield return new WaitForSeconds(0.1f);
        sfxSource.PlayOneShot(logoSound);
        yield return new WaitForSeconds(logoDuration);
        ShowMenu();
    }
}
