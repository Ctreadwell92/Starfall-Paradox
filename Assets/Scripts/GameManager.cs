using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    private GameObject gameOverCanvas;
    private TMP_Text endText;

    [Space]

    public int targetsToHit = 1;

    private int targetsHit = 0;

    private bool gameIsOver = false;

    // Called by the target when it is struck
    public void TargetHit()
    {
        targetsHit++;
        if (targetsHit >= targetsToHit)
        {
            GameOver(true);
        }
    }

    // Trigger the game over screen
    public void GameOver(bool win)
    {
        if (!gameIsOver)
        {
            gameIsOver = true;
            gameOverCanvas.SetActive(true);
            if (win)
            {
                endText.text = "Victory";
            }
            else
            {
                endText.text = "Defeat";
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameOverCanvas = GameObject.FindGameObjectWithTag("GameOverCanvas");
        endText = GameObject.FindGameObjectWithTag("EndText").GetComponent<TMP_Text>();

        gameOverCanvas.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
