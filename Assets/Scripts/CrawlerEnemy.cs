using UnityEngine;

public class CrawlerEnemy : EnemyBase
{
    private Animator _anim;
    private Vector3 _animLocalStartPos;

    protected override void Awake()
    {
        base.Awake();
        maxHealth = 50f;
        pointValue = 10;
        attackDamage = 10f;
        attackRange = 6f;
        attackCooldown = 1f;
        agent.speed = 5f;
        agent.angularSpeed = 360f;
        agent.stoppingDistance = 1.5f;

        _anim = GetComponentInChildren<Animator>();
        if (_anim != null)
        {
            _animLocalStartPos = _anim.transform.localPosition;
            _anim.applyRootMotion = false;
        }
    }

    protected override void Start()
    {
        base.Start();
        if (_anim == null) _anim = GetComponentInChildren<Animator>();
        if (_anim != null) _anim.applyRootMotion = false;
    }

    protected override void Update()
    {
        base.Update();
    }

    void LateUpdate()
    {
        if (_anim != null && _anim.transform != transform)
            _anim.transform.localPosition = Vector3.zero;
    }

    protected override void Attack()
    {
        base.Attack();
        if (_anim != null && HasParameter("isAttacking", _anim))
            _anim.SetTrigger("isAttacking");
    }

    bool HasParameter(string name, Animator anim)
    {
        foreach (var p in anim.parameters)
            if (p.name == name) return true;
        return false;
    }

    protected override void Die()
    {
        if (_anim != null)
            _anim.SetBool("isDead", true);
        base.Die();
    }
}
