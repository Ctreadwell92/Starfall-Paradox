using UnityEngine;

public class BombShot : MonoBehaviour
{
    [Header("Bomb Settings")]
    [SerializeField] private float fuseTime = 3.0f;
    [SerializeField] private float explosionRadius = 5.0f;
    [SerializeField] private float explosionForce = 15.0f;

    private float timer;

    private bool exploded = false;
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

        Collider2D[] objectsHit =
            Physics2D.OverlapCircleAll(transform.position, explosionRadius);

        foreach (Collider2D objectHit in objectsHit)
        {
            Rigidbody2D rb = objectHit.attachedRigidbody;

            if (rb == null)
                continue;

            Vector2 direction =
                (rb.position - (Vector2)transform.position).normalized;

            rb.AddForce(direction * explosionForce, ForceMode2D.Impulse);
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
