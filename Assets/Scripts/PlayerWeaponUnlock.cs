using UnityEngine;

public class PlayerWeaponUnlock : MonoBehaviour
{
    [Header("Weapon Objects in Player's Hand")]
    [SerializeField] private GameObject handCrowbarObject;
    [SerializeField] private GameObject handPistolObject;

    private bool hasCrowbar = false;
    private bool hasPistol = false;

    private void Start()
    {
        // Hide both weapons in hand at the start of the game
        if (handCrowbarObject != null)
            handCrowbarObject.SetActive(false);

        if (handPistolObject != null)
            handPistolObject.SetActive(false);
    }

    // Call this when picking up ItemType.Crowbar
    public void UnlockCrowbar()
    {
        hasCrowbar = true;
        EquipCrowbar();
        Debug.Log("[Weapons] Crowbar unlocked and equipped!");
    }

    // Call this when picking up ItemType.Pistol
    public void UnlockPistol()
    {
        hasPistol = true;
        EquipPistol();
        Debug.Log("[Weapons] Pistol unlocked and equipped!");
    }

    private void Update()
    {
        // Switch between unlocked weapons using keys 1 and 2
        if (Input.GetKeyDown(KeyCode.Alpha1) && hasCrowbar)
        {
            EquipCrowbar();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) && hasPistol)
        {
            EquipPistol();
        }
    }

    private void EquipCrowbar()
    {
        if (handCrowbarObject != null) handCrowbarObject.SetActive(true);
        if (handPistolObject != null) handPistolObject.SetActive(false);
    }

    private void EquipPistol()
    {
        if (handPistolObject != null) handPistolObject.SetActive(true);
        if (handCrowbarObject != null) handCrowbarObject.SetActive(false);
    }
}