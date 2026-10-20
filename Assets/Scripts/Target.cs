using UnityEngine;

public class Target : MonoBehaviour
{
    // Prefab to explode on death
    public GameObject explosionPrefab;


    // When hit by bullet, explode
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            GameObject newExplosion = Instantiate(explosionPrefab);
            newExplosion.transform.position = transform.position;
            Destroy(gameObject);
        }
    }
}
