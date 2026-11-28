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
        gameUI.UpdateHealthBar(health, maxHealth);
    }

    // Called by EnemyAI when it attacks
    public void TakeDamage(int amount)
    {
        if (health <= 0) return;

        health = Mathf.Max(health - amount, 0);
        gameUI.UpdateHealthBar(health, maxHealth);
        PlaySound(health > 0 ? damageSound : deathSound);

        if (health == 0) Debug.Log("Player died"); // game over screen goes here
    }

    // Call this from a health pickup
    public void Heal(int amount)
    {
        health = Mathf.Min(health + amount, maxHealth);
        gameUI.UpdateHealthBar(health, maxHealth);
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource && clip) audioSource.PlayOneShot(clip);
    }
}