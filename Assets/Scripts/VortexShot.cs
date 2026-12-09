using UnityEngine;

public class VortexShot : MonoBehaviour
{
    [Header("Vortex Settings")]
    [SerializeField] private float activationDelay = 1.0f;
    [SerializeField] private float vortexDuration = 4.0f;
    [SerializeField] private float pullRadius = 6.0f;
    [SerializeField] private float pullForce = 8.0f;
    [SerializeField] private float swirlForce = 6.0f;

    private float activationTimer;
    private float durationTimer;

    private bool active = false;
    public bool IsActive => active;
    private bool countdownStarted = false;

    void Start()
    {
        activationTimer = activationDelay;
        durationTimer = vortexDuration;
    }

    void Update()
    {
        if (!active)
        {
            if (countdownStarted)
            {
                activationTimer -= Time.deltaTime;

                if (activationTimer <= 0.0f)
                {
                    ActivateVortex();
                }
            }

            return;
        }

        durationTimer -= Time.deltaTime;

        if (durationTimer <= 0.0f)
        {
            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        if (!active)
            return;

        PullObjects();
    }

    public void ActivateVortex()
    {
        if (active)
            return;

        active = true;

        BreakableObject[] breakableObjects =
            FindObjectsByType<BreakableObject>();

        foreach (BreakableObject breakable in breakableObjects)
        {
            float distance = Vector2.Distance(
                transform.position,
                breakable.transform.position
            );

            if (distance <= pullRadius)
            {
                breakable.Break();
            }
        }

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
    }

    private void PullObjects()
    {
        Collider2D[] objectsHit =
            Physics2D.OverlapCircleAll(transform.position, pullRadius);

        foreach (Collider2D objectHit in objectsHit)
        {
            Rigidbody2D rb = objectHit.attachedRigidbody;

            if (rb == null || rb.bodyType != RigidbodyType2D.Dynamic)
                continue;

            if (rb == null)
                continue;

            if (rb.gameObject == gameObject)
                continue;

            Vector2 offset =
                (Vector2)transform.position - rb.position;

            float distance = offset.magnitude;

            Vector2 direction = offset.normalized;

            Vector2 swirlDirection =
                new Vector2(-direction.y, direction.x);

            // 0 at the edge of the vortex,
            // 1 near the center.
            float strength =
                1.0f - Mathf.Clamp01(distance / pullRadius);

            // Outer edge
            strength = Mathf.Lerp(0.25f, 1.0f, strength);

            // Distance based forces
            rb.AddForce(direction * pullForce * strength, ForceMode2D.Force);
            rb.AddForce(swirlDirection * swirlForce * strength, ForceMode2D.Force);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!active && !countdownStarted)
        {
            countdownStarted = true;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, pullRadius);
    }
}
