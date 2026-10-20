using UnityEngine;

public class Lifetime : MonoBehaviour
{
    public float duration = 10;

    public GameObject particleFX;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        duration -= Time.deltaTime;
        if (duration <= 0)
        {
            Destroy(gameObject);
            if (particleFX)
            {
                GameObject newObj = Instantiate(particleFX);
                newObj.transform.position = transform.position;
            }
        }
    }
}
