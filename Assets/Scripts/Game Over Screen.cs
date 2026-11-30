using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameOverScreen : MonoBehaviour
{
    [SerializeField] private InputActionReference restartAction;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private float pulseSpeed = 3f;

    private VisualElement deathScreen;
    private Label restartLabel;
    private bool dead;

    void Awake()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        deathScreen = root.Q("death-screen");
        restartLabel = root.Q<Label>("restart-label");
        deathScreen.style.display = DisplayStyle.None;
    }

    void OnEnable()
    {
        PlayerHealth.OnPlayerDied += ShowDeathScreen;
        restartAction.action.performed += OnRestart;
    }

    void OnDisable()
    {
        PlayerHealth.OnPlayerDied -= ShowDeathScreen;
        restartAction.action.performed -= OnRestart;
    }

    void Update()
    {
        if (!dead) return;

        float t = (Mathf.Sin(Time.unscaledTime * pulseSpeed) + 1f) / 2f;
        restartLabel.style.opacity = Mathf.Lerp(0.3f, 1f, t);
        restartLabel.style.scale = new StyleScale(new Scale(Vector3.one * Mathf.Lerp(0.95f, 1.1f, t)));
    }

    void ShowDeathScreen()
    {
        dead = true;
        deathScreen.style.display = DisplayStyle.Flex;
        Time.timeScale = 0f;

        playerInput.DeactivateInput();
        restartAction.action.Enable();
        if (TryGetComponent(out PauseController pause)) pause.enabled = false;
    }

    void OnRestart(InputAction.CallbackContext _)
    {
        if (!dead) return;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}