using UnityEngine;

public class PlayerCannon : MonoBehaviour
{
    // Multiplier for bullet speed
    public float bulletSpeedMult = 1;

    // Maximum amount of distance the player can pull back
    public float maxDrawDistance = 6;

    [Space]

    // Starting length of the arrow (primarily for accounting for the barrel's length)
    public float arrowStartLength = 1;

    // The length of the displayed arrow compared to the actual trajectory strength
    public float arrowLengthMult = 0.5f;

    [Space]

    // Bullet prefab
    public GameObject bulletPrefab;


    // Minimum amount of mouse movement required for the cannon to register it as a shot
    private const float minimumTrajectory = 0.2f;


    // Arrow that renders the target trajectory. Expected to be a child of the player cannon
    private ArrowRenderer arrow;

    // Mouse position when the player clicks to start aiming the cannon
    private Vector3 trajectoryStartPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Find the arrow trajectory object
        for(int i = 0; i < transform.childCount; i++)
        {
            GameObject curObj = transform.GetChild(i).gameObject;
            if (curObj.TryGetComponent(out ArrowRenderer arrowPart))
            {
                arrow = arrowPart;
                break;
            }
        }
        if (arrow)
        {
            // Disable the arrow when it is not being used
            arrow.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning("The player cannon does not have an ArrowRenderer object to display its trajectory!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        // When the mouse is clicked, start aiming the cannon
        if (Input.GetMouseButtonDown(0))
        {
            trajectoryStartPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }
        // While the mouse is being held, aim the cannon
        if (Input.GetMouseButton(0))
        {
            // Point to the player's projected aim direction
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3 trajectory = trajectoryStartPos - mousePos;

            // Do nothing unless the trajectory is above a bare minimum (i.e. clicking without dragging won't do anything)
            if (trajectory.magnitude > minimumTrajectory)
            {
                // Cap the trajectory to the maximum draw distance
                if (trajectory.magnitude > maxDrawDistance)
                {
                    trajectory = trajectory.normalized * maxDrawDistance;
                }

                arrow.gameObject.SetActive(true);

                mousePos.z = 0;
                transform.rotation = Quaternion.LookRotation(transform.forward, trajectory);

                // Point the arrow trajectory as well
                arrow.vector = (trajectory * arrowLengthMult) + (trajectory.normalized * arrowStartLength);
                arrow.RenderArrow();
            }
            else
            {
                arrow.gameObject.SetActive(false);
            }
            
        }
        // When the mouse is released, disable the arrow and fire a projectile
        if (Input.GetMouseButtonUp(0))
        {
            arrow.gameObject.SetActive(false);

            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3 trajectory = trajectoryStartPos - mousePos;
            FireBullet(trajectory);
        }
        
    }

    // Fire a bullet with the given velocity
    public void FireBullet(Vector2 bulletVelocity)
    {
        GameObject newBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        Rigidbody2D bulletRb = newBullet.GetComponent<Rigidbody2D>();

        bulletRb.linearVelocity = bulletVelocity * bulletSpeedMult;
    }
}
