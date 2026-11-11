using UnityEngine;

public class DestructibleObject : MonoBehaviour
{
    public enum MaterialType
    {
        Stone,
        Steel,
        MetalAlloy
    }

    [Header("Material Settings")]
    [SerializeField] private MaterialType materialType;

    [Header("Destruction Settings")]
    [SerializeField] private GameObject destructionEffect;

    [Header("Durability")]
    [SerializeField] private float maxDurability = 30f;
    [SerializeField] private float currentDurability;

    [Header("Impact Damage")]
    [SerializeField] private float minimumImpactSpeed = 1f;
    [SerializeField] private float damageMultiplier = 3f;
    [SerializeField] private float hitCooldown = 0.15f;

    [Header("Visual Damage Settings")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite undamagedSprite;
    [SerializeField] private Sprite damagedSprite;
    [SerializeField] private Sprite heavilyDamagedSprite;

    [SerializeField] private Color undamagedColor = Color.white;
    [SerializeField] private Color damagedColor = new Color(1f, 0.85f, 0.85f, 1f);
    [SerializeField] private Color heavilyDamagedColor = new Color(1f, 0.65f, 0.65f, 1f);

    private const int DAMAGE_SCORE = 100;
    private const int DESTRUCTION_SCORE = 500;

    private float lastHitTime = -999f;

    private bool isDestroyed = false;

    private void Awake()
    {
        currentDurability = maxDurability;
        UpdateDamageVisuals();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDestroyed)
            return;

        if (Time.time - lastHitTime < hitCooldown)
            return;

        Rigidbody2D myBody = GetComponent<Rigidbody2D>();
        Rigidbody2D otherBody = collision.rigidbody;

        if (myBody == null)
            return;

        float myMass = myBody.mass;
        float effectiveMass = myMass;

        if (otherBody != null && otherBody != myBody
            && otherBody.bodyType == RigidbodyType2D.Dynamic)
        {
            float otherMass = otherBody.mass;

            effectiveMass = (myMass * otherMass)
                            / (myMass + otherMass);
        }

        float impactStrength =
            collision.relativeVelocity.magnitude * effectiveMass;

        if (impactStrength < minimumImpactSpeed)
            return;

        float damage = (impactStrength - minimumImpactSpeed)
                       * damageMultiplier;

        if (damage <= 0f)
            return;

        lastHitTime = Time.time;
        TakeDamage(damage);
    }

    public void TakeDamage(float damage)
    {
        if (isDestroyed || damage <= 0)
            return;

        lastHitTime = Time.time;
        currentDurability -= damage;

        if (GameManager_UI.Instance != null)
        {
            GameManager_UI.Instance.AddScore(DAMAGE_SCORE);
        }

        if (currentDurability < 0)
        {
            currentDurability = 0;
        }

        Debug.Log(
            gameObject.name + " (" + materialType +
            ") took " + damage + " damage! Durability: " +
            currentDurability + "/" + maxDurability
        );

        UpdateDamageVisuals();

        if (currentDurability <= 0)
        {
            DestroyObject();
        }
    }

    // Will most likely be removed once we have damage sprites!!!
    private void UpdateDamageVisuals()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer == null || maxDurability <= 0f)
            return;

        float durabilityPercent =
            Mathf.Clamp01(currentDurability / maxDurability);

        if (durabilityPercent > 0.66f)
        {
            if (undamagedSprite != null)
                spriteRenderer.sprite = undamagedSprite;
        }
        else if (durabilityPercent > 0.33f)
        {
            if (damagedSprite != null)
                spriteRenderer.sprite = damagedSprite;
        }
        else if (currentDurability > 0f)
        {
            if (heavilyDamagedSprite != null)
                spriteRenderer.sprite = heavilyDamagedSprite;
        }

        if (durabilityPercent > 0.66f)
        {
            float t = (1f - durabilityPercent) / 0.34f;
            spriteRenderer.color =
                Color.Lerp(undamagedColor, damagedColor, t);
        }
        else
        {
            float t = (0.66f - durabilityPercent) / 0.66f;
            spriteRenderer.color =
                Color.Lerp(damagedColor, heavilyDamagedColor, t);
        }
    }

    private void DestroyObject()
    {
        if (isDestroyed)
            return;

        isDestroyed = true;

        if (GameManager_UI.Instance != null)
        {
            GameManager_UI.Instance.AddScore(DESTRUCTION_SCORE);
        }

        if (destructionEffect != null)
        {
            Instantiate(
                destructionEffect,
                transform.position,
                transform.rotation
            );
        }

        Destroy(gameObject);
    }
}