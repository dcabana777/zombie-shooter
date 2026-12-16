
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ZombieAudio : MonoBehaviour
{
    [Header("Zombie Sound Effects")]
    [SerializeField] private AudioClip idleSound;
    [SerializeField] private AudioClip attackSound;
    [SerializeField] private AudioClip hurtSound;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip footstepSound;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void PlayIdle() => PlaySound(idleSound);

    public void PlayAttack() => PlaySound(attackSound);

    public void PlayHurt() => PlaySound(hurtSound);

    public void PlayDeath() => PlaySound(deathSound);

    [SerializeField] private bool limitCrowdFootsteps = false;
    public bool UsesCrowdFootstepBudget => limitCrowdFootsteps;

    private double nextOwnFootstepTime;

    public float CrowdFootstepDuration =>
        footstepSound == null ? 0f : footstepSound.length /
        Mathf.Max(0.1f, Mathf.Abs(audioSource != null ? audioSource.pitch : 1f));

    private const int MaxFootsteps = 3;
    private const float FootstepVolume = 0.80f;
    private const float FootstepDistance = 25f;
    private const float FootstepDelay = 0.10f;

    private static readonly System.Collections.Generic.List<double>
        activeFootsteps = new System.Collections.Generic.List<double>();

    private static double nextCrowdFootstepTime;
    private static AudioListener footstepListener;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetFootstepBudget()
    {
        activeFootsteps.Clear();
        nextCrowdFootstepTime = 0;
        footstepListener = null;
    }

    public void PlayFootstep()
    {
        if (!limitCrowdFootsteps)
        {
            PlaySound(footstepSound);
            return;
        }

        if (footstepSound == null || audioSource == null ||
            !audioSource.isActiveAndEnabled)
            return;

        if (footstepListener == null)
            footstepListener = FindAnyObjectByType<AudioListener>();

        if (footstepListener != null &&
            Vector3.Distance(transform.position,
                footstepListener.transform.position) > FootstepDistance)
            return;

        double now = AudioSettings.dspTime;

        for (int i = activeFootsteps.Count - 1; i >= 0; i--)
        {
            if (activeFootsteps[i] <= now)
                activeFootsteps.RemoveAt(i);
        }

        if (activeFootsteps.Count >= MaxFootsteps ||
            now < nextCrowdFootstepTime)
            return;

        if (now < nextOwnFootstepTime) return;
        audioSource.PlayOneShot(footstepSound, FootstepVolume);
        nextOwnFootstepTime = now + CrowdFootstepDuration;

        activeFootsteps.Add(now + footstepSound.length /
            Mathf.Max(0.1f, Mathf.Abs(audioSource.pitch)));

        nextCrowdFootstepTime = now + FootstepDelay;
    }

    // Convenient for Unity Inspector testing.
    [ContextMenu("Test Attack Sound")]
    private void TestAttackSound() => PlayAttack();

    [ContextMenu("Test Death Sound")]
    private void TestDeathSound() => PlayDeath();
}
