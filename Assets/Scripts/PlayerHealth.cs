using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static event Action OnPlayerDied;

    [SerializeField] private int maxHealth = 100;
    [SerializeField] private GameUI gameUI;
    [SerializeField] private AudioClip damageSound, deathSound;

    private int health;
    private AudioSource audioSource;

    void Start()
    {
        health = maxHealth;
        audioSource = GetComponent<AudioSource>();
        if (gameUI) gameUI.UpdateHealthBar(health, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (health <= 0) return;

        health = Mathf.Max(health - amount, 0);
        if (gameUI) gameUI.UpdateHealthBar(health, maxHealth);
        PlaySound(health > 0 ? damageSound : deathSound);

        if (health == 0) OnPlayerDied?.Invoke();
    }

    public void Heal(int amount)
    {
        if (health <= 0) return;

        health = Mathf.Min(health + amount, maxHealth);
        if (gameUI) gameUI.UpdateHealthBar(health, maxHealth);
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource && clip) audioSource.PlayOneShot(clip);
    }
}