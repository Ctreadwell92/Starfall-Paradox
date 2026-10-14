using UnityEngine;

public class Disabler : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
               SidetoSide targetScript = collision.gameObject.GetComponent<SidetoSide>();
        if (targetScript != null)
        {
                        targetScript.enabled = false;
        }

            }
}
