using UnityEngine;

public class CrawlerEnemy : EnemyBase
{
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
    }
}
