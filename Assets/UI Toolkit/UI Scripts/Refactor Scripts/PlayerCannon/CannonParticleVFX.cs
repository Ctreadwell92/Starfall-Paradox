using UnityEngine;

public class CannonParticleVFX : MonoBehaviour
{
    [SerializeField] private GameObject IPercentageGameObject;
    [SerializeField] private ParticleSystem cannonChargeVFX;

    private IPercentage cannonPercentage;


    private void Start()
    {
        cannonPercentage = IPercentageGameObject.GetComponent<IPercentage>();
        if (cannonPercentage == null)
        {
            Debug.LogError("IPercentage component not found on the specified GameObject.");
            return;
        }
        cannonPercentage.OnPowerPercentageChanged += HandlePowerPercentageChanged;

        cannonChargeVFX?.gameObject.SetActive(true);
        cannonChargeVFX?.Stop();
    }

    private void HandlePowerPercentageChanged(float percentage, bool hasAmmo)
    {
        if (cannonChargeVFX == null) return;

        if (percentage > 0 && hasAmmo)
        {
            if (!cannonChargeVFX.isPlaying)
            {
                cannonChargeVFX.Play();
            }
        }
        else
        {
            if (cannonChargeVFX.isPlaying)
            {
                cannonChargeVFX.Stop();
            }
        }
    }
}
