using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class TitleScreenController : MonoBehaviour
{
    [SerializeField] private PanelRenderer ui;

    [SerializeField] UnityEvent startGameEvent;

    private void Awake()
    {
        ui = GetComponent<PanelRenderer>();
        ui?.RegisterUIReloadCallback(OnUIReload);
    }

    private void OnUIReload(PanelRenderer panelRenderer, VisualElement visualElement, int version)
    {
        Button playButton = visualElement.Q<Button>("StartButton");
        //playButton.clicked += OnPlayButtonClicked;
        playButton?.RegisterCallback<ClickEvent>(OnPlayButtonClicked);

        Button exitButton = visualElement.Q<Button>("ExitButton");
        exitButton?.RegisterCallback<ClickEvent>(OnExitButtonClicked);
        //exitButton.clicked += OnExitButtonClicked;
    }

    void OnPlayButtonClicked(ClickEvent evt)
    {
        Debug.Log("Play button clicked");
        startGameEvent?.Invoke();
    }

    void OnExitButtonClicked(ClickEvent evt)
    {
        Debug.Log("Exit button clicked");
        // Exit the game
        Application.Quit();
    }

    private void OnDestroy()
    {
        if (ui != null)
        {
            ui.UnregisterUIReloadCallback(OnUIReload);
        }
    }
}
