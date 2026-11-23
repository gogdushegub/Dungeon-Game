using System;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

// Enemy AI: wanders near its spawn point, chases the player when they enter its trigger,
// attacks in range, and returns home if lured too far away.
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public static event Action<int> OnEnemyKilled; // the score system listens for kills

    [SerializeField] private int health = 50, damage = 10, scoreValue = 100;
    [SerializeField] private float attackRange = 2.5f, attackCooldown = 1.5f;
    [SerializeField] private float wanderRadius = 6f, leashRadius = 12f;   // roam area / max chase distance from home
    [SerializeField] private float wanderSpeed = 1f, chaseSpeed = 2.5f;
    [SerializeField] private Vector2 pauseTime = new Vector2(1f, 3f);      // min/max idle time at each wander spot

    private NavMeshAgent agent;
    private Animator anim;
    private Transform player;
    private Vector3 home;
    private float nextAttack, nextWander;
    private bool dead;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();
        home = transform.position; // where it was placed becomes its home
    }

    void Update()
    {
        if (dead) return;
        anim.SetFloat("Speed", agent.velocity.magnitude); // switches Idle <-> Run in the Animator

        if (player && Vector3.Distance(home, player.position) > leashRadius) LoseTarget();

        if (!player) Wander();
        else if (Vector3.Distance(transform.position, player.position) > attackRange) Chase();
        else Attack();
    }

    void Wander()
    {
        agent.speed = wanderSpeed;
        bool walking = agent.pathPending || agent.remainingDistance > agent.stoppingDistance + 0.2f;
        if (walking) { nextWander = Time.time + Random.Range(pauseTime.x, pauseTime.y); return; } // pause timer starts on arrival
        if (Time.time < nextWander) return; // idling at the spot

        // Pick a random walkable point near home
        if (NavMesh.SamplePosition(home + Random.insideUnitSphere * wanderRadius, out NavMeshHit hit, wanderRadius, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }

    void Chase()
    {
        agent.speed = chaseSpeed;
        agent.SetDestination(player.position);
    }

    void Attack()
    {
        agent.ResetPath(); // stand still
        transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z)); // face the player
        if (Time.time < nextAttack) return;

        nextAttack = Time.time + attackCooldown;
        anim.SetTrigger("Attack");
        player.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver); // hurts the player
    }

    // The trigger collider is the detection range
    void OnTriggerEnter(Collider other) { if (other.CompareTag("Player")) player = other.transform; }
    void OnTriggerExit(Collider other) { if (other.CompareTag("Player")) LoseTarget(); }

    void LoseTarget()
    {
        player = null;
        agent.SetDestination(home); // walk back, then resume wandering
    }

    // Called by the player's attack
    public void TakeDamage(int amount)
    {
        if (dead) return;
        health -= amount;
        if (health > 0) { anim.SetTrigger("Hit"); return; }

        dead = true;
        agent.isStopped = true;
        anim.SetTrigger("Dead");
        foreach (Collider c in GetComponents<Collider>()) c.enabled = false; // no more hits or detection
        OnEnemyKilled?.Invoke(scoreValue);
        Destroy(gameObject, 3f); // remove after the death animation
    }
}