using UnityEngine;

public class ProjectileBase : MonoBehaviour, IProjectile
{
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 appliedForce, float powerPercentage)
    {
        Vector2 launchVelocity = appliedForce * powerPercentage / 25f;
        rb.linearVelocity = launchVelocity;
    }
}

public interface IProjectile
{
    void Launch(Vector2 appliedForce, float powerPercentage);
}