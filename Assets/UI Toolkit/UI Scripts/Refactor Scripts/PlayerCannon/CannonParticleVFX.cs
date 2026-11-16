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

        //var main = cannonChargeVFX.main;
        //var emission = cannonChargeVFX.emission;

        //// Normalize percentage between 0 and 1
        //float power = Mathf.Clamp01(percentage / 100f);

        //// Modify particle properties
        //main.startSpeed = Mathf.Lerp(1f, 10f, power);
        //main.startSize = Mathf.Lerp(0.1f, 1f, power);
        //emission.rateOverTime = Mathf.Lerp(5f, 100f, power);

        if (percentage > 0 && hasAmmo)
        {
            if (!cannonChargeVFX.isPlaying)
                cannonChargeVFX.Play();
        }
        else
        {
            if (cannonChargeVFX.isPlaying)
                cannonChargeVFX.Stop();
        }
    }

    private void OnDestroy()
    {
        if (cannonPercentage != null)
            cannonPercentage.OnPowerPercentageChanged -= HandlePowerPercentageChanged;
    }
}
