using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using XandersAITools;
using Random = UnityEngine.Random;

public class Crusader : Crusader_Faction
{
    [Header("Movement")]
    private float moveSpeed;
    private float walkSpeed = 3f;
    private float runSpeed = 6f;
    private float idleSpeed = 0f;
    private Vector3 direction;

    [Header("AI")]
    private NavMeshAgent agent;
    private Crusader_Army army;
    private Health health;
    private CacheTargetCF cacheTarget;
    [SerializeField] private float atttackDistance = 4f;
    private PlayerMouseBehavior playerMouse;

    [Header("Animation")]
    private Animator animator;

    [Header("State")]
    public AIState currentState;
    [SerializeField] private bool canGenerateAttackTime = true;
    [SerializeField] private float attackTime;
    [SerializeField] private float attackTimer;
    [SerializeField] private float deathTime = 2f;

    public enum AIState
    {
        None,
        Idle,
        Walking,
        Hostile,
        Running,
        Attacking,
        Scared,
        Dead
    }

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.autoBraking = false;
        agent.updateRotation = false;
        health = GetComponent<Health>();
        army = FindAnyObjectByType<Crusader_Army>();
        cacheTarget = GetComponent<CacheTargetCF>();
        animator = GetComponent<Animator>();
        agent.stoppingDistance = 0f;
        agent.enabled = false;
        playerMouse = FindAnyObjectByType<PlayerMouseBehavior>();
    }

    void Update()
    {
        HandleStateBehavior();
        HandleTransitions();
    }

    void HandleTransitions()
    {
        if (army.currentState == Crusader_Army.ArmyState.Marching)
        {
            currentState = AIState.Walking;
        }

        if (army.currentState == Crusader_Army.ArmyState.Running)
        {
            currentState = AIState.Running;
        }

        if (army.currentState == Crusader_Army.ArmyState.Hostile)
        {
            currentState = AIState.Hostile;
        }

        if (army.currentState == Crusader_Army.ArmyState.Attacking)
        {
            currentState = AIState.Attacking;
        }

        if (army.currentState == Crusader_Army.ArmyState.Idle)
        {
            currentState = AIState.Idle;
        }

        
    }

    #region State Behaviours

    void HandleIdleState()
    {
        Vector3 direction = XandersAITools.AI_Tools.GetDirection(playerMouse.mouseWorldPos, army.transform.position);

        this.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);

        animator.Play("Idle");
    }

    void HandleWalkState()
    {
        Vector3 direction = XandersAITools.AI_Tools.GetDirection(playerMouse.mouseWorldPos, army.transform.position);

        this.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);

        animator.Play("Walk");
        agent.enabled = false;

    }

    void HandleRunState()
    {
        Vector3 direction = XandersAITools.AI_Tools.GetDirection(playerMouse.mouseWorldPos, army.transform.position);

        this.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);

        animator.Play("Run");
    }

    void HandleAttackState()
    {
        if (health.hasHealth)
        {
            agent.enabled = true;
            float distance = Vector3.Distance(this.transform.position, cacheTarget.closestTarget.transform.position);
            Vector3 direction = XandersAITools.AI_Tools.GetDirection(cacheTarget.closestTarget.transform.position, this.transform.position);

            this.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);

            agent.destination = cacheTarget.closestTarget.transform.position;

            if (distance < atttackDistance)
            {
                animator.Play("Idle");
                agent.speed = 0f;

                if (canGenerateAttackTime)
                {
                    attackTime = Random.Range(0.5f, 2f);
                    canGenerateAttackTime = false;
                }

                attackTimer += Time.deltaTime;

                if (attackTimer > attackTime)
                {
                    animator.SetTrigger("isAttacking");
                    canGenerateAttackTime = true;
                    attackTimer = 0f;
                }
            }
            else
            {
                animator.Play("Walk");
                agent.speed = walkSpeed;
                canGenerateAttackTime = true;
                attackTimer = 0f;
            }
        }
        
        else 
        {
            animator.Play("Death");
            agent.enabled = false;

            StartCoroutine(DeadJob(deathTime));
        }
    }

    void HandleHostileState()
    {
        animator.Play("Run");
    }

    void HandleDeadState()
    {
        animator.Play("Death");
        agent.enabled = false;

        StartCoroutine(DeadJob(deathTime));
    }

    IEnumerator DeadJob(float time)
    {
        yield return new WaitForSeconds(time);

        Destroy(this.gameObject);
    }

    #endregion

    #region State Handler

    void HandleStateBehavior()
    {
        switch (currentState)
        {
            case AIState.Walking:
                HandleWalkState();
                break;
            case AIState.Dead:
                HandleDeadState();
                break;
            case AIState.Running:
                HandleRunState();
                break;
            case AIState.Hostile:
                HandleHostileState();
                break;
            case AIState.Attacking:
                HandleAttackState();
                break;
            case AIState.Idle:
                HandleIdleState();
                break;
        }
    }
    #endregion
}
