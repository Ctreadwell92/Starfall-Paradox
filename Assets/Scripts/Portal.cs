using System.Collections.Generic;
using UnityEngine;

public class Portal : MonoBehaviour
{
    // The minimum amount of time an object has to be in the portal in order to teleport
    private static float teleportTime = 0.05f;

    // The position that the object will be teleported to
    public Transform outLocation;

    // Tracking how long an object has been in the portal
    private List<GameObject> objs = new List<GameObject>();
    private List<float> objTimers = new List<float>();

    private void Update()
    {
        // Decrement object timers
        for (int i = objTimers.Count-1; i >= 0; i--)
        {
            objTimers[i] -= Time.deltaTime;
            // Teleport the object when the timer reaches 0, but only if it is moving towards this object
            if (objTimers[i] <= 0)
            {
                objs[i].TryGetComponent(out Rigidbody2D rb);
                if (rb)
                {
                    float dot = Vector2.Dot(rb.linearVelocity, transform.position - objs[i].transform.position);
                    if (dot > 0)
                    {
                        objs[i].transform.position = outLocation.position;

                        objs.RemoveAt(i);
                        objTimers.RemoveAt(i);
                    }
                }
            }
        }
    }

    // When an object enters or exits the trigger, put them in the object list
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Rigidbody2D rb))
        {
            objs.Add(collision.gameObject);
            objTimers.Add(teleportTime);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        for (int i = 0; i < objs.Count; i++)
        {
            if (objs[i].Equals(collision.gameObject))
            {
                objs.RemoveAt(i);
                objTimers.RemoveAt(i);
            }
        }
    }
}
