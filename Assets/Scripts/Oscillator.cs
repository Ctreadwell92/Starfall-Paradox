using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Oscillator : MonoBehaviour
{
    // Location info
    private Vector2 startLoc;
    public Vector2 offset;
    private Vector2 endLoc;


    private Rigidbody2D rb;

    public float speed;
    private Vector2 moveDir;

    private bool reverseMovement = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startLoc = transform.position;
        endLoc = startLoc + offset;
        moveDir = offset.normalized;

        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = moveDir * speed;
    }

    // Update is called once per frame
    void Update()
    {
        // Move between the two locations
        bool flipTime = false;
        if (reverseMovement)
        {
            float dot = Vector2.Dot(moveDir, (Vector2)transform.position - startLoc);
            if (dot > 0)
            {
                flipTime = true;
            }
        }
        else
        {
            float dot = Vector2.Dot(moveDir, (Vector2)transform.position - endLoc);
            if (dot > 0)
            {
                flipTime = true;
            }
        }

        if (flipTime)
        {
            moveDir = -moveDir;
            rb.linearVelocity = moveDir * speed;
            reverseMovement = !reverseMovement;
            flipTime = false;
        }
        
    }
}
