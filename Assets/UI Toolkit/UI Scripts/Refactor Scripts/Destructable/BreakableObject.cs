using UnityEngine;

public class BreakableObject : MonoBehaviour
{
    [SerializeField] private GameObject brokenPrefab;
    [SerializeField] private float explosionForce = 5f;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Bullet"))
            return;
        foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }
        Break();
    }

    private void Break()
    {
        GameObject brokenObject = Instantiate(
            brokenPrefab,
            transform.position,
            transform.rotation
        );

        Rigidbody2D[] fragments =
            brokenObject.GetComponentsInChildren<Rigidbody2D>();

        foreach (Rigidbody2D fragment in fragments)
        {
            Vector2 direction = Random.insideUnitCircle.normalized;

            fragment.AddForce(
                direction * explosionForce,
                ForceMode2D.Impulse
            );
        }

        Destroy(gameObject);
    }
}

