using UnityEngine;

public class PlayerWeaponUnlock : MonoBehaviour
{
    [Header("Weapon Objects in Player's Hand")]
    [SerializeField] private GameObject handCrowbarObject;
    [SerializeField] private GameObject handPistolObject;

    [Header("References")]
    [SerializeField] private WeaponController weaponController;

    private bool hasCrowbar = false;
    private bool hasPistol = false;

    private void Awake()
    {
        if (weaponController == null)
            weaponController = GetComponentInParent<WeaponController>();
    }

    private void Start()
    {
        if (handCrowbarObject != null) handCrowbarObject.SetActive(false);
        if (handPistolObject != null) handPistolObject.SetActive(false);
    }

    public void UnlockCrowbar()
    {
        hasCrowbar = true;
        EquipCrowbar();
        Debug.Log("[Weapons] Crowbar unlocked and equipped!");
    }

    public void UnlockPistol()
    {
        hasPistol = true;
        EquipPistol();
        Debug.Log("[Weapons] Pistol unlocked and equipped!");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) && hasCrowbar)
            EquipCrowbar();
        else if (Input.GetKeyDown(KeyCode.Alpha2) && hasPistol)
            EquipPistol();
    }

    private void EquipCrowbar()
    {
        if (handCrowbarObject != null) handCrowbarObject.SetActive(true);
        if (handPistolObject != null) handPistolObject.SetActive(false);

        // Notify WeaponController that the crowbar is now the active weapon
        if (weaponController != null)
            weaponController.SendMessage("EquipCrowbar", SendMessageOptions.DontRequireReceiver);
    }

    private void EquipPistol()
    {
        if (handPistolObject != null) handPistolObject.SetActive(true);
        if (handCrowbarObject != null) handCrowbarObject.SetActive(false);

        if (weaponController != null)
            weaponController.SendMessage("EquipPistol", SendMessageOptions.DontRequireReceiver);
    }
}