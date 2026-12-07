using UnityEngine;
using Random = UnityEngine.Random;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;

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

    [Header("Animation")]
    private Animator animator;
    private float distanceToEnemy;


    public enum AIState
    {
        None,
        Idle,
        Walking,
        Running,
        Attacking,
        Dead
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //adding navagent is expensive maybe?
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.autoBraking = false;
        agent.updateRotation = false;

        animator = GetComponent<Animator>();

        CacheEnemy();
    }

    // Update is called once per frame
    void Update()
    {
        //HandleStateBehavior();
        //TransitionState();
    }

    Vector3 DirectionToDestination(Vector3 target)
    {
        return (target - this.transform.position).normalized;
    }

    #region State Behaviours

    void HandleWalkState()
    {
        direction = DirectionToDestination(agent.destination);
        animator.Play("Skeleton_Rig|Walk");
        agent.speed = walkSpeed;
        this.transform.rotation = Quaternion.LookRotation(direction);
    }

    void HandleRunState()
    {
        direction = DirectionToDestination(agent.destination);
        animator.Play("Skeleton_Rig|Run");
        agent.speed = runSpeed;
        this.transform.rotation = Quaternion.LookRotation(direction);
    }

    //or stop the agent instead of setting destination to its transform position
    void HandleIdleState()
    {
        direction = DirectionToDestination(this.transform.position);
        agent.destination = this.transform.position;
        agent.speed = idleSpeed;
        animator.Play("Skeleton_Rig|Idle");
        this.transform.rotation = Quaternion.LookRotation(direction);
    }

    void HandleAttackState()
    {
        
    }

    void HandleDeadState()
    {
        animator.Play("Skeleton_Rig|Death");
        agent.destination = this.transform.position;
        agent.speed = idleSpeed;
        moveSpeed = idleSpeed;
        this.transform.rotation = Quaternion.identity;

        StartCoroutine(StartDeadStateJob());
    }

    IEnumerator StartDeadStateJob()
    {
        yield return new WaitForSeconds(2f);

        Destroy(this.gameObject);
    }

    #endregion

    #region State Transitions
    void HandleMainStateTransition()
    {
        
    }

    void HandleAttackStateTransition()
    {
        
    }

    void HandleDeadStateTransition()
    {
        /*if (health <= 0f)
        {
            currentState = AIState.Dead;
        }*/
    }
    #endregion

    #region State Handlers
    void TransitionState()
    {
        HandleAttackStateTransition();
        HandleDeadStateTransition();
        HandleMainStateTransition();
    }

    void HandleStateBehavior()
    {
        
    }
    #endregion
}
