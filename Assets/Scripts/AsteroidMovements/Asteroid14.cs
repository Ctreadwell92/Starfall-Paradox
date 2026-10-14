using UnityEngine;

public class Asteroid14 : MonoBehaviour
{
public GameObject Asteroid;
public float speed = -3f;  
public float height = -0.5f;  
   public void Update()
    {
        float Y = Mathf.PingPong(Time.time * speed, 1) * 0.49f + -3.37f;
         Asteroid.transform.position = new Vector3(4.86f, Y, 0);
    }
}
