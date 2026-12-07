using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using static Crusader;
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

    [Header("Animation")]
    private Animator animator;
    private float distanceToEnemy;

    [Header("State")]
    public AIState currentState;

    public enum AIState
    {
        None,
        Idle,
        Walking,
        Attacking,
        Scared,
        Dead
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //adding navagent is expensive maybe?
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.autoBraking = false;
        agent.updateRotation = false;
        health = GetComponent<Health>();
        army = FindAnyObjectByType<Skeleton_Army>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        HandleStateBehavior();
    }

    #region State Behaviours

    void HandleIdleState()
    {
        //play idle anim
        //establish rotation

        if (army.currentState == Skeleton_Army.ArmyState.Marching)
        {
            currentState = AIState.Walking;
        }

        if (army.currentState == Skeleton_Army.ArmyState.Attacking)
        {
            currentState = AIState.Attacking;
        }
    }

    void HandleWalkState()
    {
        //play walk anim
        //establish rotation

        if (army.currentState == Skeleton_Army.ArmyState.Attacking)
        {
            currentState = AIState.Attacking;
        }

        if (army.currentState == Skeleton_Army.ArmyState.Idle)
        {
            currentState = AIState.Idle;
        }
    }

    void HandleAttackState()
    {
        /*float attackTimer = 0f;
        float randomAttackTime = 0f;
        if (canGenerateRandomAttack)
        {
            randomAttackTime = Random.Range(1, 4);
            canGenerateRandomAttack = false;
        }

        direction = DirectionToDestination(closestEnemy.transform.position);
        agent.destination = this.transform.position;

        attackTimer += Time.deltaTime;

        if (attackTimer > randomAttackTime)
        {
            animator.SetTrigger("isAttacking");
            attackTimer = 0f;
            canGenerateRandomAttack = true;
        }*/

        if (army.currentState == Skeleton_Army.ArmyState.Retreating)
        {
            currentState = AIState.Scared;
        }

        if (!health.hasHealth)
        {
            currentState = AIState.Dead;
        }

    }

    void HandleDeadState()
    {

    }

    void HandleScaredState()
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
