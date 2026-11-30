using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameScene = "SampleScene";

    private VisualElement menuPanel, creditsPanel;

    void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        menuPanel = root.Q("menu-panel");
        creditsPanel = root.Q("credits-panel");

        root.Q<Button>("start-button").clicked += () => SceneManager.LoadScene(gameScene);
        root.Q<Button>("credits-button").clicked += () => ShowCredits(true);
        root.Q<Button>("back-button").clicked += () => ShowCredits(false);
        root.Q<Button>("quit-button").clicked += Application.Quit;

        ShowCredits(false);
    }

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void ShowCredits(bool show)
    {
        menuPanel.style.display = show ? DisplayStyle.None : DisplayStyle.Flex;
        creditsPanel.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
    }
}