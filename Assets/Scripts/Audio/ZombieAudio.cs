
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

    public void PlayFootstep() => PlaySound(footstepSound);

    // Convenient for Unity Inspector testing.
    [ContextMenu("Test Attack Sound")]
    private void TestAttackSound() => PlayAttack();

    [ContextMenu("Test Death Sound")]
    private void TestDeathSound() => PlayDeath();
}
