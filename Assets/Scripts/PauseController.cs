using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public class PauseController : MonoBehaviour
{
    [SerializeField] private InputActionReference pauseAction;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private Texture2D pauseImage, playImage;

    private VisualElement button;
    private bool paused;

    void Awake()
    {
        button = GetComponent<UIDocument>().rootVisualElement.Q("pause-button");
        button.RegisterCallback<ClickEvent>(_ => TogglePause());
    }

    void OnEnable()
    {
        pauseAction.action.Enable();
        pauseAction.action.performed += OnPause;
    }

    void OnDisable() => pauseAction.action.performed -= OnPause;

    void OnPause(InputAction.CallbackContext _) => TogglePause();

    void TogglePause()
    {
        paused = !paused;
        Time.timeScale = paused ? 0f : 1f;
        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;

        if (paused) playerInput.DeactivateInput();
        else playerInput.ActivateInput();
        pauseAction.action.Enable();

        button.style.backgroundImage = paused ? playImage : pauseImage;
    }
}