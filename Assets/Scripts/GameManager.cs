using UnityEngine;

public class GameManager : MonoBehaviour
{
    [HideInInspector]
    public GameObject gameOverCanvas;

    [Space]

    public int targetsToHit = 1;

    private int targetsHit = 0;

    // Called by the target when it is struck
    public void TargetHit()
    {
        targetsHit++;
        if (targetsHit >= targetsToHit)
        {
            gameOverCanvas.SetActive(true);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameOverCanvas = GameObject.FindGameObjectWithTag("GameOverCanvas");
        gameOverCanvas.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
