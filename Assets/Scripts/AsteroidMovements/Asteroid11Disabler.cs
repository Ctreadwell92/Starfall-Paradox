using UnityEngine;

public class Asteroid11Disabler : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
               Asteroid11 targetScript = collision.gameObject.GetComponent<Asteroid11>();
        if (targetScript != null)
        {
                        targetScript.enabled = false;
        }

            }
}
