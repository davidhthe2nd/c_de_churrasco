using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    [SerializeField] InputActionReference startAction;
    [SerializeField] AudioSource sfxSource;
    [SerializeField] AudioClip pauseSound;
    [SerializeField] AudioClip resumeSound;

    void Update()
    {
        if (startAction.action.WasPressedThisFrame())
            SetPaused(!IsPaused);
    }

    void SetPaused(bool paused)
    {
        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        EventSystem.current.sendNavigationEvents = !paused; 
        sfxSource.PlayOneShot(paused ? pauseSound : resumeSound);
    }

    void OnDestroy()
    {
        // timeScale persists across scene loads, so never leave the game frozen
        IsPaused = false;
        Time.timeScale = 1f;
    }
}