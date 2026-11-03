using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class ButtonController : MonoBehaviour
{
    [SerializeField] private PanelRenderer ui;
    [SerializeField] private string ButtonName;
    [SerializeField] UnityEvent OnButtonClicked_Event;

    private void OnEnable()
    {
        if (ui == null)
        {
            ui = GetComponent<PanelRenderer>();
        }

        ui?.RegisterUIReloadCallback(OnUIReload);
    }

    private void OnUIReload(PanelRenderer panelRenderer, VisualElement visualElement, int version)
    {
        Button buttonPressed = visualElement.Q<Button>(ButtonName);
        buttonPressed?.RegisterCallback<ClickEvent>(OnButtonClicked);

    }

    void OnButtonClicked(ClickEvent evt)
    {
        OnButtonClicked_Event?.Invoke();
    }
}
