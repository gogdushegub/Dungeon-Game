using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class WeaponController : MonoBehaviour
{
    public enum WeaponSlot { None, Crowbar, Pistol }

    [Header("Weapon Models (Children of Camera)")]
    [SerializeField] private GameObject crowbarObject;
    [SerializeField] private Animator crowbarAnimator;
    [SerializeField] private GameObject pistolObject;
    [SerializeField] private Animator pistolAnimator;

    [Header("Crowbar Settings")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private int crowbarDamage = 25;
    [SerializeField] private float crowbarRange = 2.5f;
    [SerializeField] private float crowbarCooldown = 0.5f;

    [Header("Pistol Settings")]
    [SerializeField] private int pistolDamage = 50;
    [SerializeField] private float pistolRange = 30f;
    [SerializeField] private float pistolCooldown = 0.35f;

    [Header("Audio")]
    [SerializeField] private AudioSource weaponAudioSource;
    [SerializeField] private AudioClip crowbarSwingClip;
    [SerializeField] private AudioClip pistolShootClip;
    [SerializeField] private AudioClip emptyClickClip;

    [Header("UI Toolkit (Optional)")]
    [SerializeField] private UIDocument hudDocument;

    private bool hasCrowbar = false;
    private bool hasPistol = false;
    private WeaponSlot activeSlot = WeaponSlot.None;

    private int currentAmmo = 0;
    private float nextAttackTime = 0f;
    private Label ammoLabel;
    private VisualElement crosshair;

    private void Start()
    {
        // Player starts empty-handed until picking up the crowbar
        EquipSlot(WeaponSlot.None);

        if (hudDocument != null)
        {
            ammoLabel = hudDocument.rootVisualElement.Q<Label>("ammo-label");
            crosshair = hudDocument.rootVisualElement.Q<VisualElement>("crosshair");
            UpdateAmmoUI();
        }
    }

    private void Update()
    {
        UpdateCrosshair();
    }

    // Bind to Attack action (Left Mouse Button) in Player Input
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (!context.performed || Time.time < nextAttackTime || activeSlot == WeaponSlot.None)
            return;

        if (activeSlot == WeaponSlot.Crowbar)
        {
            nextAttackTime = Time.time + crowbarCooldown;
            if (crowbarAnimator != null) crowbarAnimator.SetTrigger("Attack");

            // Crowbar sound
            if (weaponAudioSource != null && crowbarSwingClip != null)
                weaponAudioSource.PlayOneShot(crowbarSwingClip);

            PerformSphereCastAttack(crowbarRange, crowbarDamage, 0.35f);
        }
        else if (activeSlot == WeaponSlot.Pistol)
        {
            if (currentAmmo <= 0)
            {
                // Empty click sound (optional)
                if (weaponAudioSource != null && emptyClickClip != null)
                    weaponAudioSource.PlayOneShot(emptyClickClip);

                Debug.Log("[Weapons] Click! Out of ammo.");
                return;
            }

            nextAttackTime = Time.time + pistolCooldown;
            currentAmmo--;
            UpdateAmmoUI();

            if (pistolAnimator != null) pistolAnimator.SetTrigger("Shoot");

            // Pistol shot sound
            if (weaponAudioSource != null && pistolShootClip != null)
                weaponAudioSource.PlayOneShot(pistolShootClip);

            PerformSphereCastAttack(pistolRange, pistolDamage, 0.1f);
            Debug.Log($"[Weapons] Fired pistol. Remaining ammo: {currentAmmo}");
        }
    }

    // Bind to SwitchWeapon action (Q or 1/2 key) in Player Input
    public void OnSwitchWeapon(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        if (activeSlot == WeaponSlot.Crowbar && hasPistol)
            EquipSlot(WeaponSlot.Pistol);
        else if (activeSlot == WeaponSlot.Pistol && hasCrowbar)
            EquipSlot(WeaponSlot.Crowbar);
    }

    private void EquipSlot(WeaponSlot slot)
    {
        activeSlot = slot;
        if (crowbarObject != null) crowbarObject.SetActive(slot == WeaponSlot.Crowbar);
        if (pistolObject != null) pistolObject.SetActive(slot == WeaponSlot.Pistol);
        UpdateAmmoUI();
    }

    private void PerformSphereCastAttack(float range, int damage, float hitRadius)
    {
        if (cameraTransform == null) return;

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        if (Physics.SphereCast(ray, hitRadius, out RaycastHit hit, range, ~0, QueryTriggerInteraction.Ignore))
        {
            EnemyAI enemy = hit.collider.GetComponentInParent<EnemyAI>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }
    }

    private void UpdateCrosshair()
    {
        if (crosshair == null || cameraTransform == null) return;

        if (activeSlot == WeaponSlot.None)
        {
            crosshair.style.backgroundColor = new StyleColor(new Color(1f, 1f, 1f, 0.4f));
            crosshair.style.scale = new StyleScale(Vector2.one);
            return;
        }

        float range = activeSlot == WeaponSlot.Pistol ? pistolRange : crowbarRange;
        float radius = activeSlot == WeaponSlot.Pistol ? 0.1f : 0.35f;
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);

        bool targetInSight = Physics.SphereCast(ray, radius, out RaycastHit hit, range, ~0, QueryTriggerInteraction.Ignore)
                             && hit.collider.GetComponentInParent<EnemyAI>() != null;

        crosshair.style.backgroundColor = targetInSight
            ? new StyleColor(new Color(0.85f, 0.17f, 0.17f, 1f))
            : new StyleColor(new Color(1f, 1f, 1f, 0.6f));
        crosshair.style.scale = targetInSight
            ? new StyleScale(new Vector2(1.4f, 1.4f))
            : new StyleScale(Vector2.one);
    }

    // Called when picking up the crowbar at the start of the level
    public void UnlockCrowbar()
    {
        hasCrowbar = true;
        EquipSlot(WeaponSlot.Crowbar);
        Debug.Log("[Weapons] Crowbar acquired and equipped!");
    }

    // Called when picking up the pistol later in the factory
    public void UnlockPistol(int startingAmmo)
    {
        hasPistol = true;
        currentAmmo += startingAmmo;
        EquipSlot(WeaponSlot.Pistol);
        Debug.Log($"[Weapons] Pistol acquired! Ammo: {currentAmmo}");
    }

    // Called when picking up ammo boxes
    public void AddAmmo(int amount)
    {
        currentAmmo += amount;
        UpdateAmmoUI();
        Debug.Log($"[Weapons] Picked up +{amount} ammo. Total: {currentAmmo}");
    }

    private void UpdateAmmoUI()
    {
        if (ammoLabel == null) return;
        ammoLabel.style.display = hasPistol ? DisplayStyle.Flex : DisplayStyle.None;
        ammoLabel.text = $"AMMO: {currentAmmo}";
    }
}