using UnityEngine;

public class BlackHole : MonoBehaviour
{
    [Header("Black Hole Settings")]
    [SerializeField] private float gravityRadius = 8.0f;
    [SerializeField] private float gravityForce = 15.0f;

    [SerializeField] private float destructionRadius = 1.0f;
    [SerializeField] private bool destructionEnabled = true;

    [SerializeField] private float swirlForce = 10.0f;
    [SerializeField] private bool swirlEnabled = true;

    [SerializeField] private LayerMask affectedLayers;

    private void FixedUpdate()
    {
        AttractObjects();
    }

    public void SetSwirlEnabled(bool enabled)
    {
        swirlEnabled = enabled;
    }

    private void AttractObjects()
    {
        Collider2D[] objects =
            Physics2D.OverlapCircleAll(transform.position, gravityRadius);

        foreach (Collider2D objectHit in objects)
        {
            if (((1 << objectHit.gameObject.layer) & affectedLayers) == 0)
                continue;

            Rigidbody2D rb = objectHit.attachedRigidbody;

            if (rb == null || rb.bodyType != RigidbodyType2D.Dynamic)
                continue;

            if (rb.gameObject == gameObject)
                continue;

            Vector2 offset =
                (Vector2)transform.position - rb.position;

            float distance = offset.magnitude;

            // Destroy objects that reach the center.
            if (destructionEnabled && distance <= destructionRadius)
            {
                Target target = rb.GetComponent<Target>();

                if (target == null)
                {
                    target = rb.GetComponentInParent<Target>();
                }

                if (target != null)
                {
                    target.Die();
                }
                else
                {
                    Destroy(rb.gameObject);
                }

                continue;
            }

            // Swirling Motion
            Vector2 direction = offset.normalized;

            Vector2 swirlDirection = new Vector2(
                -direction.y,
                direction.x
            );

            float strength =
               1.0f - Mathf.Clamp01(distance / gravityRadius);

            strength = Mathf.Lerp(0.25f, 1.0f, strength);

            rb.AddForce(
                direction * gravityForce * strength,
                ForceMode2D.Force
            );

            if (swirlEnabled)
            {
                rb.AddForce(
                    swirlDirection * swirlForce * strength,
                    ForceMode2D.Force
                );
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, gravityRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, destructionRadius);
    }
}
