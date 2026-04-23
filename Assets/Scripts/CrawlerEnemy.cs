using UnityEngine;

public class CrawlerEnemy : EnemyBase
{
    private Animator _anim;

    protected override void Awake()
    {
        base.Awake();
        maxHealth = 50f;
        pointValue = 10;
        attackDamage = 10f;
        attackRange = 1.5f;
        attackCooldown = 1f;
        agent.speed = 5f;
        agent.angularSpeed = 360f;
        agent.stoppingDistance = 1.2f;

        _anim = GetComponentInChildren<Animator>();
    }

    protected override void Update()
    {
        base.Update();
        if (isDead || _anim == null) return;

        bool moving = agent.velocity.magnitude > 0.2f;
        _anim.SetBool("isMoving", moving);
    }

    protected override void Attack()
    {
        base.Attack();
        _anim?.SetTrigger("isAttacking");
    }

    protected override void Die()
    {
        if (_anim != null)
            _anim.SetBool("isDead", true);
        base.Die();
    }
}
