using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public abstract class EnemyBase : MonoBehaviour
{
    [Header("Stats")]
    public float maxHealth = 100f;
    public int pointValue = 10;
    public float attackDamage = 10f;
    public float attackRange = 1.5f;
    public float attackCooldown = 1f;

    protected float currentHealth;
    protected NavMeshAgent agent;
    protected Transform player;
    protected float attackTimer;
    protected bool isDead;

    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    protected virtual void Start()
    {
        currentHealth = maxHealth;
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    protected virtual void Update()
    {
        if (isDead || player == null) return;

        agent.SetDestination(player.position);

        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f && Vector3.Distance(transform.position, player.position) <= attackRange)
        {
            Attack();
            attackTimer = attackCooldown;
        }
    }

    public virtual void TakeDamage(float amount)
    {
        if (isDead) return;
        currentHealth -= amount;
        if (currentHealth <= 0f) Die();
    }

    protected virtual void Attack()
    {
        player.GetComponent<PlayerHealth>()?.TakeDamage(attackDamage);
    }

    protected virtual void Die()
    {
        isDead = true;
        GameManager.Instance?.AddScore(pointValue);
        WaveSpawner.Instance?.OnEnemyDied();
        Destroy(gameObject);
    }
}
