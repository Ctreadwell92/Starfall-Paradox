using UnityEngine;

public class Cannon_GlowVisualVFX : MonoBehaviour
{
    [SerializeField] GameObject objectWithIPercentage;
    [SerializeField] private SpriteRenderer glowSpriteRenderer;
    [SerializeField] private float glowIntensityPercentage = 0.0f; // Adjust this value to control the intensity of the glow
    [SerializeField] private bool isDebugMode = false; // Toggle this to enable/disable debug mode


    private float glowIntensityMin = 0.5f; // Minimum multiplier for glow intensity
    //private float glowIntensityMax = 500.0f; // Maximum multiplier for glow intensity
    private float glowIntensityMax = 25.0f; // Maximum multiplier for glow intensity
    Color originalColor;
    private IPercentage objectPercentageInterface;

    private void Start()
    {
        originalColor = glowSpriteRenderer.material.GetColor("_GlowColor");
        objectPercentageInterface = objectWithIPercentage.GetComponent<IPercentage>();

        if (objectPercentageInterface != null)
        {
            objectPercentageInterface.OnPowerPercentageChanged += ChangeGlowIntensity;
        }
    }



    private void Update()
    {
        if (!isDebugMode) return;

        // DEBUG - DELETE LATER
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ChangeGlowIntensity(1.0f, true); // Max value glow intensity
        }
        else if (Input.GetKeyUp(KeyCode.Space))
        {

            ChangeGlowIntensity(0.0f, true); // Reset glow intensity
        }
        else if (Input.GetKeyDown(KeyCode.KeypadPlus))
        {
            glowIntensityPercentage += 0.1f; // Increase glow intensity

            ChangeGlowIntensity(glowIntensityPercentage, true); // Decrease glow intensity
        }
    }

    private void ChangeGlowIntensity(float IntensityPercentage, bool hasAmmo)
    {
        // NOTE: Temperary solution to prevent the glow from being visible when the cannon has no ammo. - Treadwell
        if (!hasAmmo)
        {
            glowIntensityPercentage = 0.0f;
        }
        else
        {
            glowIntensityPercentage = IntensityPercentage;
        }
        glowIntensityPercentage = Mathf.Clamp01(glowIntensityPercentage);

        Material material = glowSpriteRenderer.material;
        float glowIntensity = Mathf.Lerp(glowIntensityMin, glowIntensityMax, glowIntensityPercentage);
        Color baseColor = originalColor * glowIntensity;
        material.SetColor("_GlowColor", baseColor);
    }
}
