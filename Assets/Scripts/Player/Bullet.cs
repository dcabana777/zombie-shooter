using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 25f;
    [SerializeField] private float lifetime = 3f;

    [Header("Damage")]
    [SerializeField] private int damage = 25;

    [Header("Piercing")]
    [SerializeField] private bool isPiercing = false;
    [SerializeField] private int maxEnemiesHit = 3;

    private readonly HashSet<ZombieHealth> hitEnemies = new();
    private Rigidbody rb;
    private Collider bulletCollider;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        bulletCollider = GetComponent<Collider>();
    }

    private void Start()
    {
        rb.linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifetime);
    }

    public void SetDamage(int newDamage)
    {
        damage = Mathf.Max(0, newDamage);
    }

    public void SetPiercing(int totalEnemiesHit)
    {
        maxEnemiesHit = Mathf.Max(1, totalEnemiesHit);
        isPiercing = maxEnemiesHit > 1;

        if (bulletCollider != null)
            bulletCollider.isTrigger = isPiercing;
    }

    private void OnCollisionEnter(Collision collision)
    {
        HandleHit(collision.collider);
    }

    private void OnTriggerEnter(Collider other)
    {
        HandleHit(other);
    }

    private void HandleHit(Collider other)
    {
        if (other == null)
            return;

        ZombieHealth zombie = other.GetComponentInParent<ZombieHealth>();

        if (zombie != null)
        {
            if (!hitEnemies.Add(zombie))
                return;

            zombie.TakeDamage(damage);

            if (!isPiercing || hitEnemies.Count >= maxEnemiesHit)
                Destroy(gameObject);

            return;
        }

        if (!other.isTrigger)
        {
            GameAudioController.PlayBulletImpact();
            Destroy(gameObject);
        }
    }
}
