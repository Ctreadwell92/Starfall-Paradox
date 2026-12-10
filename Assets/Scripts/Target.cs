using UnityEngine;

public class Target : MonoBehaviour
{
    // Prefab to explode on death
    public GameObject explosionPrefab;

    private bool isDead = false;

    private const int ENEMY_DEFEAT_SCORE = 1000;

    // When hit by bullet, explode
    private void OnTriggerEnter2D(Collider2D collision)
    {
        CheckBulletHit(collision.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        CheckBulletHit(collision.gameObject);
    }

    private void CheckBulletHit(GameObject other)
    {
        if (isDead || !other.CompareTag("Bullet"))
            return;

        GameManager_UI gameManager = GameManager_UI.Instance;

        if (gameManager != null)
        {
            gameManager.ReduceTargetCount();
        }

        Die();
    }

    public void Die()
    {
        if (isDead)
            return;

        isDead = true;

        // Award points for defeating the enemy.
        if (GameManager_UI.Instance != null)
        {
            GameManager_UI.Instance.AddScore(ENEMY_DEFEAT_SCORE);
        }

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
