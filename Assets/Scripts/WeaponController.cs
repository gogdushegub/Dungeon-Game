using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class WeaponController : MonoBehaviour
{
    [Header("Weapon Models (Children of Camera)")]
    [SerializeField] private GameObject meleeWeaponObject;
    [SerializeField] private Animator meleeAnimator;
    [SerializeField] private GameObject pistolWeaponObject;

    [Header("Combat Settings")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private int meleeDamage = 25;
    [SerializeField] private float meleeRange = 2.5f;
    [SerializeField] private float meleeCooldown = 0.5f;

    [SerializeField] private int pistolDamage = 50;
    [SerializeField] private float pistolRange = 30f;
    [SerializeField] private float pistolCooldown = 0.35f;

    [Header("UI Toolkit (Optional)")]
    [SerializeField] private UIDocument hudDocument;

    private VisualElement crosshair;
    private bool hasPistol = false;
    private bool usingPistol = false;
    private int currentAmmo = 0;
    private float nextAttackTime = 0f;
    private Label ammoLabel;

    private void Start()
    {
        // На старте пистолет спрятан, в руках только меч/топор
        if (meleeWeaponObject) meleeWeaponObject.SetActive(true);
        if (pistolWeaponObject) pistolWeaponObject.SetActive(false);

        if (hudDocument != null)
        {
            crosshair = hudDocument.rootVisualElement.Q<VisualElement>("crosshair");
            ammoLabel = hudDocument.rootVisualElement.Q<Label>("ammo-label");
            UpdateAmmoUI();
        }
    }

    private void Update()
    {
        if (crosshair == null || cameraTransform == null) return;

        float currentRange = usingPistol ? pistolRange : meleeRange;
        float hitRadius = usingPistol ? 0.1f : 0.35f;
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);

        bool targetInSight = Physics.SphereCast(ray, hitRadius, out RaycastHit hit, currentRange, ~0, QueryTriggerInteraction.Ignore)
                             && hit.collider.GetComponentInParent<EnemyAI>() != null;

        // Красный цвет + лёгкое увеличение, когда враг в зоне удара/выстрела
        crosshair.style.backgroundColor = targetInSight
            ? new StyleColor(new Color(0.85f, 0.17f, 0.17f, 1f))
            : new StyleColor(new Color(1f, 1f, 1f, 0.6f));
        crosshair.style.scale = targetInSight
            ? new StyleScale(new Vector2(1.4f, 1.4f))
            : new StyleScale(Vector2.one);
    }

    // Привязать к событию Attack в Player Input
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (!context.performed || Time.time < nextAttackTime) return;

        if (usingPistol)
        {
            if (currentAmmo <= 0) return; // нет патронов
            nextAttackTime = Time.time + pistolCooldown;
            currentAmmo--;
            UpdateAmmoUI();
            PerformRaycastAttack(pistolRange, pistolDamage);
        }
        else
        {
            nextAttackTime = Time.time + meleeCooldown;
            if (meleeAnimator != null) meleeAnimator.SetTrigger("Attack");
            PerformRaycastAttack(meleeRange, meleeDamage);
        }
    }

    // Привязать к событию SwitchWeapon в Player Input
    public void OnSwitchWeapon(InputAction.CallbackContext context)
    {
        if (!context.performed || !hasPistol) return;

        usingPistol = !usingPistol;
        if (meleeWeaponObject) meleeWeaponObject.SetActive(!usingPistol);
        if (pistolWeaponObject) pistolWeaponObject.SetActive(usingPistol);
        UpdateAmmoUI();
    }

    private void PerformRaycastAttack(float range, int damage)
    {
        // Луч строго из геометрического центра экрана
        Camera cam = cameraTransform.GetComponent<Camera>();
        Ray ray = cam != null
            ? cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f))
            : new Ray(cameraTransform.position, cameraTransform.forward);

        // Для меча радиус 0.35м (широкий взмах), для пистолета 0.1м (точная пуля)
        float hitRadius = usingPistol ? 0.1f : 0.35f;

        if (Physics.SphereCast(ray, hitRadius, out RaycastHit hit, range, ~0, QueryTriggerInteraction.Ignore))
        {
            EnemyAI enemy = hit.collider.GetComponentInParent<EnemyAI>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }
    }

    // Вызывается при подборе пистолета или патронов
    public void UnlockPistol(int startAmmo)
    {
        hasPistol = true;
        currentAmmo += startAmmo;

        // Автоматически достаём пистолет при первом подборе
        usingPistol = true;
        if (meleeWeaponObject) meleeWeaponObject.SetActive(false);
        if (pistolWeaponObject) pistolWeaponObject.SetActive(true);
        UpdateAmmoUI();
    }

    public void AddAmmo(int amount)
    {
        currentAmmo += amount;
        UpdateAmmoUI();
    }

    private void UpdateAmmoUI()
    {
        if (ammoLabel == null) return;
        ammoLabel.style.display = hasPistol ? DisplayStyle.Flex : DisplayStyle.None;
        ammoLabel.text = $"AMMO: {currentAmmo}";
    }
}