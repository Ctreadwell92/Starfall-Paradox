using UnityEngine;
using UnityEngine.UIElements;

public class MainMenuController : MonoBehaviour
{
    public VisualElement ui;

    public Button playButton;
    public Button optionsButton;
    public Button exitButton;

    private int counter = 0;

    private void Awake()
    {
        ui = GetComponent<UIDocument>().rootVisualElement;
    }

    private void OnEnable()
    {
        playButton = ui.Q<Button>("PlayButton");
        //playButton.clicked += OnPlayButtonClicked;
        playButton.RegisterCallback<ClickEvent>(OnPlayButtonClicked);

        optionsButton = ui.Q<Button>("OptionsButton");
        optionsButton.RegisterCallback<ClickEvent, int>(OnOptionsButtonClicked, counter);

        exitButton = ui.Q<Button>("ExitButton");
        exitButton.clicked += OnExitButtonClicked;
    }

    void OnPlayButtonClicked(ClickEvent evt)
    {
        Debug.Log("Play button clicked");
        // Load the game scene or start the game
    }

    void OnOptionsButtonClicked(ClickEvent evt, int count)
    {
        Debug.Log("The options button was clicked " + count + " times. The counter is " + counter);
        counter++;
        // Open the options menu
    }

    void OnExitButtonClicked()
    {
        Debug.Log("Exit button clicked");
        // Exit the game
        Application.Quit();
    }
}
