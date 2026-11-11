using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public enum UIScreenType
{
    Type_Pause,
    Type_Win,
    Type_Lose,
    Type_None,
}

public class UIManager : MonoBehaviour
{

    [Header("Level HUD Config")]
    [SerializeField] private PanelRenderer gameInfoUI;
    [SerializeField] private PanelRenderer pause_playUI;

    [Space]
    [Header("UI Screens Config")]
    [SerializeField] private UIScreenType currentScreenType = UIScreenType.Type_None;
    [SerializeField] private PanelRenderer pauseScreen;
    [SerializeField] private PanelRenderer winScreen;
    [SerializeField] private PanelRenderer loseScreen;

    [Space]
    [Header("Debug Config")]
    [SerializeField] private bool EnableDebugKeyboard = true;

    private GameManager_UI gameManager;

    void Start()
    {
        // Disable all UI screens at the start of the game
        pauseScreen.gameObject.SetActive(false);
        winScreen.gameObject.SetActive(false);
        loseScreen.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        StartCoroutine(SubscribeToGameManagerEvents());
    }

    private IEnumerator SubscribeToGameManagerEvents()
    {
        yield return new WaitUntil(() => GameManager_UI.Instance != null);
        gameManager = GameManager_UI.Instance;
        gameManager.OnGameOver += HandleGameOver;
        if (PauseManager.Instance != null)
        {
            PauseManager.Instance.OnIsPausedChanged += HandlePauseStateChanged;
        }
    }

    void Update()
    {
        if (!EnableDebugKeyboard) return;

        if (Input.GetKeyDown(KeyCode.P))
        {
            ChangeUIScreen(UIScreenType.Type_Pause);
            // Pause the game
            PauseManager.Instance.SetPaused(true);
        }
        if (Input.GetKeyDown(KeyCode.W))
        {
            ChangeUIScreen(UIScreenType.Type_Win);
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            ChangeUIScreen(UIScreenType.Type_Lose);
        }
        if (Input.GetKeyDown(KeyCode.N))
        {
            ChangeUIScreen(UIScreenType.Type_None);
            PauseManager.Instance.SetPaused(false);
        }
    }

    private void OnDisable()
    {
        gameManager.OnGameOver -= HandleGameOver;
    }

    private void HandleGameOver(bool wonGame)
    {
        UIScreenType newScreenType = wonGame ? UIScreenType.Type_Win : UIScreenType.Type_Lose;
        ChangeUIScreen(newScreenType);
    }

    private void HandlePauseStateChanged(bool isPaused)
    {
        if (isPaused)
        {
            ChangeUIScreen(UIScreenType.Type_Pause);
        }
        else
        {
            ChangeUIScreen(UIScreenType.Type_None);
        }
    }

    public void ChangeUIScreen(UIScreenType newScreenType)
    {
        // Disable the current screen
        if (currentScreenType == UIScreenType.Type_Win || currentScreenType == UIScreenType.Type_Lose) return;
        bool isTypePauseScreen = newScreenType == UIScreenType.Type_Pause;
        bool isTypeWinScreen = newScreenType == UIScreenType.Type_Win;
        bool isTypeLoseScreen = newScreenType == UIScreenType.Type_Lose;

        pauseScreen.gameObject.SetActive(isTypePauseScreen);
        winScreen.gameObject.SetActive(isTypeWinScreen);
        loseScreen.gameObject.SetActive(isTypeLoseScreen);

        currentScreenType = newScreenType;
    }
}