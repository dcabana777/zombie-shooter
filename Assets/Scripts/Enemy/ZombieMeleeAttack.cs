using System.Collections;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Gives a zombie a timed melee attack against the object tagged Player.
/// The attack works without an animation model. Add an animation later by
/// replacing the Debug.Log calls with animation triggers.
/// </summary>
public class ZombieMeleeAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float windUpTime = 0.75f;
    [SerializeField] private float attackCooldown = 1.5f;

    [Header("Target")]
    [SerializeField] private Transform target;

    private NavMeshAgent agent;
    private bool isAttacking;
    private float cooldownTimer;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }
    }

    private void Update()
    {
        if (target == null || isAttacking)
        {
            return;
        }

        cooldownTimer -= Time.deltaTime;

        float distanceToTarget = Vector3.Distance(transform.position, target.position);
        if (distanceToTarget <= attackRange && cooldownTimer <= 0f)
        {
            StartCoroutine(PerformAttack());
        }
    }

    private IEnumerator PerformAttack()
    {
        isAttacking = true;

        if (agent != null)
        {
            agent.isStopped = true;
        }

        FaceTarget();
        Debug.Log($"{name} is winding up a melee attack.", this);

        yield return new WaitForSeconds(windUpTime);

        // Check again so the player can escape during the wind-up.
        if (target != null && Vector3.Distance(transform.position, target.position) <= attackRange)
        {
            Debug.Log($"{name} attacked the Player for {attackDamage} damage.", this);
            target.SendMessage("TakeDamage", attackDamage, SendMessageOptions.DontRequireReceiver);
        }

        cooldownTimer = attackCooldown;
        isAttacking = false;

        if (agent != null && agent.enabled)
        {
            agent.isStopped = false;
        }
    }

    private void FaceTarget()
    {
        if (target == null)
        {
            return;
        }

        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.forward = direction.normalized;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
