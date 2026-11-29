using UnityEngine;

public class PistolController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator pistolAnimator;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Camera playerCamera;

    [Header("Shooting Settings")]
    [SerializeField] private string fireTriggerName = "Fire";
    [SerializeField] private float fireCooldown = 0.35f;
    [SerializeField] private int currentAmmo = 12;
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip emptyClickSound;

    private float nextFireTime = 0f;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    private void Update()
    {
        // Left Mouse Button to shoot
        if (Input.GetButtonDown("Fire1") && Time.time >= nextFireTime)
        {
            TryShoot();
        }
    }

    private void TryShoot()
    {
        if (currentAmmo <= 0)
        {
            if (audioSource && emptyClickSound)
                audioSource.PlayOneShot(emptyClickSound);
            Debug.Log("[Pistol] Out of ammo!");
            return;
        }

        nextFireTime = Time.time + fireCooldown;
        currentAmmo--;

        // 1. Trigger the shoot animation in Animator
        if (pistolAnimator != null)
            pistolAnimator.SetTrigger(fireTriggerName);

        // 2. Play gunshot audio
        if (audioSource && shootSound)
            audioSource.PlayOneShot(shootSound);

        // 3. Calculate aim direction from center of camera so shots hit the crosshair
        Vector3 shootDirection = muzzlePoint.forward;
        if (playerCamera != null)
        {
            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            Vector3 targetPoint = Physics.Raycast(ray, out RaycastHit hit, 100f)
                ? hit.point
                : ray.GetPoint(100f);

            shootDirection = (targetPoint - muzzlePoint.position).normalized;
        }

        // 4. Spawn the bullet prefab at the muzzle position
        if (bulletPrefab != null && muzzlePoint != null)
        {
            Instantiate(bulletPrefab, muzzlePoint.position, Quaternion.LookRotation(shootDirection));
        }

        Debug.Log($"[Pistol] Fired! Ammo left: {currentAmmo}");
    }

    // Call this when player picks up Ammo boxes
    public void AddAmmo(int amount)
    {
        currentAmmo += amount;
        Debug.Log($"[Pistol] Added +{amount} ammo. Total: {currentAmmo}");
    }
}