
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Connects the functional Enemy root to the
/// Animator and audio on its visual child.
/// </summary>
public class ZombieAnimatorBridge : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;

    // Audio integration
    [SerializeField] private ZombieAudio zombieAudio;

    private float nextFootstepTime;
    private float nextIdleTime;

    private static readonly int HasTargetHash =
        Animator.StringToHash("HasTarget");

    private static readonly int SpeedHash =
        Animator.StringToHash("Speed");

    private static readonly int AttackHash =
        Animator.StringToHash("Attack");

    private static readonly int DieHash =
        Animator.StringToHash("Die");

    private bool dead;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>(true);

        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (zombieAudio == null && animator != null)
            zombieAudio = animator.GetComponent<ZombieAudio>();

        if (zombieAudio == null)
            zombieAudio = GetComponentInChildren<ZombieAudio>(true);

        nextIdleTime = Time.time + Random.Range(2f, 5f);
    }

    private void Update()
    {
        if (animator == null || dead)
            return;

        bool hasTarget = agent != null &&
                         agent.enabled &&
                         agent.isOnNavMesh;

        float speed = hasTarget ?
            agent.velocity.magnitude : 0f;

        animator.SetBool(HasTargetHash, hasTarget);
        animator.SetFloat(SpeedHash, speed);

        // Automatic zombie audio
        if (zombieAudio == null)
            return;

        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Attack"))
            return;

        if (speed > 0.1f)
        {
            if (Time.time >= nextFootstepTime)
            {
                zombieAudio.PlayFootstep();

                // Never retrigger a multi-step running clip before it has finished.
                // Single-step clips are shorter than the normal movement cadence,
                // so they still use the usual 0.4 / 0.8 second pacing.
                nextFootstepTime = Time.time +
                    Mathf.Max(speed > 2f ? 0.4f : 0.8f, zombieAudio.CrowdFootstepDuration)
                    + Random.Range(0f, 0.12f);
            }
        }
        else
        {
            if (Time.time >= nextIdleTime)
            {
                zombieAudio.PlayIdle();

                nextIdleTime = Time.time +
                    Random.Range(4f, 8f);
            }
        }
    }

    public void TriggerAttack()
    {
        if (animator != null && !dead)
        {
            animator.SetTrigger(AttackHash);

            if (zombieAudio != null)
                zombieAudio.PlayAttack();
        }
    }

    public void TriggerDeath()
    {
        if (dead)
            return;

        dead = true;

        if (animator != null)
            animator.SetTrigger(DieHash);

        if (zombieAudio != null)
            zombieAudio.PlayDeath();
    }
}
