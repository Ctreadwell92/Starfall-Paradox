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

    [Header("Impact Settings")]
    [SerializeField] private float hitCooldown = 0.2f;

    [Header("Destruction Settings")]
    [SerializeField] private GameObject destructionEffect;

    [Header("Visual Damage Settings")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite undamagedSprite;
    [SerializeField] private Sprite damagedSprite;
    [SerializeField] private Sprite heavilyDamagedSprite;

    [SerializeField] private Color undamagedColor = Color.white;
    [SerializeField] private Color damagedColor = new Color(1f, 0.85f, 0.85f, 1f);
    [SerializeField] private Color heavilyDamagedColor = new Color(1f, 0.65f, 0.65f, 1f);

    private int currentDurability;
    private int maxDurability;
    private float minimumImpactSpeed;
    private float lastHitTime = -100f;
    private bool isDestroyed = false;

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    private void Start()
    {
        InitializeMaterial();
        UpdateDamageVisuals();
    }

    private void InitializeMaterial()
    {
        switch (materialType)
        {
            case MaterialType.Stone:
                maxDurability = 2;
                minimumImpactSpeed = 2.5f;
                break;

            case MaterialType.Steel:
                maxDurability = 4;
                minimumImpactSpeed = 4.0f;
                break;

            case MaterialType.MetalAlloy:
                maxDurability = 6;
                minimumImpactSpeed = 6.0f;
                break;
        }

        currentDurability = maxDurability;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDestroyed)
            return;

        if (Time.time - lastHitTime < hitCooldown)
            return;

        float impactSpeed = 0f;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            float normalSpeed = Mathf.Abs(
                Vector2.Dot(
                    collision.relativeVelocity,
                    contact.normal
                )
            );

            impactSpeed = Mathf.Max(impactSpeed, normalSpeed);
        }

        if (impactSpeed < minimumImpactSpeed)
            return;

        TakeDamage(1);
    }

    public void TakeDamage(int damage)
    {
        if (isDestroyed || damage <= 0)
            return;

        lastHitTime = Time.time;
        currentDurability -= damage;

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

    private void UpdateDamageVisuals()
    {
        if (spriteRenderer == null)
            return;

        float durabilityPercent = (float)currentDurability / maxDurability;

        if (durabilityPercent > 0.66f)
        {
            if (undamagedSprite != null)
                spriteRenderer.sprite = undamagedSprite;

            spriteRenderer.color = undamagedColor;
        }
        else if (durabilityPercent > 0.33f)
        {
            if (damagedSprite != null)
                spriteRenderer.sprite = damagedSprite;

            spriteRenderer.color = damagedColor;
        }
        else if (currentDurability > 0)
        {
            if (heavilyDamagedSprite != null)
                spriteRenderer.sprite = heavilyDamagedSprite;

            spriteRenderer.color = heavilyDamagedColor;
        }
    }

    private void DestroyObject()
    {
        if (isDestroyed)
            return;

        isDestroyed = true;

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