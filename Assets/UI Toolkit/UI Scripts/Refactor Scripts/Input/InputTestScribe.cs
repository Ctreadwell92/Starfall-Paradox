using UnityEngine;

public class InputTestScribe : MonoBehaviour
{

    bool isHoldingAim = true;

    void Start()
    {
        isHoldingAim = false;
        InputManager inputManager = InputManager.Instance;
        inputManager.OnReleaseFireShot += HandleReleaseFireShot;
        inputManager.OnHoldAimmingShot += HandleHoldAimmingShot;
        inputManager.OnSwitchAmmoType += HandleSwitchAmmoType;
    }

    private void HandleSwitchAmmoType()
    {
        Debug.Log("Switch Ammo Type event triggered.");
    }

    private void HandleHoldAimmingShot()
    {
        isHoldingAim = true;
        Debug.Log("Hold Aimming Shot event triggered.");
    }

    private void HandleReleaseFireShot()
    {
        Debug.Log("Release Fire Shot event triggered.");
        isHoldingAim = false;
    }

    private void Update()
    {
        if (isHoldingAim)
        {
            Debug.Log("Currently holding aim.");
        }
    }
}
