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

        GetCurrentAmmoCount();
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


    // SCORING SYSTEM - Jordan Thomas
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


    public void ReduceTargetCount()
    {
        gameInfo.TargetsToHit--;
        CheckGameOver();
    }

    public void ReduceAmmoCount()
    {
        gameInfo.CurrentAmmoCount--;
    }

    private void LateUpdate()
    {
        CheckGameOver();
    }

    private void CheckGameOver()
    {
        if (IsGameOver)
            return;

        // Victory
        if (gameInfo.TargetsToHit <= 0)
        {
            IsGameOver = true;
            OnGameOver?.Invoke(true);
            return;
        }

        // Check remaining ammunition.
        if (AmmoManager.Instance == null)
            return;

        if (AmmoManager.Instance.GetRemainingAmmoCount() > 0)
            return;

        // Wait until ALL projectiles are gone.
        if (FindObjectsByType<ProjectileBase>().Length > 0)
            return;

        // Defeat
        IsGameOver = true;
        OnGameOver?.Invoke(false);
    }

    // Helper function to initialize the singleton instance - Treadwell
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

    void GetCurrentAmmoCount()
    {
        if (AmmoManager.Instance == null) return;
        gameInfo.TotalAmmoAmount = AmmoManager.Instance.GetTotalAmmoCount();
    }
}
