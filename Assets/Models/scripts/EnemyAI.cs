using System;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

// Wanders near its spawn, chases the player inside its trigger, attacks when close,
// and returns home if lured too far.
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public static event Action<int> OnEnemyKilled; // score system listens for kills

    [SerializeField] private int health = 50, damage = 10, scoreValue = 100;
    [SerializeField] private float attackRange = 1.5f, attackCooldown = 1.5f; // range = gap between bodies
    [SerializeField] private float wanderRadius = 6f, leashRadius = 12f;
    [SerializeField] private float wanderSpeed = 1f, chaseSpeed = 2.5f;
    [SerializeField] private Vector2 pauseTime = new Vector2(1f, 3f);         // idle time at each wander spot

    private NavMeshAgent agent;
    private Animator anim;
    private Transform player;
    private Vector3 home;
    private float nextAttack, nextWander, bodyRadius;
    private int maxHealth;
    private bool dead;

    public float HealthPercent => (float)health / maxHealth; // used by the health bar

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();
        home = transform.position;
        maxHealth = health;
        bodyRadius = GetComponent<CapsuleCollider>().radius * transform.lossyScale.x; // bigger enemies reach further
    }

    void Update()
    {
        if (dead) return;
        anim.SetFloat("Speed", agent.velocity.magnitude); // Idle <-> Run

        if (player && Vector3.Distance(home, player.position) > leashRadius) LoseTarget();

        if (!player) Wander();
        else if (FlatDistance(player.position) > bodyRadius + attackRange) Chase();
        else Attack();
    }

    void Wander()
    {
        agent.speed = wanderSpeed;
        if (agent.pathPending || agent.remainingDistance > agent.stoppingDistance + 0.2f)
        {
            nextWander = Time.time + Random.Range(pauseTime.x, pauseTime.y); // pause starts on arrival
            return;
        }
        if (Time.time < nextWander) return;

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
        if (Time.time < nextAttack) return;

        nextAttack = Time.time + attackCooldown;
        anim.SetTrigger("Attack");
        player.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
    }

    // Detection: the trigger collider is the enemy's vision range
    void OnTriggerEnter(Collider other) => Spot(other);
    void OnTriggerStay(Collider other) => Spot(other);
    void OnTriggerExit(Collider other) { if (IsPlayer(other)) LoseTarget(); }

    void Spot(Collider other)
    {
        if (!player && IsPlayer(other) && Vector3.Distance(home, other.transform.position) <= leashRadius)
            player = other.attachedRigidbody.transform;
    }

    void LoseTarget()
    {
        player = null;
        agent.SetDestination(home);
    }

    public void TakeDamage(int amount)
    {
        if (dead) return;
        health -= amount;
        if (health > 0) { anim.SetTrigger("Hit"); return; }

        dead = true;
        agent.isStopped = true;
        anim.SetTrigger("Dead");
        foreach (Collider c in GetComponents<Collider>()) c.enabled = false;
        OnEnemyKilled?.Invoke(scoreValue);
        Destroy(gameObject, 3f); // after the death animation
    }

    bool IsPlayer(Collider c) => c.attachedRigidbody && c.attachedRigidbody.CompareTag("Player");

    float FlatDistance(Vector3 target) => // ignores height
        Vector2.Distance(new Vector2(transform.position.x, transform.position.z), new Vector2(target.x, target.z));
}