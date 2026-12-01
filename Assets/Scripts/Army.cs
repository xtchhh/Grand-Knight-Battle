using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class Army : MonoBehaviour
{
    [Header("AI")]
    public ArmyState currentState;
    public NavMeshAgent agent;
    public float runSpeed = 3f;
    public float marchSpeed = 6f;

    private MeshRenderer mesh;

    [Header("Input")]
    public PlayerMouseBehavior mouseBehavior;
    public Keyboard keyboard = Keyboard.current;

    public enum ArmyState
    { 
        None,
        Idle,
        Marching,
        Running,
        Attacking,
        Retreating
    }

    void Awake()
    {
        CacheComponents();
    }

    void Update()
    {
        TransitionState();
    }

    void TransitionState()
    {
        if (mouseBehavior.isDestinationValid)
        {
            HandleMarchingState();

            if (keyboard.rKey.wasPressedThisFrame)
            {
                HandleRunningState();
            }
        }

        /*if (agent.velocity == Vector3.zero)
        {
            HandleIdleState();
        }*/
    }

    #region State Behaviour

    void HandleIdleState()
    {
        currentState = ArmyState.Idle;
        agent.isStopped = true;
    }
    void HandleMarchingState()
    {
        currentState = ArmyState.Marching;
        agent.speed = marchSpeed;
        agent.isStopped = false;
        agent.destination = mouseBehavior.mouseWorldPos;
    }
    void HandleRunningState()
    {
        currentState = ArmyState.Running;
        agent.speed = runSpeed;
        agent.isStopped = false;
        agent.destination = mouseBehavior.mouseWorldPos;
    }
    void HandleAttackingState()
    {
        //blah blah
    }
    void HandleRetreatingState()
    {
        //blah
    }

    #endregion

    void CacheComponents()
    {
        agent = GetComponent<NavMeshAgent>();
        mouseBehavior = FindAnyObjectByType<PlayerMouseBehavior>();
        mesh = GetComponent<MeshRenderer>();

        mesh.enabled = false;
        agent.autoBraking = false;
        agent.updateRotation = false;
        agent.stoppingDistance = 0f;
    }

    /*private void OnCollisionEnter(Collision collision)
    {
        var collidingWithKnights = collision.gameObject.GetComponent<CrusaderFaction>();
        var collidingWithSkeletons = collision.gameObject.GetComponent<CrusaderFaction>();

        if (collidingWithSkeletons || collidingWithKnights)
        {

        }
    }*/
}
