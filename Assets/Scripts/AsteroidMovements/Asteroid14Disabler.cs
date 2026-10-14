using UnityEngine;

public class Asteroid14Disabler : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
               Asteroid14 targetScript = collision.gameObject.GetComponent<Asteroid14>();
        if (targetScript != null)
        {
                        targetScript.enabled = false;
        }

            }
}
