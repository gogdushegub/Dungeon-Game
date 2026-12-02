using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class VictoryScreenController : MonoBehaviour
{
    private UIDocument uiDocument;
    private VisualElement root;
    private Label scoreLabel;
    private Button restartButton;
    private Button quitButton;

    private void Awake()
    {
        uiDocument = GetComponent<UIDocument>();
        root = uiDocument.rootVisualElement;

        // Скрываем экран победы при старте уровня
        root.style.display = DisplayStyle.None;

        // Находим элементы по их Name из UI Builder
        scoreLabel = root.Q<Label>("ScoreLabel");
        restartButton = root.Q<Button>("RestartButton");
        quitButton = root.Q<Button>("QuitButton");

        if (restartButton != null)
            restartButton.clicked += RestartGame;

        if (quitButton != null)
            quitButton.clicked += QuitGame;
    }

    public void ShowVictory()
    {
        // Пробуем автоматически взять очки из PlayerInventory
        int finalScore = 0;
        PlayerInventory inv = FindFirstObjectByType<PlayerInventory>();
        if (inv != null)
        {
            // Если в PlayerInventory есть публичное свойство Score (или totalScore), подставь его сюда:
            // finalScore = inv.Score;
        }

        if (scoreLabel != null)
            scoreLabel.text = $"FINAL SCORE: {finalScore}";

        // Показываем UI, ставим игру на паузу и освобождаем курсор мыши
        root.style.display = DisplayStyle.Flex;
        Time.timeScale = 0f;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
    }

    private void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void QuitGame()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}