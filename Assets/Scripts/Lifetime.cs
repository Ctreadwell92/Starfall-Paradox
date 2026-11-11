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

    private void OnDestroy()
    {
        // Treadwell - Check for game over when a target is destroyed
        GameManager_UI gameManager = GameManager_UI.Instance;
        if (gameManager != null)
        {
            gameManager.IncreaseBulletsDestoryed();
        }
    }
}
