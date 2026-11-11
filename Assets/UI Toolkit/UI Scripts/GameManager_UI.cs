using System;
using UnityEngine;

public class GameManager_UI : MonoBehaviour
{
    public static GameManager_UI Instance { get; private set; }
    public bool IsGameOver { get; private set; } = false;
    public int CurrentLevel { get; private set; } = 1;

    [SerializeField] private SO_RuntimeUIDisplayInfo gameInfo;
    int bulletsFired = 0;

    // Scoring
    public int CurrentScore => gameInfo.Score;

    public Action<int> OnScoreChanged;
    public Action<bool> OnGameOver;

    void Awake()
    {
        InitializeSingleton();
    }

    void Start()
    {
        ResetScore();

        int numberOfTargets = GameObject.FindGameObjectsWithTag("Target").Length;
        gameInfo.CurrentAmmoCount = AmmoManager.Instance.GetCurrentAmmoCount();
        gameInfo.TargetsToHit = numberOfTargets;
    }

    public void IncreaseCurrentLevel()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            ReduceTargetCount();
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            ReduceAmmoCount();
        }

        // Temporary. Will be removed.
        if (Input.GetKeyDown(KeyCode.S))
        {
            AddScore(100);
        }
    }

<<<<<<< Updated upstream
=======
    // Scoring system - Jordan Thomas
    public void AddScore(int points)
    {
        if (points <= 0)
            return;

        gameInfo.Score += points;

        Debug.Log("Current Score: " + gameInfo.Score);

        OnScoreChanged?.Invoke(gameInfo.Score);
    }

    public void ResetScore()
    {
        gameInfo.Score = 0;

        OnScoreChanged?.Invoke(gameInfo.Score);
        CurrentLevel++;
    }

    public void IncreaseBulletsDestoryed()
    {
        bulletsFired++;
        CheckGameOver();
    }

>>>>>>> Stashed changes
    public void ReduceTargetCount()
    {
        if (points <= 0)
            return;

        gameInfo.Score += points;

        Debug.Log("Current Score: " + gameInfo.Score);

        OnScoreChanged?.Invoke(gameInfo.Score);
    }

    public void ResetScore()
    {
        gameInfo.Score = 0;

        OnScoreChanged?.Invoke(gameInfo.Score);
        CurrentLevel++;
    }

    public void IncreaseBulletsDestoryed()
    {
        bulletsFired++;
        CheckGameOver();
    }
    // Scoring system - Jordan Thomas


    public void ReduceTargetCount()
    {
        gameInfo.TargetsToHit--;
        CheckGameOver();
    }

    public void ReduceAmmoCount()
    {
        gameInfo.CurrentAmmoCount--;
    }

    private void CheckGameOver()
    {
        bool isGameOver = gameInfo.TargetsToHit <= 0 || bulletsFired >= gameInfo.TotalAmmoAmount;
        if (isGameOver)
        {
            IsGameOver = isGameOver;
            bool wonGame = gameInfo.TargetsToHit <= 0;
            OnGameOver?.Invoke(wonGame);
        }

    }


    // Helper function to initialize the singleton instance
    void InitializeSingleton()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
