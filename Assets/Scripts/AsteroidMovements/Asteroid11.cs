using UnityEngine;

public class Asteroid11 : MonoBehaviour
{
public GameObject Asteroid;
public float speed = -3f;  
public float height = -0.5f;  
   public void Update()
    {
        float Y = Mathf.PingPong(Time.time * speed, 1) * 0.59f + -1.19f;
         Asteroid.transform.position = new Vector3(0.12f, Y, 0);
    }
}
