using UnityEngine;

public class TimeBomb : MonoBehaviour
{
    // The time it will take to explode after the bomb has been hit
    public float timer = 3;
    private bool isHit = false;
    private bool exploded = false;

    public float explosionRadius = 3;
    public float explosionForce = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isHit)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                Explode();
            }
        }
    }

    // Reused code from the "bomb shot"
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

    void OnCollisionEnter2D()
    {
        isHit = true;
    }
}
