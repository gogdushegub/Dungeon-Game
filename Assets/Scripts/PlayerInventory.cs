using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerInventory : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UIDocument hudDocument;
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Settings")]
    [Tooltip("Include points from enemy kills in the total score")]
    [SerializeField] private bool includeEnemyKillsInScore = true;

    private int totalItemsCount = 0;
    private int totalScore = 0;
    private Label scoreLabel;
    private CollectableItem nearbyItem;

    public int TotalScore => totalScore;
    public int TotalItemsCount => totalItemsCount;

    private void OnEnable()
    {
        if (includeEnemyKillsInScore)
            EnemyAI.OnEnemyKilled += AddScore;
    }

    private void OnDisable()
    {
        if (includeEnemyKillsInScore)
            EnemyAI.OnEnemyKilled -= AddScore;
    }

    private void Start()
    {
        if (hudDocument != null)
        {
            // UI teammate should name the score Label "collectables-label" in UI Builder
            scoreLabel = hudDocument.rootVisualElement.Q<Label>("collectables-label");
            UpdateUI();
        }
    }

    // Bind to the Interact action (E key) in Player Input
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!context.performed || nearbyItem == null) return;

        nearbyItem.Collect(this, weaponController, playerHealth);
        nearbyItem = null;
    }

    public void AddCollectable(string itemName, int value)
    {
        totalItemsCount++;
        totalScore += value;
        Debug.Log($"[Inventory] Collected: {itemName} (+{value} pts). Total items: {totalItemsCount}, Total score: {totalScore}");
        UpdateUI();
    }

    public void AddScore(int value)
    {
        totalScore += value;
        Debug.Log($"[Score] +{value} pts. Total score: {totalScore}");
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreLabel != null)
            scoreLabel.text = $"SCORE: {totalScore} ({totalItemsCount})";
    }

    public void SetNearbyItem(CollectableItem item)
    {
        nearbyItem = item;
        Debug.Log($"[Prompt] Press [E] to pick up: {item.ItemName}");
    }

    public void ClearNearbyItem(CollectableItem item)
    {
        if (nearbyItem == item) nearbyItem = null;
    }
}