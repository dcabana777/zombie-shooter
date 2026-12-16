using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ZombieAudio : MonoBehaviour
{
    [Header("Primary Zombie Sound Effects")]
    [SerializeField] private AudioClip idleSound;
    [SerializeField] private AudioClip attackSound;
    [SerializeField] private AudioClip hurtSound;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip footstepSound;

    [Header("Optional Variations")]
    [Tooltip("Randomly chosen together with Idle Sound.")]
    [SerializeField] private AudioClip[] idleVariations;
    [Tooltip("Randomly chosen together with Attack Sound.")]
    [SerializeField] private AudioClip[] attackVariations;
    [Tooltip("Randomly chosen together with Hurt Sound.")]
    [SerializeField] private AudioClip[] hurtVariations;
    [Tooltip("Randomly chosen together with Death Sound.")]
    [SerializeField] private AudioClip[] deathVariations;
    [Tooltip("Randomly chosen together with Footstep Sound.")]
    [SerializeField] private AudioClip[] footstepVariations;

    [Header("Crowd Footstep Limiting")]
    [SerializeField] private bool limitCrowdFootsteps = false;

    private AudioSource audioSource;
    private double nextOwnFootstepTime;

    public bool UsesCrowdFootstepBudget => limitCrowdFootsteps;

    // Longest possible footstep clip. The bridge uses this so multi-step running
    // clips are not retriggered before they finish.
    public float CrowdFootstepDuration => GetLongestClipDuration(footstepSound, footstepVariations);

    private const int MaxFootsteps = 3;
    private const float FootstepVolume = 0.80f;
    private const float FootstepDistance = 25f;
    private const float FootstepDelay = 0.10f;

    private static readonly System.Collections.Generic.List<double>
        activeFootsteps = new System.Collections.Generic.List<double>();

    private static double nextCrowdFootstepTime;
    private static AudioListener footstepListener;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetFootstepBudget()
    {
        activeFootsteps.Clear();
        nextCrowdFootstepTime = 0;
        footstepListener = null;
    }

    private AudioClip ChooseRandomClip(AudioClip primary, AudioClip[] variations)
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

    private float GetLongestClipDuration(AudioClip primary, AudioClip[] variations)
    {
        float longest = primary != null ? primary.length : 0f;

        if (variations != null)
        {
            for (int i = 0; i < variations.Length; i++)
            {
                if (variations[i] != null)
                    longest = Mathf.Max(longest, variations[i].length);
            }
        }

        float pitch = audioSource != null ? Mathf.Max(0.1f, Mathf.Abs(audioSource.pitch)) : 1f;
        return longest / pitch;
    }

    private void PlaySound(AudioClip primary, AudioClip[] variations)
    {
        AudioClip clip = ChooseRandomClip(primary, variations);
        if (clip != null && audioSource != null)
            audioSource.PlayOneShot(clip);
    }

    public void PlayIdle() => PlaySound(idleSound, idleVariations);
    public void PlayAttack() => PlaySound(attackSound, attackVariations);
    public void PlayHurt() => PlaySound(hurtSound, hurtVariations);
    public void PlayDeath() => PlaySound(deathSound, deathVariations);

    public void PlayFootstep()
    {
        AudioClip clip = ChooseRandomClip(footstepSound, footstepVariations);
        if (clip == null || audioSource == null || !audioSource.isActiveAndEnabled)
            return;

        double now = AudioSettings.dspTime;

        // Prevent the same zombie from starting another footstep/run clip before
        // the current one has had time to finish, regardless of crowd limiting.
        if (now < nextOwnFootstepTime)
            return;

        if (limitCrowdFootsteps)
        {
            if (footstepListener == null)
                footstepListener = FindAnyObjectByType<AudioListener>();

            if (footstepListener != null &&
                Vector3.Distance(transform.position, footstepListener.transform.position) > FootstepDistance)
                return;

            for (int i = activeFootsteps.Count - 1; i >= 0; i--)
            {
                if (activeFootsteps[i] <= now)
                    activeFootsteps.RemoveAt(i);
            }

            if (activeFootsteps.Count >= MaxFootsteps || now < nextCrowdFootstepTime)
                return;
        }

        audioSource.PlayOneShot(clip, FootstepVolume);

        double duration = clip.length / Mathf.Max(0.1f, Mathf.Abs(audioSource.pitch));
        nextOwnFootstepTime = now + duration;

        if (limitCrowdFootsteps)
        {
            activeFootsteps.Add(now + duration);
            nextCrowdFootstepTime = now + FootstepDelay;
        }
    }

    [ContextMenu("Test Idle Sound")]
    private void TestIdleSound() => PlayIdle();

    [ContextMenu("Test Attack Sound")]
    private void TestAttackSound() => PlayAttack();

    [ContextMenu("Test Hurt Sound")]
    private void TestHurtSound() => PlayHurt();

    [ContextMenu("Test Death Sound")]
    private void TestDeathSound() => PlayDeath();

    [ContextMenu("Test Footstep Sound")]
    private void TestFootstepSound() => PlayFootstep();
}
