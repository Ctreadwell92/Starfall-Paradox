using System;
using System.Collections;
using UnityEngine;

public class CannonLogic : MonoBehaviour, IPercentage
{
    private const float MINIMUM_TRAJECTORY = 1.3f;
    [Header("Runtime Info")]
    [SerializeField] private SO_RuntimeUIDisplayInfo gameInfo;

    [Space]

    [Header("Weapon Configuration")]
    [SerializeField] private Transform projectileSpawnLocation;
    [SerializeField] private Transform cannonTransform;
    [SerializeField] private float forceMultiplier = 200.0f;
    [SerializeField] private float tripleShotSpread = 10.0f;

    [Space]

    [Header("Arrow Settings")]
    [SerializeField] private ArrowRenderer arrow;
    [SerializeField] private float maxDrawDistance = 6;
    [SerializeField] private float arrowLengthMult = 0.5f;
    [SerializeField] private float arrowStartLength = 1;

    private Vector3 trajectoryStartPos = Vector3.zero;
    private float powerPercentage = 0.0f;
    private bool isAiming = false;
    bool isCancellingShot = false;

    private BombShot activeBomb;
    private VortexShot activeVortex;

    private bool isActivatingPowerUp = false;

    public event Action<float, bool> OnPowerPercentageChanged;

    void Start()
    {

        if (arrow == null) arrow = ReturnComponentFromHierarchy<ArrowRenderer>(transform.parent.gameObject);
        SetPowerPercentage(0.0f);

    }

    void Update()
    {
        if (IsGameCodeStopped())
        {
            // TODO: Runs every frame need to create an Event in PauseManager to trigger when the game is paused or game over to reset the variable to default. - Treadwell
            arrow.gameObject.SetActive(false);
            gameInfo.PowerPercentage = 0.0f;
            return;

        }
        AimingArrow();

    }

    // BASE LOGIC FOR INPUT HANDLING (REFATOR)
    bool IsGameCodeStopped()
    {
        if (PauseManager.Instance == null || GameManager_UI.Instance == null) return true;
        if (PauseManager.Instance.IsPaused || GameManager_UI.Instance.IsGameOver) return true;
        return false;
    }

    // Updated! -Jordan Thomas
    private void HandleHoldAimmingShot()
    {
        if (IsGameCodeStopped())
            return;

        isActivatingPowerUp = false;

        // Activates Bomb
        if (activeBomb != null && !activeBomb.HasExploded)
        {
            activeBomb.Explode();
            activeBomb = null;

            isActivatingPowerUp = true;
            return;
        }

        // Activates Vortex
        if (activeVortex != null && !activeVortex.IsActive)
        {
            activeVortex.ActivateVortex();
            activeVortex = null;

            isActivatingPowerUp = true;
            return;
        }

        // Normal aiming behavior
        isAiming = true;

        trajectoryStartPos =
            Camera.main.ScreenToWorldPoint(Input.mousePosition);

        trajectoryStartPos.z = 0.0f;
    }

    // Updated! -Jordan Thomas
    private void HandleReleaseFireShot()
    {
        bool wasAiming = isAiming;

        isAiming = false;
        arrow.gameObject.SetActive(false);

        if (isActivatingPowerUp)
        {
            isActivatingPowerUp = false;
            isCancellingShot = false;

            SetPowerPercentage(0.0f);
            return;
        }

        if (IsGameCodeStopped() || isCancellingShot || !wasAiming)
        {
            isCancellingShot = false;

            SetPowerPercentage(0.0f);
            return;
        }

        FireProjectile();
        SetPowerPercentage(0.0f);
    }


    private void HandleCancelFireShotClick()
    {
        isCancellingShot = true;
        isAiming = false;
        arrow.gameObject.SetActive(false);
        SetPowerPercentage(0.0f);
    }

    // FIRE PROJECTILE LOGIC
    private void FireProjectile()
    {
        if (IsGameCodeStopped())
            return;

        Vector3 trajectory = Vector3.zero;
        CalculateTrajectory(out trajectory);

        if (!DoesMeetMin_(trajectory))
            return;

        if (!DoesHaveAmmo())
            return;

        Vector2 applyForce =
            projectileSpawnLocation.right * forceMultiplier;

        if (AmmoManager.Instance.GetCurrentShotType() == ShotType.Triple)
        {
            FireTripleShot(applyForce);
            return;
        }

        SpawnProjectile()?.Launch(applyForce, powerPercentage);
    }
    private void FireTripleShot(Vector2 applyForce)
    {
        GameObject projectilePrefab =
            AmmoManager.Instance.GetCurrentAmmoPrefab();

        if (projectilePrefab == null)
            return;

        if (!AmmoManager.Instance.ConsumeAmmo())
            return;

        GameObject[] bullets = new GameObject[3];

        for (int i = 0; i < 3; i++)
        {
            float angle = (i - 1) * tripleShotSpread;

            Vector2 direction =
                Quaternion.Euler(0f, 0f, angle) * applyForce;

            bullets[i] = Instantiate(
                projectilePrefab,
                projectileSpawnLocation.position,
                Quaternion.identity
            );

            IProjectile projectile =
                bullets[i].GetComponent<IProjectile>();

            projectile?.Launch(direction, powerPercentage);
        }

        for (int i = 0; i < bullets.Length; i++)
        {
            for (int j = i + 1; j < bullets.Length; j++)
            {
                Collider2D first =
                    bullets[i].GetComponent<Collider2D>();

                Collider2D second =
                    bullets[j].GetComponent<Collider2D>();

                if (first != null && second != null)
                {
                    Physics2D.IgnoreCollision(first, second);
                }
            }
        }
    }
    private void CalculateTrajectory(out Vector3 trajectory)
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        trajectory = trajectoryStartPos - mousePos;
        trajectory.z = 0.0f;
    }
    private bool DoesMeetMin_(Vector3 trajectory)
    {
        return (trajectory.magnitude >= MINIMUM_TRAJECTORY);
    }
    private bool DoesHaveAmmo()
    {
        if (AmmoManager.Instance == null)
        {
            Debug.LogError("AmmoManager instance is null. Ensure that AmmoManager is initialized before checking ammo.");
            return false;
        }
        if (AmmoManager.Instance.GetCurrentAmmoCount() <= 0)
        {
            Debug.Log("No ammo left for the current shot type.");
            return false;
        }
        return true;
    }

    // Updated! -Jordan Thomas
    IProjectile SpawnProjectile()
    {
        AmmoManager.Instance.ConsumeAmmo();

        GameObject currentAmmoPrefab =
            AmmoManager.Instance.GetCurrentAmmoPrefab();

        GameObject newBullet = Instantiate(
            currentAmmoPrefab,
            projectileSpawnLocation.position,
            Quaternion.identity
        );

        activeBomb = newBullet.GetComponent<BombShot>();
        activeVortex = newBullet.GetComponent<VortexShot>();

        return newBullet.GetComponent<IProjectile>();
    }

    // RENDER ARROW CALCULATION (REFATOR)
    private void AimingArrow()
    {
        if (isAiming)
        {

            Vector3 trajectory = Vector3.zero;
            CalculateTrajectory(out trajectory);
            arrow.gameObject.SetActive(DoesMeetMin_(trajectory));
            if (!DoesMeetMin_(trajectory)) { return; }

            trajectory = Vector3.ClampMagnitude(trajectory, maxDrawDistance);
            RotateCannonToward_(trajectory);

            SetPowerPercentage(GetRangePercentage(trajectory));

            // Point the arrow trajectory as well
            arrow.vector = (trajectory * arrowLengthMult) + (trajectory.normalized * arrowStartLength);
            arrow.RenderArrow();


        }
    }
    private void RotateCannonToward_(Vector3 trajectory)
    {
        if (cannonTransform == null) return;

        float angle = Mathf.Atan2(trajectory.y, trajectory.x) * Mathf.Rad2Deg;

        cannonTransform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
    private float GetRangePercentage(Vector3 trajectory)
    {
        // Between range of  0 to 1, but based on MINIMUM_TRAJECTORY and maxDrawDistance, the range percentage is calculated.

        float rangePercentage = Mathf.Clamp01((trajectory.magnitude - MINIMUM_TRAJECTORY) / (maxDrawDistance - MINIMUM_TRAJECTORY));
        return rangePercentage;
    }
    private void SetPowerPercentage(float percentage)
    {
        powerPercentage = Mathf.Clamp01(percentage);
        gameInfo.PowerPercentage = powerPercentage;
        OnPowerPercentageChanged?.Invoke(powerPercentage, DoesHaveAmmo());
    }

    // Event Trigger Subscriptions
    private void OnEnable()
    {


        StartCoroutine(WaitForInputManager());

        if (arrow == null) arrow = ReturnComponentFromHierarchy<ArrowRenderer>(transform.parent.gameObject);
        arrow.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        InputManager inputManager = InputManager.Instance;
        if (inputManager != null)
        {
            inputManager.OnReleaseFireShot -= HandleReleaseFireShot;
            inputManager.OnHoldAimmingShot -= HandleHoldAimmingShot;
        }
        arrow = null;

    }

    private IEnumerator WaitForInputManager()
    {
        while (InputManager.Instance == null)
        {
            yield return null; // Wait for the next frame
        }
        InputManager.Instance.OnReleaseFireShot += HandleReleaseFireShot;
        InputManager.Instance.OnHoldAimmingShot += HandleHoldAimmingShot;
        InputManager.Instance.OnCancelFireShotClick += HandleCancelFireShotClick;
    }

    // TODO: Make into a static Generic Debug Function might come in handy for finding where a component is located in a hierarchy of objects. - Treadwell
    T ReturnComponentFromHierarchy<T>(GameObject obj) where T : Component
    {
        T component = obj.GetComponent<T>();
        if (component != null)
        {
            return component;
        }
        component = obj.GetComponentInChildren<T>(true);
        if (component != null)
        {
            return component;
        }
        component = obj.GetComponentInParent<T>(true);
        if (component != null)
        {
            return component;
        }
        Debug.LogError($"Component of type {typeof(T).Name} not found in hierarchy of {obj.name}.");
        return null;
    }
}

interface IPercentage
{
    public event Action<float, bool> OnPowerPercentageChanged;
}