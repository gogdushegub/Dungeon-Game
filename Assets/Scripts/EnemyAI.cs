using System;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public static event Action<int> OnEnemyKilled; // the score system listens for this

    [Header("Stats")]
    [SerializeField] private int health = 50;
    [SerializeField] private int damage = 10;
    [SerializeField] private int scoreValue = 100;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float maxAttackDistance = 2.5f; // hard close-range cap

    [Header("Vision")]
    [SerializeField] private float sightRange = 12f;
    [SerializeField] private float sightAngle = 120f;   // field of view, in degrees
    [SerializeField] private float loseSightTime = 3f;  // keeps searching this long after losing sight

    [Header("Movement")]
    [SerializeField] private float wanderRadius = 6f;
    [SerializeField] private float leashRadius = 15f;   // won't chase further than this from home
    [SerializeField] private float wanderSpeed = 1f;
    [SerializeField] private float chaseSpeed = 2.5f;
    [SerializeField] private float wanderPause = 2f;    // seconds to idle at each wander spot

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip idleGroanClip;     // фоновое рычание/дыхание, пока жив
    [SerializeField] private AudioClip attackClip;        // звук удара/атаки
    [SerializeField] private AudioClip hurtClip;          // звук получения урона
    [SerializeField] private AudioClip deathClip;         // звук смерти
    [SerializeField] private Vector2 groanIntervalRange = new Vector2(4f, 9f);
    [Range(0f, 1f)][SerializeField] private float sfxVolume = 0.8f;

    private float nextGroanTime;

    private NavMeshAgent agent;
    private Animator anim;
    private Collider body;
    private Transform player;
    private Vector3 home;
    private float lastSeenTime = -999f, nextAttackTime, nextWanderTime;
    private int maxHealth;
    private bool chasing, playerInReach, dead;

    public float HealthPercent => (float)health / maxHealth; // 0-1, for the health bar

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();
        body = GetComponent<CapsuleCollider>();
        player = GameObject.FindWithTag("Player").transform;
        home = transform.position;
        maxHealth = health;

        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        nextGroanTime = Time.time + Random.Range(1f, groanIntervalRange.y);
    }

    void Update()
    {
        if (dead) return;
        if (idleGroanClip != null && audioSource != null && Time.time >= nextGroanTime)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(idleGroanClip, sfxVolume * 0.7f);
            nextGroanTime = Time.time + Random.Range(groanIntervalRange.x, groanIntervalRange.y);
        }
        anim.SetFloat("Speed", agent.velocity.magnitude);

        if (CanSeePlayer() || playerInReach) lastSeenTime = Time.time;

        bool wasChasing = chasing;
        chasing = Time.time - lastSeenTime < loseSightTime && Vector3.Distance(home, player.position) < leashRadius;
        if (wasChasing && !chasing) agent.SetDestination(home); // lost the player: go home

        // Require BOTH trigger overlap AND actual close proximity to prevent long-range hits
        bool closeEnoughToHit = playerInReach && HorizontalDistanceToPlayer() <= maxAttackDistance;

        if (!chasing) Wander();
        else if (closeEnoughToHit) Attack();
        else Chase();
    }

    float HorizontalDistanceToPlayer()
    {
        Vector3 a = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 b = new Vector3(player.position.x, 0f, player.position.z);
        return Vector3.Distance(a, b);
    }

    bool CanSeePlayer()
    {
        Vector3 eyes = body != null ? body.bounds.center : transform.position + Vector3.up * 1.2f;
        Vector3 playerChest = player.position + Vector3.up * 1.0f; // aim at torso, not feet
        Vector3 direction = playerChest - eyes;

        bool inRange = direction.magnitude <= sightRange;
        bool inView = Vector3.Angle(transform.forward, new Vector3(direction.x, 0, direction.z)) <= sightAngle / 2f;
        if (!inRange || !inView) return false;

        // Line of sight: check root transform so child colliders on Player still count
        if (Physics.Raycast(eyes, direction.normalized, out RaycastHit hit, sightRange, ~0, QueryTriggerInteraction.Ignore))
        {
            return hit.transform == player || hit.transform.IsChildOf(player);
        }
        return false;
    }

    void Wander()
    {
        agent.speed = wanderSpeed;
        bool arrived = !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.2f;

        if (!arrived) nextWanderTime = Time.time + wanderPause; // the pause starts when it arrives
        else if (Time.time >= nextWanderTime) MoveToRandomSpot();
    }

    void MoveToRandomSpot()
    {
        Vector3 spot = home + Random.insideUnitSphere * wanderRadius;
        if (NavMesh.SamplePosition(spot, out NavMeshHit hit, wanderRadius, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }

    void Chase()
    {
        agent.speed = chaseSpeed;
        agent.SetDestination(player.position);
    }

    void Attack()
    {
        agent.ResetPath();
        transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));

        if (Time.time < nextAttackTime) return;
        nextAttackTime = Time.time + attackCooldown;
        anim.SetTrigger("Attack");
        if (audioSource != null && attackClip != null)
        {
            audioSource.pitch = Random.Range(0.95f, 1.05f);
            audioSource.PlayOneShot(attackClip, sfxVolume);
        }
        player.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
    }

    // Attack zone (trigger collider)
    void OnTriggerEnter(Collider other) { if (other.CompareTag("Player")) playerInReach = true; }
    void OnTriggerExit(Collider other) { if (other.CompareTag("Player")) playerInReach = false; }

    public void TakeDamage(int amount)
    {
        if (dead) return;
        health -= amount;
        lastSeenTime = Time.time; // being hit alerts it

        Debug.Log($"[{gameObject.name}] Took Damage: {amount}. HP left: {health}/{maxHealth}");

        if (health > 0) 
        { 
            anim.SetTrigger("Hit");
            if (audioSource != null && hurtClip != null)
            {
                audioSource.pitch = Random.Range(0.9f, 1.1f);
                audioSource.PlayOneShot(hurtClip, sfxVolume);
            }
            return; 
        }
        Die();
    }

    void Die()
    {
        dead = true;
        agent.isStopped = true;
        anim.SetTrigger("Dead");
        foreach (Collider c in GetComponents<Collider>()) c.enabled = false;
        OnEnemyKilled?.Invoke(scoreValue);
        if (audioSource != null && deathClip != null)
        {
            audioSource.Stop(); // прерываем текущее рычание, чтобы смерть была чётко слышна
            audioSource.pitch = 1f;
            audioSource.PlayOneShot(deathClip, sfxVolume);
        }
        Destroy(gameObject, 3f); // leaves time for the death animation
    }
}