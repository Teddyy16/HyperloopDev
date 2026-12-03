using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

[RequireComponent(typeof(UIDocument))]
public class MainScript : MonoBehaviour
{   
    [SerializeField] private List<GameObject> objectsToToggle;
    private Button startButton;
    private Button quitButton;

    private void OnEnable()
    {
        SetObjectsActive(true);

        var root = GetComponent<UIDocument>().rootVisualElement;
        startButton = root.Q<Button>("startButton");
        quitButton = root.Q<Button>("quitButton");

        if (startButton == null)
        {
            Debug.LogError("Could not find a Button named 'startButton' in the UI Document.");
            return;
        }
        if (quitButton == null)
        {
            Debug.LogError("Could not find a Button named 'quitButton' in the UI Document.");
            return;
        }

        quitButton.clicked += QuitButtonClicked;
        startButton.clicked += StartButtonClicked;
    }

    private void OnDisable()
    {
        SetObjectsActive(false);

        if (startButton != null)
            startButton.clicked -= StartButtonClicked;
        if (quitButton != null)
            quitButton.clicked -= QuitButtonClicked;
    }

private void SetObjectsActive(bool state)
    {
        Debug.Log("object active = " +state);
        if (objectsToToggle == null) return;

        foreach (var obj in objectsToToggle)
        {
            if (obj != null)
                obj.SetActive(!state);
        }
    }

    private void StartButtonClicked()
    {
        Debug.Log("Start button clicked");
    }

    private void QuitButtonClicked()
    {
        Debug.Log("Quit button clicked");
    }
}