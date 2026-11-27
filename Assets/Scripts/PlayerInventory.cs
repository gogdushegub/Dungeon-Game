using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private UIDocument hudDocument;
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private PlayerHealth playerHealth;

    private int collectedItems = 0;
    private Label counterLabel;
    private CollectableItem nearbyItem;

    private void Start()
    {
        if (hudDocument != null)
        {
            counterLabel = hudDocument.rootVisualElement.Q<Label>("collectables-label");
            UpdateCounterUI();
        }
    }

    // Привязать к событию Interact (кнопка E) в Player Input
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!context.performed || nearbyItem == null) return;

        nearbyItem.Collect(this, weaponController, playerHealth);
        nearbyItem = null;
    }

    public void AddCollectable(int amount)
    {
        collectedItems += amount;
        UpdateCounterUI();
    }

    private void UpdateCounterUI()
    {
        if (counterLabel != null)
            counterLabel.text = $"SAMPLES: {collectedItems}";
    }

    public void SetNearbyItem(CollectableItem item) => nearbyItem = item;
    public void ClearNearbyItem(CollectableItem item)
    {
        if (nearbyItem == item) nearbyItem = null;
    }
}