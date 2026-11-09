using System;
using UnityEngine;

public class GameManager_UI : MonoBehaviour
{
    public static GameManager_UI Instance { get; private set; }
    public bool IsGameOver { get; private set; } = false;
    public int CurrentLevel { get; private set; } = 1;

    [SerializeField] private SO_GameInfo gameInfo;

    int bulletsFired = 0;
    bool wonGame = false;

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
        gameInfo.TargetsToHit = numberOfTargets;
    }

    // Test Input for GameManager
    void Update()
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

    public void UpdateCurrentAmmoAmount(int newAmount)
    {
        gameInfo.CurrentAmmoCount = newAmount;
    }

    public void IncreaseBulletsFire()
    {
        bulletsFired++;
        CheckGameOver();
    }

    public void ChangeAmmoType(ShotType newType)
    {
        gameInfo.CurrentType = newType;
    }

    public void UpdatedTotalAmmoAmount(int amount)
    {
        gameInfo.TotalAmmoAmount = amount;
    }


    private void CheckGameOver()
    {
        bool isGameOver = gameInfo.TargetsToHit <= 0 || bulletsFired >= gameInfo.TotalAmmoAmount;
        if (isGameOver)
        {
            IsGameOver = true;
            wonGame = gameInfo.TargetsToHit <= 0;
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
