using System;
using UnityEngine;
using UnityEngine.AI;

// Enemy: wanders near its spawn point, chases the player inside its trigger,
// attacks in range, gives up if dragged too far from home, dies at 0 health.
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public static event Action<int> OnEnemyKilled; // the score system listens to this

    [SerializeField] private int health = 50;
    [SerializeField] private int damage = 10;
    [SerializeField] private int scoreValue = 100;
    [SerializeField] private float attackRange = 2.5f;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float wanderRadius = 4f;  // how far it roams from home
    [SerializeField] private float leashRadius = 12f;  // max chase distance from home
    [SerializeField] private float wanderSpeed = 1f;   // slow stroll while patrolling
    [SerializeField] private float chaseSpeed = 2.5f;  // faster when chasing
    [SerializeField] private Vector2 pauseTime = new Vector2(1f, 3f); // random idle pause at each spot (min, max)

    private NavMeshAgent agent;
    private Animator anim;
    private Transform player;
    private Vector3 home;
    private float nextAttack;
    private float nextWander;
    private bool dead;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();
        home = transform.position; // each copy remembers where it was placed
    }

    void Update()
    {
        if (dead) return;
        anim.SetFloat("Speed", agent.velocity.magnitude); // drives Idle/Run in the Animator

        // Player too far from home: forget them and go back
        if (player != null && Vector3.Distance(home, player.position) > leashRadius) LoseTarget();

        if (player == null) Wander();
        else if (Vector3.Distance(transform.position, player.position) > attackRange)
        {
            agent.speed = chaseSpeed;
            agent.SetDestination(player.position); // chase
        }
        else Attack();
    }

    // Walk to a random spot near home, pause there for a moment, then pick another
    void Wander()
    {
        agent.speed = wanderSpeed;
        if (agent.pathPending || agent.remainingDistance > agent.stoppingDistance + 0.2f) return; // still walking

        if (nextWander == 0f) // just arrived: start a pause
        {
            nextWander = Time.time + UnityEngine.Random.Range(pauseTime.x, pauseTime.y);
            return;
        }
        if (Time.time < nextWander) return; // still pausing (Idle animation plays)

        nextWander = 0f;
        Vector3 random = home + UnityEngine.Random.insideUnitSphere * wanderRadius;
        if (NavMesh.SamplePosition(random, out NavMeshHit hit, wanderRadius, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }

    // Stop, face the player and hit them once per cooldown
    void Attack()
    {
        agent.ResetPath();
        transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
        if (Time.time < nextAttack) return;

        nextAttack = Time.time + attackCooldown;
        anim.SetTrigger("Attack");
        player.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
    }

    // The trigger collider is the detection range
    void OnTriggerEnter(Collider other) { if (other.CompareTag("Player")) player = other.transform; }
    void OnTriggerExit(Collider other) { if (other.CompareTag("Player")) LoseTarget(); }

    // Stop chasing and walk back home, then carry on wandering
    void LoseTarget()
    {
        player = null;
        nextWander = 0f;
        agent.SetDestination(home);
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
        foreach (Collider c in GetComponents<Collider>()) c.enabled = false;
        OnEnemyKilled?.Invoke(scoreValue);
        Destroy(gameObject, 3f);
    }

    // Yellow = wander area, red = leash limit (visible when the enemy is selected)
    void OnDrawGizmosSelected()
    {
        Vector3 center = Application.isPlaying ? home : transform.position;
        Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(center, wanderRadius);
        Gizmos.color = Color.red; Gizmos.DrawWireSphere(center, leashRadius);
    }
}