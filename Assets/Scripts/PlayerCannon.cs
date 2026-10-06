using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public enum ShotType
{
    Normal,
    Triple,
    Bomb,
    Giant,
    Vortex
}

public class PlayerCannon : MonoBehaviour
{

    // Bullet types
    public ShotType currentShot = ShotType.Normal;

    [SerializeField]
    private float tripleShotSpread = 10.0f;

    [SerializeField]
    private GameObject bombPrefab;

    [SerializeField]
    private GameObject giantProjectilePrefab;

    [SerializeField]
    private GameObject vortexPrefab;

    [SerializeField]
    private float minimumDragDistance = 0.5f;

    // Bullet activation
    private BombShot activeBomb;
    private VortexShot activeVortex;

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

    // Reference to shots fired counter
    public TMP_Text shotCounter;
    // Keeps track of number of shots
    private int shotsFired = 0;

    // Reference to the "equipped" display text
    public TMP_Text equippedText;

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
        // Bullet switching
        if (Input.GetKeyDown(KeyCode.Space))
        {
            currentShot++;

            if (currentShot > ShotType.Vortex)
            {
                currentShot = ShotType.Normal;
            }

            // update the "equipped" text
            switch (currentShot)
            {
                case (ShotType.Normal):
                    equippedText.text = "Equipped: Normal";
                    break;
                case (ShotType.Triple):
                    equippedText.text = "Equipped: Triple";
                    break;
                case (ShotType.Bomb):
                    equippedText.text = "Equipped: Bomb";
                    break;
                case (ShotType.Giant):
                    equippedText.text = "Equipped: Giant";
                    break;
                case (ShotType.Vortex):
                    equippedText.text = "Equipped: Vortex";
                    break;
            }

            Debug.Log("Shot selected: " + currentShot);
        }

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

            if (trajectory.magnitude < minimumDragDistance)
            {
                return;
            }

            // Increment shots fired counter
            shotsFired++;
            shotCounter.text = "Shots fired: " + shotsFired;

            // Firing Logic
            if (currentShot == ShotType.Normal)
            {
                FireBullet(trajectory);
            }
            else if (currentShot == ShotType.Triple)
            {
                FireTripleShot(trajectory);
            }
            else if (currentShot == ShotType.Bomb)
            {
                FireBomb(trajectory);
            }
            else if (currentShot == ShotType.Giant)
            {
                FireGiantProjectile(trajectory);
            }
            else if (currentShot == ShotType.Vortex)
            {
                FireVortex(trajectory);
            }
        }

        // Clicking the screen activates Bomb and Vortex early
        if (Input.GetMouseButtonDown(0))
        {
            if (activeBomb != null)
            {
                activeBomb.Explode();
                activeBomb = null;
                return;
            }

            if (activeVortex != null)
            {
                activeVortex.ActivateVortex();
                activeVortex = null;
                return;
            }
        }
    }

    // Fire a bullet with the given velocity
    public void FireBullet(Vector2 bulletVelocity)
    {
        GameObject newBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        Rigidbody2D bulletRb = newBullet.GetComponent<Rigidbody2D>();

        bulletRb.linearVelocity = bulletVelocity * bulletSpeedMult;

        // Point the bullet in its direction of travel
        float angle = Mathf.Atan2(bulletVelocity.y, bulletVelocity.x) * Mathf.Rad2Deg;
        newBullet.transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    public void FireTripleShot(Vector2 bulletVelocity)
    {
        // Center bullet
        FireBullet(bulletVelocity);

        // Left Bullet
        Vector2 leftVelocity =
            Quaternion.Euler(0, 0, tripleShotSpread) * bulletVelocity;

        // Right bullet
        Vector2 rightVelocity =
            Quaternion.Euler(0, 0, -tripleShotSpread) * bulletVelocity;

        FireBullet(leftVelocity);
        FireBullet(rightVelocity);
    }

    private void FireBomb(Vector2 bulletVelocity)
    {
        GameObject newBomb = Instantiate(
            bombPrefab,
            transform.position,
            Quaternion.identity
        );

        activeBomb = newBomb.GetComponent<BombShot>();

        Rigidbody2D rb = newBomb.GetComponent<Rigidbody2D>();
        rb.linearVelocity = bulletVelocity;

        float angle = Mathf.Atan2(bulletVelocity.y, bulletVelocity.x) * Mathf.Rad2Deg;

        newBomb.transform.rotation =
            Quaternion.Euler(0, 0, angle);
    }

    private void FireGiantProjectile(Vector2 bulletVelocity)
    {
        GameObject newBullet = Instantiate(
            giantProjectilePrefab,
            transform.position,
            Quaternion.identity
        );

        Rigidbody2D rb = newBullet.GetComponent<Rigidbody2D>();
        rb.linearVelocity = bulletVelocity;

        float angle =
            Mathf.Atan2(bulletVelocity.y, bulletVelocity.x) * Mathf.Rad2Deg;

        newBullet.transform.rotation =
            Quaternion.Euler(0, 0, angle);
    }

    private void FireVortex(Vector2 bulletVelocity)
    {
        GameObject newVortex = Instantiate(
            vortexPrefab,
            transform.position,
            Quaternion.identity
        );

        activeVortex = newVortex.GetComponent<VortexShot>();

        Rigidbody2D rb = newVortex.GetComponent<Rigidbody2D>();
        rb.linearVelocity = bulletVelocity;

        float angle =
            Mathf.Atan2(bulletVelocity.y, bulletVelocity.x) * Mathf.Rad2Deg;

        newVortex.transform.rotation =
            Quaternion.Euler(0, 0, angle);
    }
}
