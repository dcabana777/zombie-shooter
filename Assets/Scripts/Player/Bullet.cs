
using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 25f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private int damage = 25;

    // piercing settings
    [SerializeField] private bool isPiercing = false;   // determines if bullet can pierce enemy
    [SerializeField] private int maxEnemiesHit = 3; // max number of enemies pierced

    private HashSet<ZombieHealth> hitEnemies = new HashSet<ZombieHealth>(); // hashset tracks unique enemies hit

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    private void Start()
    {
        // moves bullet forwards
        rb.linearVelocity = transform.forward * speed;

        // destroy bullet when done
        Destroy(gameObject, lifetime);
    }

    public void SetDamage(int newDamage)
    {
        damage = Mathf.Max(0, newDamage);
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
            // count each zombie only once per bullet
            if (!hitEnemies.Add(zombie))
                return;

            zombie.TakeDamage(damage);

            if (!isPiercing || hitEnemies.Count >= maxEnemiesHit)
            {
                Destroy(gameObject);
            }

            return;
        }

        // piercing bullets use trigger, so ignore unrelated trigger volumes
        // destroy when hitting walls or other solid objects
        if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}
