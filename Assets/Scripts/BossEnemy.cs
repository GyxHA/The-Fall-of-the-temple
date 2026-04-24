using UnityEngine;

public class BossEnemy : EnemyBase
{
    protected override void Awake()
    {
        base.Awake();
        maxHealth = 500f;
        pointValue = 100;
        attackDamage = 25f;
        attackRange = 8f;
        attackCooldown = 2f;
        agent.speed = 3f;
        agent.angularSpeed = 180f;
        agent.stoppingDistance = 2f;
    }
}
