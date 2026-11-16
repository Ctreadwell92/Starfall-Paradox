using UnityEngine;

public class CannonParticleVFX : MonoBehaviour
{
    [SerializeField] private GameObject IPercentageGameObject;
    [SerializeField] private ParticleSystem cannonChargeVFX;

    private IPercentage cannonPercentage;


    private void Start()
    {
        cannonPercentage = IPercentageGameObject.GetComponent<IPercentage>();
        cannonPercentage.OnPowerPercentageChanged += HandlePowerPercentageChanged;

        cannonChargeVFX.gameObject.SetActive(true);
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
