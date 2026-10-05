using UnityEngine;

public class GiantProjectile : MonoBehaviour
{
    [Header("Impact Settings")]
    [SerializeField] private float impactForce = 30.0f;
    [SerializeField] private float minimumForwardSpeed = 5.0f;

    private Rigidbody2D rb;
    private Vector2 launchDirection;

    public void Initialize(Vector2 launchVelocity)
    {
        rb = GetComponent<Rigidbody2D>();

        launchDirection = launchVelocity.normalized;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (rb == null)
            return;

        Rigidbody2D hitRb = collision.rigidbody;

        if (hitRb != null && hitRb != rb)
        {
            hitRb.AddForce(
                launchDirection * impactForce,
                ForceMode2D.Impulse
            );
        }

        float forwardSpeed =
            Vector2.Dot(rb.linearVelocity, launchDirection);

        if (forwardSpeed < minimumForwardSpeed)
        {
            rb.linearVelocity +=
                launchDirection *
                (minimumForwardSpeed - forwardSpeed);
        }
    }
}