using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public abstract class EnemyBase : MonoBehaviour
{
    [Header("Stats")]
    public float maxHealth = 100f;
    public int pointValue = 10;
    public float attackDamage = 10f;
    public float attackRange = 6f;
    public float attackCooldown = 1f;

    [Header("Audio")]
    public AudioClip ambientSound;
    public AudioClip attackSound;

    protected float currentHealth;
    protected NavMeshAgent agent;
    protected Transform player;
    protected PlayerHealth playerHealth;
    protected float attackTimer;
    protected bool isDead;
    protected AudioSource audioSource;

    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    protected virtual void Start()
    {
        currentHealth = maxHealth;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 1f;
        audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
        audioSource.minDistance = 3f;
        audioSource.maxDistance = 25f;
        audioSource.volume = 0.8f;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        if (ambientSound != null)
        {
            audioSource.clip = ambientSound;
            audioSource.Play();
        }

        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerHealth = playerObj.GetComponentInChildren<PlayerHealth>();
        }
    }

    protected virtual void Update()
    {
        if (isDead || player == null) return;

        agent.SetDestination(player.position);

        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f)
        {
            Vector3 flatDiff = transform.position - player.position;
            flatDiff.y = 0f;
            if (flatDiff.magnitude <= attackRange)
            {
                Attack();
                attackTimer = attackCooldown;
            }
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
        playerHealth?.TakeDamage(attackDamage);
        if (attackSound != null) audioSource.PlayOneShot(attackSound);
    }

    protected virtual void Die()
    {
        isDead = true;
        GameManager.Instance?.AddScore(pointValue);
        WaveSpawner.Instance?.OnEnemyDied();
        Destroy(gameObject);
    }
}
