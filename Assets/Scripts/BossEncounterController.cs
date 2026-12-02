using UnityEngine;

public class BossEncounterController : MonoBehaviour
{
    [Header("Boss Reference")]
    [Tooltip("Drag Enemy_Mushroom_BOSS from the Hierarchy (not the Project folder)")]
    [SerializeField] private EnemyAI bossEnemy;

    [Header("Door Animators")]
    [SerializeField] private Animator entranceDoorAnimator;
    [SerializeField] private Animator exitDoorAnimator;

    [Header("Animator Parameter Name")]
    [SerializeField] private string isClosedBoolName = "IsClosed";

    [Header("Door Colliders (Optional)")]
    [SerializeField] private Collider entranceDoorBlocker;
    [SerializeField] private Collider exitDoorBlocker;

    [Header("Audio")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip bossMusicClip;
    [SerializeField] private AudioClip doorSoundClip;
    [Range(0f, 1f)][SerializeField] private float musicVolume = 0.7f;

    [Header("Victory UI")]
    [SerializeField] private VictoryScreenController victoryScreen;

    private bool encounterStarted = false;
    private bool bossDefeated = false;

    private void OnEnable()
    {
        EnemyAI.OnEnemyKilled += HandleAnyEnemyKilled;
    }

    private void OnDisable()
    {
        EnemyAI.OnEnemyKilled -= HandleAnyEnemyKilled;
    }

    private void Start()
    {
        if (bossEnemy == null)
            Debug.LogError("[BossRoom] Boss Enemy is NOT assigned on " + gameObject.name + "!");

        // Entrance starts OPEN (IsClosed = false); Exit starts CLOSED (IsClosed = true)
        SetDoorClosed(entranceDoorAnimator, entranceDoorBlocker, closed: false, playSound: false);
        SetDoorClosed(exitDoorAnimator, exitDoorBlocker, closed: true, playSound: false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (encounterStarted || !other.CompareTag("Player")) return;

        encounterStarted = true;
        StartBossEncounter();
    }

    private void Update()
    {
        if (!encounterStarted || bossDefeated) return;

        // Only trigger if the assigned boss object was actually destroyed (3s after EnemyAI.Die)
        if (bossEnemy == null)
        {
            EndBossEncounter();
        }
    }

    // Fires the exact instant any EnemyAI dies (before the 3-second destroy delay)
    private void HandleAnyEnemyKilled(int points)
    {
        if (!encounterStarted || bossDefeated) return;

        // Check if our specific boss has 0 HP (or is dying)
        if (bossEnemy != null && bossEnemy.enabled == false)
        {
            EndBossEncounter();
        }
    }

    private void StartBossEncounter()
    {
        SetDoorClosed(entranceDoorAnimator, entranceDoorBlocker, closed: true, playSound: true);
        SetDoorClosed(exitDoorAnimator, exitDoorBlocker, closed: true, playSound: false);

        if (musicSource != null && bossMusicClip != null)
        {
            musicSource.clip = bossMusicClip;
            musicSource.loop = true;
            musicSource.volume = musicVolume;
            musicSource.Play();
        }

        Debug.Log("[BossRoom] Player entered! Entrance locked & boss music started.");
    }

    private void EndBossEncounter()
    {
        bossDefeated = true;

        if (musicSource != null)
            musicSource.Stop();

        SetDoorClosed(entranceDoorAnimator, entranceDoorBlocker, closed: false, playSound: true);
        SetDoorClosed(exitDoorAnimator, exitDoorBlocker, closed: false, playSound: false);

        Debug.Log("[BossRoom] Boss defeated! Both doors opened.");

        // Запускаем экран победы с задержкой 2.5 секунды
        Invoke(nameof(OpenVictory), 2.5f);
    }

    private void OpenVictory()
    {
        if (victoryScreen != null)
            victoryScreen.ShowVictory();
    }

    private void SetDoorClosed(Animator doorAnim, Collider blocker, bool closed, bool playSound)
    {
        if (doorAnim != null && !string.IsNullOrEmpty(isClosedBoolName))
            doorAnim.SetBool(isClosedBoolName, closed);

        if (blocker != null)
            blocker.enabled = closed;

        if (playSound && musicSource != null && doorSoundClip != null)
            musicSource.PlayOneShot(doorSoundClip);
    }
}