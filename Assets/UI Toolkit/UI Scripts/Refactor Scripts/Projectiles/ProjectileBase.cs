using UnityEngine;

public class ProjectileBase : MonoBehaviour, IProjectile
{
    private Rigidbody2D rb;
    [SerializeField] private float forceMultiplier = 20.0f; // Adjust this value to control the force applied to the projectile
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    public void Launch(Vector2 appliedForce, float powerPercentage)
    {
        Vector2 launchForce = appliedForce * powerPercentage;
        rb.AddForce(launchForce, ForceMode2D.Impulse);
    }
}





public interface IProjectile
{
    void Launch(Vector2 appliedForce, float powerPercentage);
}