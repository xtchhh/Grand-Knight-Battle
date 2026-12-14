using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using XandersAITools;
public class Crusader_Army : MonoBehaviour
{
    [Header("AI")]
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float marchSpeed = 3f;
    public ArmyState currentState;
    private NavMeshAgent agent;
    private float distanceToDestination;
    private float distanceToEnemy;
    private CacheTargetCF cacheTarget;
    public Vector3 lookTarget { get; private set; }

    public Crusader[] crusader;
    public float totalHealth;
    public float cachedHealth;
    private MeshRenderer mesh;
    [SerializeField] private float attackDistance = 5f;
    private Collider collision;

    [Header("Input")]
    private PlayerMouseBehavior mouseBehavior;
    private Keyboard keyboard = Keyboard.current;

    public enum ArmyState
    { 
        None,
        Idle,
        Marching,
        Running,
        Attacking,
        Hostile,
        Retreating
    }

    void Start()
    {
        cachedHealth = CacheUnitHealth();
    }

    void Awake()
    {
        distanceToEnemy = attackDistance + 1f;
        CacheComponents();
    }

    void Update()
    {
        HandleStates();
        //HandleRotation(lookTarget);
        distanceToDestination = Vector3.Distance(this.transform.position, agent.destination);
        distanceToEnemy = Vector3.Distance(this.transform.position, cacheTarget.closestMassTarget.transform.position);
        totalHealth = CacheUnitHealth();
    }

    void HandleStates()
    {
        switch (currentState)
        {
            case ArmyState.Idle:
                HandleIdleState();
                break;
            case ArmyState.Marching:
                HandleMarchState();
                break;
            case ArmyState.Running:
                HandleRunState();
                break;
            case ArmyState.Attacking:
                HandleAttackState();
                break;
            case ArmyState.Hostile:
                HandleHostileState();
                break;
        }
    }

    #region State Behaviour

    void HandleIdleState()
    {
        agent.speed = 0f;
        agent.destination = new Vector3(this.transform.position.x + 8f, this.transform.position.y, this.transform.position.z + 8f);
        lookTarget = mouseBehavior.mouseWorldPos;

        if (mouseBehavior.isDestinationValid)
        {
            currentState = ArmyState.Marching;
        }

        if (mouseBehavior.isAttackValid)
        {
            currentState = ArmyState.Hostile;
        }

        if (distanceToEnemy < attackDistance)
        {
            currentState = ArmyState.Attacking;
        }
    }

    void HandleMarchState()
    {
        agent.speed = marchSpeed;
        agent.destination = mouseBehavior.mouseWorldPos;
        collision.enabled = true;

        if (distanceToDestination < 5f)
        {
            currentState = ArmyState.Idle;
        }

        if (keyboard.rKey.wasPressedThisFrame)
        {
            currentState = ArmyState.Running;
        }

        if (mouseBehavior.isAttackValid)
        {
            currentState = ArmyState.Hostile;
        }

        if (distanceToEnemy < attackDistance)
        {
            currentState = ArmyState.Attacking;
        }
    }

    void HandleRunState()
    {
        agent.speed = runSpeed;
        agent.destination = mouseBehavior.mouseWorldPos;

        if (keyboard.rKey.wasPressedThisFrame)
        {
            currentState = ArmyState.Marching;
        }

        if (distanceToDestination < 5f)
        {
            currentState = ArmyState.Idle;
        }

        if (mouseBehavior.isAttackValid)
        {
            currentState = ArmyState.Hostile;
        }

        if (distanceToEnemy < attackDistance)
        {
            currentState = ArmyState.Attacking;
        }
    }

    void HandleHostileState()
    {
        agent.speed = runSpeed;
        agent.destination = cacheTarget.targetOffSetPoint;

        if (distanceToEnemy < attackDistance)
        {
            currentState = ArmyState.Attacking;
        }

        if (mouseBehavior.isDestinationValid)
        {
            currentState = ArmyState.Marching;
        }
    }

    void HandleAttackState()
    {
        agent.destination = new Vector3(this.transform.position.x, this.transform.position.y, this.transform.position.z + 8f);
        agent.speed = 0f;
        collision.enabled = false;
        agent.enabled = false;

        foreach (Transform child in this.transform)
        {
            child.transform.GetComponent<Collider>().enabled = true;
        }


        if (mouseBehavior.isDestinationValid)
        {
            currentState = ArmyState.Marching;
        }
    }

    #endregion

    void CacheComponents()
    {
        agent = GetComponent<NavMeshAgent>();
        mouseBehavior = FindAnyObjectByType<PlayerMouseBehavior>();
        mesh = GetComponent<MeshRenderer>();

        crusader = FindObjectsByType<Crusader>(FindObjectsSortMode.InstanceID);

        collision = GetComponent<Collider>();

        currentState = ArmyState.Idle;

        foreach (Transform child in this.transform)
        {
            child.transform.GetComponent<Collider>().enabled = false;
        }

        cacheTarget = GetComponent<CacheTargetCF>();

        if (cacheTarget == null)
        {
            cacheTarget = gameObject.AddComponent<CacheTargetCF>();
        }

        mesh.enabled = false;
        agent.autoBraking = false;
        agent.updateRotation = false;
        agent.stoppingDistance = 0f;
    }

    float CacheUnitHealth()
    {
        try
        {
            float health = 0f;

            for (int i = 0; i < crusader.Length; i++)
            {
                if (crusader[i].GetComponent<Health>() != null)
                {
                    health += crusader[i].GetComponent<Health>().health;
                }
            }

            return health;
        }

        catch (NullReferenceException ex)
        {
            Debug.Log("Bug is: " + ex);

            return 0f;
        }
    }
}
