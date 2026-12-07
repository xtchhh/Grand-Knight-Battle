using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;
using UnityEngine.AI;
using System.Collections;
using UnityEngine.InputSystem;
using Unity.VisualScripting;
using System.Runtime.CompilerServices;

public class Crusader : Crusader_Faction
{
    [Header("Movement")]
    private float moveSpeed;
    private float walkSpeed = 3f;
    private float runSpeed = 6f;
    private float idleSpeed = 0f;
    private Vector3 directionToEnemy;
    private Vector3 directionToDestination;
    private Vector3 direction;
    private Crusader_Army army;

    [Header("AI")]
    private NavMeshAgent agent;
    private Vector3 destination;
    private bool canProceed;
    private float distanceToEnemy;

    [Header("Animation")]
    private Animator animator;

    private Health healthCrusader;

    [Header("State")]
    public PlayerState currentState;
    private float runBuffer;
    private float runBufferTime = 0.5f;

    [Header("Combat")]
    private bool canGenerateRandomAttack = true;

    public enum PlayerState
    {
        None,
        Idle,
        Walking,
        Running,
        Attacking,
        Scared,
        Dead
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        army = FindAnyObjectByType<Crusader_Army>();
        healthCrusader = GetComponent<Health>();    
    }

    // Update is called once per frame
    void Update()
    {
        HandleStateBehavior();  
    }

    Vector3 DirectionToDestination(Vector3 target)
    {
        return (target - this.transform.position).normalized;
    }

    void HandleIdleState()
    {
        //play idle anim
        //establish rotation

        if (army.currentState == Crusader_Army.ArmyState.Marching)
        {
            currentState = PlayerState.Walking;
        }

        if (army.currentState == Crusader_Army.ArmyState.Attacking)
        {
            currentState = PlayerState.Attacking;
        }
    }

    void HandleWalkState()
    {
        //play walk anim
        //establish rotation

        if (army.currentState == Crusader_Army.ArmyState.Attacking)
        {
            currentState = PlayerState.Attacking;
        }

        if (army.currentState == Crusader_Army.ArmyState.Idle)
        {
            currentState = PlayerState.Idle;
        }

        if (army.currentState == Crusader_Army.ArmyState.Running)
        {
            currentState = PlayerState.Running;
        }
    }

    void HandleRunState()
    {
        //play run anim
        //establish rotation

        if (army.currentState == Crusader_Army.ArmyState.Attacking)
        {
            currentState = PlayerState.Attacking;
        }

        if (army.currentState == Crusader_Army.ArmyState.Idle)
        {
            currentState = PlayerState.Idle;
        }

        if (army.currentState == Crusader_Army.ArmyState.Marching)
        {
            currentState = PlayerState.Walking;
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

        this.transform.rotation = Quaternion.LookRotation(direction);

        if (army.currentState == Crusader_Army.ArmyState.Retreating)
        {
            currentState = PlayerState.Scared;
        }

        if (!healthCrusader.hasHealth)
        {
            currentState = PlayerState.Dead;
        }

    }

    void HandleDeadState()
    {
        
    }

    void HandleScaredState()
    {
        
    }

    void HandleStateBehavior()
    {
        switch (currentState)
        {
            case PlayerState.Walking:
                HandleWalkState();
                break;

            case PlayerState.Running:
                HandleRunState();
                break;

            case PlayerState.Dead:
                HandleDeadState();
                break;

            case PlayerState.Attacking:
                HandleAttackState();
                break;

            case PlayerState.Scared:
                HandleScaredState();
                break;

            default:
                HandleIdleState();
                break;
        }
    }
}
