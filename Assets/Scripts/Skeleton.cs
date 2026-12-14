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
    private PlayerMouseBehavior playerMouse;
    private NavMeshAgent parentAgent;

    [Header("Animation")]
    private Animator animator;
    private float distanceToEnemy;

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
        Attacking,
        Hostile,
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
        cacheTarget = GetComponent<CacheTargetSF>();
        animator = GetComponent<Animator>();
        agent.stoppingDistance = 0f;
        agent.enabled = false;
        parentAgent = this.transform.parent.GetComponent<NavMeshAgent>();
        playerMouse = FindAnyObjectByType<PlayerMouseBehavior>();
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

        if (army.currentState == Skeleton_Army.ArmyState.Hostile)
        {
            currentState = AIState.Hostile;
        }
    }

    #region State Behaviours

    void HandleIdleState()
    {
        animator.Play("Skeleton_Rig|Idle");
        Vector3 direction = XandersAITools.AI_Tools.GetDirection(parentAgent.destination, army.transform.position);

        this.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        //play idle anim
        //establish rotation
    }

    void HandleWalkState()
    {
        Vector3 direction = XandersAITools.AI_Tools.GetDirection(parentAgent.destination, army.transform.position);

        this.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        animator.Play("Skeleton_Rig|Walk");
        //play walk anim
        //establish rotation

    }

    void HandleAttackState()
    {
        agent.enabled = true;
        float distance = Vector3.Distance(this.transform.position, cacheTarget.closestTarget.transform.position);
        Vector3 direction = XandersAITools.AI_Tools.GetDirection(cacheTarget.closestTarget.transform.position, this.transform.position);

        this.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        agent.destination = cacheTarget.closestTarget.transform.position;

        if (distance < atttackDistance)
        {
            agent.speed = 0f;
            animator.Play("Skeleton_Rig|Idle");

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
            agent.speed = walkSpeed;
            canGenerateAttackTime = true;
            animator.Play("Skeleton_Rig|Walk");
            attackTimer = 0f;
        }

        if (!health.hasHealth)
        {
            StartCoroutine(DeadJob(deathTime));
        }
    }

    void HandleHostileState()
    {
        animator.Play("Skeleton_Rig|Run");
        Vector3 direction = XandersAITools.AI_Tools.GetDirection(parentAgent.destination, army.transform.position);

        this.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
    }

    void HandleDeadState()
    {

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
            case AIState.Attacking:
                HandleAttackState();
                break;
            case AIState.Hostile:
                HandleHostileState();
                break;
            default:
                HandleIdleState();
                break;
        }
    }
    #endregion
}
