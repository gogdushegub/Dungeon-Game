using UnityEngine;

public class CollectableItem : MonoBehaviour
{
    public enum ItemType { Valuable, Crowbar, Pistol, Ammo, Medkit }

    [Header("Item Configuration")]
    [SerializeField] private string itemName = "Radioactive Sample";
    [SerializeField] private ItemType itemType = ItemType.Valuable;
    [Tooltip("Score/price for Valuable, bullet count for Pistol/Ammo, or HP for Medkit")]
    [SerializeField] private int value = 50;

    [Header("Visual & Audio Polish")]
    [SerializeField] private AudioClip pickupSound;
    [Tooltip("Set to 0 for static world props like a crowbar leaning against a wall")]
    [SerializeField] private float rotateSpeed = 45f;

    public string ItemName => itemName;
    public int Value => value;

    private void Update()
    {
        if (rotateSpeed > 0f)
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out PlayerInventory inv))
            inv.SetNearbyItem(this);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out PlayerInventory inv))
            inv.ClearNearbyItem(this);
    }

    public void Collect(PlayerInventory inv, WeaponController weapons, PlayerHealth health)
    {
        switch (itemType)
        {
            case ItemType.Valuable:
                inv.AddCollectable(itemName, value);
                break;

            case ItemType.Crowbar:
                if (weapons != null)
                {
                    var weaponUnlockCrowbar = weapons.GetComponent<PlayerWeaponUnlock>();
                    if (weaponUnlockCrowbar != null)
                        weaponUnlockCrowbar.UnlockCrowbar();
                }
                break;

            case ItemType.Pistol:
                if (weapons != null)
                {
                    var weaponUnlockPistol = weapons.GetComponent<PlayerWeaponUnlock>();
                    if (weaponUnlockPistol != null)
                        weaponUnlockPistol.UnlockPistol();
                }
                break;

            case ItemType.Ammo:
                if (weapons != null) weapons.AddAmmo(value);
                break;

            case ItemType.Medkit:
                if (health != null) health.Heal(value);
                break;
        }

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        Destroy(gameObject);
    }
}