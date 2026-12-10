using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using XandersAITools;
using Random = UnityEngine.Random;

public class Skeleton : Skeleton_Faction
{
    [Header("Movement")]
    private float moveSpeed;
    private float walkSpeed = 3f;
    private float runSpeed = 6f;
    private float idleSpeed = 0f;
    private Vector3 direction;

    [Header("AI")]
    private NavMeshAgent agent;
    private bool canGenerateNumber;
    private Skeleton_Army army;
    private Health health;
    private CacheTargetSF cacheTarget;
    [SerializeField] private float atttackDistance = 4f;


    [Header("Animation")]
    private Animator animator;
    private float distanceToEnemy;

    [Header("State")]
    public AIState currentState;
    [SerializeField] private bool canGenerateAttackTime = true;
    [SerializeField] private float attackTime;
    [SerializeField] private float attackTimer;

    public enum AIState
    {
        None,
        Idle,
        Walking,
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
        army = FindAnyObjectByType<Skeleton_Army>();
        cacheTarget = this.transform.parent.GetComponent<CacheTargetSF>();
        animator = GetComponent<Animator>();
        agent.stoppingDistance = 0f;
        agent.enabled = false;
    }

    void Update()
    {
        HandleStateBehavior();
        HandleTransitions();
    }

    void HandleTransitions()
    {
        if (army.currentState == Skeleton_Army.ArmyState.Marching)
        {
            currentState = AIState.Walking;
        }

        if (army.currentState == Skeleton_Army.ArmyState.Attacking)
        {
            currentState = AIState.Attacking;
        }
        
        if (army.currentState == Skeleton_Army.ArmyState.Idle)
        {
            currentState = AIState.Idle;
        }

        if (army.currentState == Skeleton_Army.ArmyState.Retreating)
        {
            currentState = AIState.Scared;
        }

        if (!health.hasHealth)
        {
            currentState = AIState.Dead;
        }
    }

    #region State Behaviours

    void HandleIdleState()
    {
        //play idle anim
        //establish rotation
    }

    void HandleWalkState()
    {
        //play walk anim
        //establish rotation

    }

    void HandleAttackState()
    {
        agent.enabled = true;
        float distance = XandersAITools.AI_Tools.GetDistance(this.transform.position, cacheTarget.closestTarget.transform.position);

        agent.destination = cacheTarget.closestTarget.transform.position;

        if (distance < atttackDistance)
        {
            agent.speed = 0f;

            if (canGenerateAttackTime)
            {
                attackTime = Random.Range(1f, 4f);
                canGenerateAttackTime = false;
            }

            attackTimer += Time.deltaTime;

            if (attackTimer > attackTime)
            {
                //play animation
                Debug.Log("Attacking");
                canGenerateAttackTime = true;
                attackTimer = 0f;
            }
        }
        else
        {
            agent.speed = walkSpeed;
            canGenerateAttackTime = true;
            attackTimer = 0f;
        }
    }

    void HandleScaredState()
    {

    }

    void HandleDeadState()
    {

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

            case AIState.Attacking:
                HandleAttackState();
                break;

            case AIState.Scared:
                HandleScaredState();
                break;
            default:
                HandleIdleState();
                break;
        }
    }
    #endregion
}
