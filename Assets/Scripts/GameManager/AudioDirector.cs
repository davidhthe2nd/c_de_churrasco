using UnityEngine;

public class AudioDirector : MonoBehaviour
{
    public static AudioDirector Instance;

    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource sfxSource;

    [Header("Music")]
    [SerializeField] AudioClip exploringTrack;
    [SerializeField] AudioClip darkTrack;          // can stay empty if you don't make one
    [SerializeField] AudioClip combatTrack;
    [SerializeField] int darkThreshold = 4;
    [SerializeField] int finalThreshold = 7;
    [SerializeField] PlayerHealth playerHealth;

    AudioClip overrideTrack;

    void Awake() => Instance = this;

    void Update() => PlayMusic(ChooseTrack());

    AudioClip ChooseTrack()
    {
        if (overrideTrack != null) return overrideTrack;
        if (GameState.Current == GameState.Mode.Combat) return combatTrack;
        if (GameState.Current != GameState.Mode.Exploring) return musicSource.clip; // keep current
        if (darkTrack != null && playerHealth.Darkness >= darkThreshold && playerHealth.Darkness < finalThreshold) return darkTrack; // ← your darkness value
        if (playerHealth.Darkness >= finalThreshold) return exploringTrack; // ← your darkness value
        return exploringTrack;
    }

    void PlayMusic(AudioClip clip)
    {
        if (clip == null || clip == musicSource.clip) return;  // already playing it
        musicSource.clip = clip;
        musicSource.Play();
    }

    // For one-off music (intro, boss, secret). Pass null to go back to the normal rules.
    public void SetOverride(AudioClip clip) => overrideTrack = clip;

    public void PlaySfx(AudioClip clip)
    {
        if (clip != null) sfxSource.PlayOneShot(clip);
    }
}