using UnityEngine;

// Player health: takes damage from enemies, can be healed, updates the HUD bar.
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private GameUI gameUI;
    [SerializeField] private AudioClip damageSound, deathSound;

    private int health;
    private AudioSource audioSource;

    void Start()
    {
        health = maxHealth;
        audioSource = GetComponent<AudioSource>();
        if (gameUI != null) gameUI.UpdateHealthBar(health, maxHealth);
    }

    // Called by EnemyAI when it attacks
    public void TakeDamage(int amount)
    {
        if (health <= 0) return;

        health = Mathf.Max(health - amount, 0);
        if (gameUI != null) gameUI.UpdateHealthBar(health, maxHealth);
        PlaySound(health > 0 ? damageSound : deathSound);

        if (health == 0) Debug.Log("[Health] Player died"); // game over screen goes here
    }

    // Call this from a health pickup (e.g., CollectableItem with ItemType.Medkit)
    public void Heal(int amount)
    {
        if (health <= 0) return;

        health = Mathf.Min(health + amount, maxHealth);
        if (gameUI != null) gameUI.UpdateHealthBar(health, maxHealth);
        Debug.Log($"[Health] Healed +{amount} HP. Current HP: {health}/{maxHealth}");
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource && clip) audioSource.PlayOneShot(clip);
    }
}