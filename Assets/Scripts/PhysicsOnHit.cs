using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PhysicsOnHit : MonoBehaviour
{
    private Rigidbody2D rb;

    private Vector2 startPosition;

    private bool hit = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (!hit)
        {
            transform.position = startPosition;
            rb.linearVelocity = Vector2.zero;
        }
    }

    // When the object is hit, enable physics
    private void OnCollisionEnter2D(Collision2D collision)
    {
        hit = true;
    }
}
