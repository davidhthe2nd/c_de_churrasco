using UnityEngine;

public class AudioDirector : MonoBehaviour
{
    public static AudioDirector Instance;

    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource sfxSource;

    [Header("Music")]
    //main music
    [SerializeField] AudioClip exploringTrack;
    //music played with >= 4 darkness %% <7 darkness
    [SerializeField] AudioClip darkTrack;
    //dropped from the demo, maybe later
    //[SerializeField] AudioClip combatTrack;
    [SerializeField] int darkThreshold = 4;
    [SerializeField] int finalThreshold = 7;
    [SerializeField] PlayerHealth playerHealth;

    AudioClip overrideTrack;

    void Awake() => Instance = this;

    void Update() => PlayMusic(ChooseTrack());

    AudioClip ChooseTrack()
    {
        if (overrideTrack != null) return overrideTrack;
        //if (GameState.Current == GameState.Mode.Combat) return combatTrack;
        if (GameState.Current != GameState.Mode.Exploring) return musicSource.clip;
        //change of music with 4 darkness
        if (darkTrack != null && playerHealth.Darkness >= darkThreshold && playerHealth.Darkness < finalThreshold) return darkTrack;
        //back to normal track when finding the secret
        if (playerHealth.Darkness >= finalThreshold) return exploringTrack;
        return exploringTrack;
    }

    void PlayMusic(AudioClip clip)
    {
        if (clip == null || clip == musicSource.clip) return;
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