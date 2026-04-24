using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class JumperEnemy : EnemyBase
{
    [Header("Jump")]
    public float jumpInterval = 3f;
    public float jumpRange = 14f;
    public float jumpDuration = 0.55f;
    public float jumpHeight = 4f;

    private bool _isJumping;
    private float _jumpTimer;

    protected override void Awake()
    {
        base.Awake();
        maxHealth = 40f;
        pointValue = 15;
        attackDamage = 15f;
        attackRange = 6f;
        attackCooldown = 1.2f;
        agent.speed = 8f;
        agent.angularSpeed = 360f;
        agent.stoppingDistance = 1.5f;
    }

    protected override void Update()
    {
        if (isDead || player == null) return;

        _jumpTimer -= Time.deltaTime;

        if (_isJumping) return;

        base.Update();

        float dist = Vector3.Distance(transform.position, player.position);
        if (_jumpTimer <= 0f && dist <= jumpRange && dist > attackRange)
            StartCoroutine(Leap());
    }

    IEnumerator Leap()
    {
        _isJumping = true;
        agent.enabled = false;

        Vector3 startPos = transform.position;
        Vector3 targetPos = player.position;
        float elapsed = 0f;

        Vector3 flatDir = targetPos - startPos;
        flatDir.y = 0f;
        if (flatDir != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(flatDir);

        while (elapsed < jumpDuration)
        {
            if (isDead) { agent.enabled = true; yield break; }
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / jumpDuration);
            Vector3 pos = Vector3.Lerp(startPos, targetPos, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * jumpHeight;
            transform.position = pos;
            yield return null;
        }

        if (NavMesh.SamplePosition(transform.position, out NavMeshHit navHit, 3f, NavMesh.AllAreas))
            transform.position = navHit.position;

        agent.enabled = true;
        _isJumping = false;
        _jumpTimer = jumpInterval;
    }
}
