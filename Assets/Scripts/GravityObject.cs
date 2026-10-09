using UnityEngine;

public class GravityObject : MonoBehaviour
{
    // maximum range of the gravity
    public float gravityRange = 1;

    // gravity power multiplier
    public float gravityPower = 1;

    // Draw the circle shape of the range for the gizmo
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, gravityRange);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Find any bullets that are within range
        GameObject[] bullets = GameObject.FindGameObjectsWithTag("Bullet");
        for (int i = 0; i < bullets.Length; i++)
        {
            // apply gravity to the bullets
            if (bullets[i].TryGetComponent(out Rigidbody2D rb))
            {
                Vector2 difference = transform.position - bullets[i].transform.position;
                float distance = difference.magnitude;
                if (distance < gravityRange)
                {
                    Vector2 dir = difference.normalized;

                    rb.AddForce(dir * gravityPower * (1 - (distance / gravityRange)));
                }
                
            }
        }
    }
}
