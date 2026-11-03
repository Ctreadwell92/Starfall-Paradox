using System.Collections;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Slow Motion Effect")]
    [SerializeField] private float slowMotionScale = 0.15f;
    [SerializeField] private float slowMotionInDuration = 0.5f;
    [SerializeField] private float slowMotionHoldDuration = 0.3f;
    [SerializeField] private float slowMotionOutDuration = 3.0f;

    private GameObject gameOverCanvas;
    private TMP_Text endText;

    private bool isEnding = false;

    [Space]

    public int targetsToHit = 1;

    private int targetsHit = 0;

    private bool gameIsOver = false;

    public void TargetHit()
    {
        if (gameIsOver || isEnding)
            return;

        targetsHit++;

        if (targetsHit >= targetsToHit)
        {
            isEnding = true;
            StartCoroutine(WinSequence());
        }
    }

    private IEnumerator WinSequence()
    {
        PlayerCannon cannon = FindAnyObjectByType<PlayerCannon>();

        if (cannon != null)
            cannon.enabled = false;

        float elapsed = 0f;

        while (elapsed < slowMotionInDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / slowMotionInDuration
            );

            Time.timeScale = Mathf.Lerp(
                1f,
                slowMotionScale,
                progress
            );

            yield return null;
        }

        Time.timeScale = slowMotionScale;

        yield return new WaitForSecondsRealtime(
            slowMotionHoldDuration
        );

        elapsed = 0f;

        while (elapsed < slowMotionOutDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / slowMotionOutDuration
            );

            Time.timeScale = Mathf.Lerp(
                slowMotionScale,
                1f,
                progress
            );

            yield return null;
        }

        Time.timeScale = 1f;

        GameOver(true);
    }


    public void GameOver(bool win)
    {
        if (!gameIsOver && (!isEnding || win))
        {
            gameIsOver = true;

            Time.timeScale = 0f;

            PlayerCannon cannon = FindAnyObjectByType<PlayerCannon>();

            if (cannon != null)
            {
                cannon.enabled = false;
            }

            gameOverCanvas.SetActive(true);

            if (win)
                endText.text = "Victory";
            else
                endText.text = "Defeat";
        }
    }

    void Start()
    {
        Time.timeScale = 1f;

        // Updated UI - Treadwell
        //gameOverCanvas = GameObject.FindGameObjectWithTag("GameOverCanvas");
        //endText = GameObject.FindGameObjectWithTag("EndText").GetComponent<TMP_Text>();
        if (gameOverCanvas == null || endText == null) return;

        gameOverCanvas.SetActive(false);
    }

    void Update()
    {

    }
}
