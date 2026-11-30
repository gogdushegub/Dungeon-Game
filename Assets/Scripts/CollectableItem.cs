using System;
using UnityEngine;

public class CollectableItem : MonoBehaviour
{
    public enum ItemType { Valuable, Crowbar, Pistol, Ammo, Medkit }

    public static int ValuablesLeft { get; private set; }
    public static event Action OnValuablesChanged;
    public static event Action<int> OnValuableCollected;

    [Header("Item Configuration")]
    [SerializeField] private string itemName = "Radioactive Sample";
    [SerializeField] private ItemType itemType = ItemType.Valuable;
    [SerializeField] private int value = 50;

    [Header("Visual & Audio Polish")]
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private float rotateSpeed = 45f;

    public string ItemName => itemName;
    public int Value => value;

    void OnEnable() => ChangeCount(1);
    void OnDisable() => ChangeCount(-1);

    void ChangeCount(int amount)
    {
        if (itemType != ItemType.Valuable) return;
        ValuablesLeft += amount;
        OnValuablesChanged?.Invoke();
    }

    void Update() => transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerInventory inv)) inv.SetNearbyItem(this);
    }

    void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out PlayerInventory inv)) inv.ClearNearbyItem(this);
    }

    public void Collect(PlayerInventory inv, WeaponController weapons, PlayerHealth health)
    {
        PlayerWeaponUnlock unlock = weapons ? weapons.GetComponent<PlayerWeaponUnlock>() : null;

        switch (itemType)
        {
            case ItemType.Valuable:
                inv.AddCollectable(itemName, value);
                OnValuableCollected?.Invoke(value);
                break;
            case ItemType.Crowbar:
                if (weapons != null)
                    weapons.UnlockCrowbar();
                break;

            case ItemType.Pistol:
                if (weapons != null)
                    weapons.UnlockPistol(value > 0 ? value : 12);
                break;
            case ItemType.Ammo: if (weapons) weapons.AddAmmo(value); break;
            case ItemType.Medkit: if (health) health.Heal(value); break;
        }

        if (pickupSound) AudioSource.PlayClipAtPoint(pickupSound, transform.position);
        Destroy(gameObject);
    }
}