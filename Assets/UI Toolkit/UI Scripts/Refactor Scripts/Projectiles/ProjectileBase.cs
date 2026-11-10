using UnityEngine;

public class ProjectileBase : MonoBehaviour, IProjectile
{
    private Rigidbody2D rb;
    [SerializeField] private float forceMultiplier = 20.0f; // Adjust this value to control the force applied to the projectile
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    public void Launch(Vector2 trajectory, float powerPercentage)
    {
        trajectory.Normalize(); // Normalize the trajectory to ensure consistent force application
        float angle = Mathf.Atan2(trajectory.y, trajectory.x)
                      * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        Vector2 appliedForce = trajectory * forceMultiplier * powerPercentage;
        rb.AddForce(appliedForce, ForceMode2D.Impulse);
    }
}





public interface IProjectile
{
    void Launch(Vector2 trajectory, float powerPercentage);
}