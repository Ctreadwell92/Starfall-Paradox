using System;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    public event Action OnReleaseFireShot;
    public event Action OnHoldAimmingShot;
    public event Action OnSwitchAmmoType;
    public event Action OnCancelFireShotClick;
    public event Action OnCancelFireShotRelease;

    InputController inputController;

    [Space(10)]
    [Header("Debug Config")]
    [SerializeField] private bool isSlowModeDebugKeyEnable = false;



    void Awake()
    {
        if (!InitializeSingleton()) return;

        inputController = new InputController();

        inputController.PlayerCannon.Aim.started += ctx => OnHoldAimmingShot?.Invoke();
        inputController.PlayerCannon.Aim.canceled += ctx => OnReleaseFireShot?.Invoke();
        inputController.PlayerCannon.SwitchAmmoType.started += ctx => OnSwitchAmmoType?.Invoke();
        inputController.PlayerCannon.CancelFire.started += ctx => OnCancelFireShotClick?.Invoke();

    }


    private void Update()
    {

        // DEBIUG - DELETE LATER
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            isSlowModeDebugKeyEnable = !isSlowModeDebugKeyEnable;
        }

        if (isSlowModeDebugKeyEnable)
        {
            Time.timeScale = 0.3f;

        }
        else
        {
            Time.timeScale = 1.0f;

        }
    }

    private void OnEnable()
    {
        // Needed or the InputController will work when the game is restarting or over.
        if (inputController != null)
            inputController.Enable();
    }

    private void OnDisable()
    {
        if (inputController != null)
            inputController.Disable();
    }

    // Helper method to initialize the singleton instance
    bool InitializeSingleton()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return false;
        }
        else
        {
            Instance = this;
            return true;
        }
    }
}
