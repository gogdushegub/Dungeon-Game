using UnityEngine;

public class CollectableItem : MonoBehaviour
{
    public enum ItemType { Sample, Pistol, Ammo, Medkit }

    [SerializeField] private ItemType itemType = ItemType.Sample;
    [SerializeField] private int amount = 1; // кол-во образцов, патронов или HP

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out PlayerInventory inv))
        {
            inv.SetNearbyItem(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out PlayerInventory inv))
        {
            inv.ClearNearbyItem(this);
        }
    }

    public void Collect(PlayerInventory inv, WeaponController weapons, PlayerHealth health)
    {
        switch (itemType)
        {
            case ItemType.Sample:
                inv.AddCollectable(amount);
                break;
            case ItemType.Pistol:
                if (weapons != null) weapons.UnlockPistol(amount);
                break;
            case ItemType.Ammo:
                if (weapons != null) weapons.AddAmmo(amount);
                break;
            case ItemType.Medkit:
                if (health != null) health.Heal(amount);
                break;
        }

        Destroy(gameObject);
    }
}