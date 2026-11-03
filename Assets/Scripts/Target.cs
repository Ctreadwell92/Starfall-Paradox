using UnityEngine;

public class Target : MonoBehaviour
{
    // Prefab to explode on death
    public GameObject explosionPrefab;

    private bool isDead = false;

    // When hit by bullet, explode
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            // Updated Code for testing UI  - Treadwell 
            GameManager_UI gameManager = GameManager_UI.Instance;
            gameManager.ReduceTargetCount();

            Die();
        }
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;

        GameManager gameMan =
            FindAnyObjectByType<GameManager>();

        if (gameMan != null)
        {
            gameMan.TargetHit();
        }

        if (explosionPrefab != null)
        {
            Instantiate(
                explosionPrefab,
                transform.position,
                explosionPrefab.transform.rotation
            );
        }

        Destroy(gameObject);
    }
}
