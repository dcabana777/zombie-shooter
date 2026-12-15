using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Connects the functional Enemy root to the Animator on its visual child.
/// </summary>
public class ZombieAnimatorBridge : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;

    private static readonly int HasTargetHash = Animator.StringToHash("HasTarget");
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int DieHash = Animator.StringToHash("Die");

    private bool dead;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>(true);

        if (agent == null)
            agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (animator == null || dead)
            return;

        bool hasTarget = agent != null && agent.enabled && agent.isOnNavMesh;
        float speed = hasTarget ? agent.velocity.magnitude : 0f;

        animator.SetBool(HasTargetHash, hasTarget);
        animator.SetFloat(SpeedHash, speed);
    }

    public void TriggerAttack()
    {
        if (animator != null && !dead)
            animator.SetTrigger(AttackHash);
    }

    public void TriggerDeath()
    {
        if (dead)
            return;

        dead = true;

        if (animator != null)
            animator.SetTrigger(DieHash);
    }
}
