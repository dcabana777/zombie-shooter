using UnityEngine;
using UnityEngine.Audio;

public enum AudioSceneMode
{
    MainMenu,
    Gameplay
}

/// <summary>
/// Scene-level hub for shared non-zombie sounds.
/// Weapon-specific clips may be supplied by WeaponData; when none are assigned,
/// the generic weapon clips here are used as fallbacks.
/// </summary>
public class GameAudioController : MonoBehaviour
{
    public static GameAudioController Instance { get; private set; }

    [Header("Scene")]
    [SerializeField] private AudioSceneMode sceneMode = AudioSceneMode.Gameplay;

    [Header("Sources (created automatically if left empty)")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource ambienceSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Optional Mixer Routing")]
    [SerializeField] private AudioMixerGroup musicMixerGroup;
    [SerializeField] private AudioMixerGroup environmentMixerGroup;
    [SerializeField] private AudioMixerGroup sfxMixerGroup;

    [Header("Music / Ambience")]
    [SerializeField] private AudioClip mainMenuMusic;
    [SerializeField] private AudioClip survivalMusic;
    [SerializeField] private AudioClip bossMusic;
    [SerializeField] private AudioClip industrialAmbience;

    [Header("Generic Weapon Fallbacks")]
    [SerializeField] private AudioClip gunFire;
    [SerializeField] private AudioClip gunReload;
    [SerializeField] private AudioClip gunEmptyClick;
    [SerializeField] private AudioClip bulletImpact;

    [Header("Player")]
    [SerializeField] private AudioClip playerHurt;
    [SerializeField] private AudioClip[] playerHurtVariations;
    [SerializeField] private AudioClip playerDeath;
    [SerializeField] private AudioClip ammoPickup;
    [SerializeField] private AudioClip[] ammoPickupVariations;

    [Header("UI / Progression")]
    [SerializeField] private AudioClip levelUp;
    [SerializeField] private AudioClip upgradeSelect;
    [SerializeField] private AudioClip buttonClick;
    [SerializeField] private AudioClip[] buttonClickVariations;
    [SerializeField] private AudioClip gameOver;

    private void Awake()
    {
        Instance = this;

        musicSource = EnsureSource(musicSource, "Music AudioSource", musicMixerGroup);
        ambienceSource = EnsureSource(ambienceSource, "Ambience AudioSource", environmentMixerGroup);
        sfxSource = EnsureSource(sfxSource, "SFX AudioSource", sfxMixerGroup);

        musicSource.loop = true;
        ambienceSource.loop = true;
        sfxSource.loop = false;
    }

    private void Start()
    {
        if (sceneMode == AudioSceneMode.MainMenu)
        {
            PlayLoop(musicSource, mainMenuMusic);
        }
        else
        {
            PlayLoop(musicSource, survivalMusic);
            PlayLoop(ambienceSource, industrialAmbience);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private AudioSource EnsureSource(AudioSource source, string sourceName, AudioMixerGroup mixerGroup)
    {
        if (source == null)
        {
            GameObject child = new GameObject(sourceName);
            child.transform.SetParent(transform, false);
            source = child.AddComponent<AudioSource>();
        }

        source.playOnAwake = false;
        source.spatialBlend = 0f;
        if (mixerGroup != null)
            source.outputAudioMixerGroup = mixerGroup;

        return source;
    }

    private static void PlayLoop(AudioSource source, AudioClip clip)
    {
        if (source == null || clip == null)
            return;

        source.clip = clip;
        source.loop = true;
        source.Play();
    }

    private void PlayOneShot(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
            sfxSource.PlayOneShot(clip);
    }

    private void PlayRandomOneShot(AudioClip primary, AudioClip[] variations)
    {
        AudioClip clip = ChooseRandomClip(primary, variations);
        if (clip != null)
            PlayOneShot(clip);
    }

    private static AudioClip ChooseRandomClip(AudioClip primary, AudioClip[] variations)
    {
        int validCount = primary != null ? 1 : 0;
        if (variations != null)
        {
            for (int i = 0; i < variations.Length; i++)
            {
                if (variations[i] != null)
                    validCount++;
            }
        }

        if (validCount == 0)
            return null;

        int choice = Random.Range(0, validCount);
        if (primary != null)
        {
            if (choice == 0)
                return primary;
            choice--;
        }

        for (int i = 0; variations != null && i < variations.Length; i++)
        {
            if (variations[i] == null)
                continue;

            if (choice == 0)
                return variations[i];

            choice--;
        }

        return primary;
    }

    private static AudioClip ChooseRandomClip(AudioClip[] preferred, AudioClip fallback)
    {
        int validCount = 0;
        if (preferred != null)
        {
            for (int i = 0; i < preferred.Length; i++)
            {
                if (preferred[i] != null)
                    validCount++;
            }
        }

        if (validCount == 0)
            return fallback;

        int choice = Random.Range(0, validCount);
        for (int i = 0; i < preferred.Length; i++)
        {
            if (preferred[i] == null)
                continue;

            if (choice == 0)
                return preferred[i];

            choice--;
        }

        return fallback;
    }

    private void PlayWeaponClip(AudioClip[] preferred, AudioClip fallback)
    {
        PlayOneShot(ChooseRandomClip(preferred, fallback));
    }

    public static void PlayWeaponFire(AudioClip[] preferred = null)
    {
        if (Instance != null)
            Instance.PlayWeaponClip(preferred, Instance.gunFire);
    }

    public static void PlayWeaponReload(AudioClip[] preferred = null)
    {
        if (Instance != null)
            Instance.PlayWeaponClip(preferred, Instance.gunReload);
    }

    public static void PlayEmptyClick(AudioClip[] preferred = null)
    {
        if (Instance != null)
            Instance.PlayWeaponClip(preferred, Instance.gunEmptyClick);
    }

    public static void PlayBulletImpact() => Instance?.PlayOneShot(Instance.bulletImpact);

    public static void PlayPlayerHurt()
    {
        Instance?.PlayRandomOneShot(Instance.playerHurt, Instance.playerHurtVariations);
    }

    public static void PlayPlayerDeath() => Instance?.PlayOneShot(Instance.playerDeath);

    public static void PlayAmmoPickup()
    {
        Instance?.PlayRandomOneShot(Instance.ammoPickup, Instance.ammoPickupVariations);
    }

    public static void PlayLevelUp() => Instance?.PlayOneShot(Instance.levelUp);
    public static void PlayUpgradeSelect() => Instance?.PlayOneShot(Instance.upgradeSelect);

    public static void PlayButtonClick()
    {
        Instance?.PlayRandomOneShot(Instance.buttonClick, Instance.buttonClickVariations);
    }

    public static void PlayGameOver() => Instance?.PlayOneShot(Instance.gameOver);

    public static void PlayBossMusic()
    {
        if (Instance == null || Instance.bossMusic == null)
            return;

        PlayLoop(Instance.musicSource, Instance.bossMusic);
    }
}
