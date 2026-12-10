using System.Collections.Generic;
using UnityEngine;

public class BombShot : MonoBehaviour
{
    [Header("Bomb Settings")]
    [SerializeField] private float fuseTime = 3.0f;
    [SerializeField] private float explosionRadius = 5.0f;
    [SerializeField] private float explosionForce = 15.0f;
    [SerializeField] private float explosionDamage = 150f;

    private float timer;

    private bool exploded = false;

    public bool HasExploded => exploded;

    private bool fuseStarted = false;

    void Start()
    {
        timer = fuseTime;
    }

    void Update()
    {
        if (!fuseStarted)
            return;

        timer -= Time.deltaTime;

        if (timer <= 0.0f)
        {
            Explode();
        }
    }

    public void Explode()
    {
        if (exploded)
            return;

        exploded = true;

        Vector2 explosionPosition = transform.position;

        BreakableObject[] breakableObjects =
            FindObjectsByType<BreakableObject>();

        foreach (BreakableObject breakable in breakableObjects)
        {
            float distance = Vector2.Distance(
                explosionPosition,
                breakable.transform.position
            );

            if (distance <= explosionRadius)
            {
                breakable.Break();
            }
        }

        Collider2D[] objectsHit =
            Physics2D.OverlapCircleAll(
                explosionPosition,
                explosionRadius
            );

        HashSet<Rigidbody2D> pushedBodies =
            new HashSet<Rigidbody2D>();

        HashSet<DestructibleObject> damagedObjects =
            new HashSet<DestructibleObject>();

        foreach (Collider2D objectHit in objectsHit)
        {
            if (objectHit == null)
                continue;

            Target target = objectHit.GetComponentInParent<Target>();

            if (target != null)
            {
                target.Die();
                continue;
            }

            Rigidbody2D rb = objectHit.attachedRigidbody;

            Vector2 targetPosition = objectHit.ClosestPoint(
                explosionPosition
            );

            float distance = Vector2.Distance(
                explosionPosition,
                targetPosition
            );

            float strength = 1f - Mathf.Clamp01(
                distance / explosionRadius
            );

            DestructibleObject destructible =
                objectHit.GetComponent<DestructibleObject>();

            if (destructible == null)
            {
                destructible =
                    objectHit.GetComponentInParent<DestructibleObject>();
            }

            if (destructible != null &&
                damagedObjects.Add(destructible))
            {
                float damage = explosionDamage * strength;
                destructible.TakeDamage(damage);
            }

            if (rb == null ||
                rb.bodyType != RigidbodyType2D.Dynamic ||
                !pushedBodies.Add(rb))
            {
                continue;
            }

            Vector2 direction = rb.worldCenterOfMass -
                                explosionPosition;

            if (direction.sqrMagnitude < 0.001f)
            {
                direction = Vector2.up;
            }

            rb.AddForce(
                direction.normalized * explosionForce * strength,
                ForceMode2D.Impulse
            );
        }

        Destroy(gameObject);
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!fuseStarted)
        {
            fuseStarted = true;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
