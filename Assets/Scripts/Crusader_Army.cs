using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class Crusader_Army : Crusader_Faction
{
    [Header("AI")]
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float marchSpeed = 3f;
    public ArmyState currentState;
    private NavMeshAgent agent;
    private float distance;

    public Crusader[] crusader;
    public float totalHealth;
    public float cachedHealth;
    private MeshRenderer mesh;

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
        Retreating
    }

    void Start()
    {
        cachedHealth = CacheUnitHealth();
    }

    void Awake()
    {
        CacheComponents();
    }

    void Update()
    {
        HandleStates();
        distance = GetDistance(this.transform.position, mouseBehavior.mouseWorldPos);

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
            case ArmyState.Retreating:
                HandleRetreatState();
                break;
        }
    }

    float GetDistance(Vector3 position1, Vector3 position2)
    {
        return Vector3.Distance(position1, position2);
    }

    #region State Behaviour

    void HandleIdleState()
    {
        agent.speed = 0f;
        agent.destination = this.transform.position;

        if (mouseBehavior.isDestinationValid)
        {
            currentState = ArmyState.Marching;
        }
    }

    void HandleMarchState()
    {
        agent.speed = marchSpeed;
        agent.destination = mouseBehavior.mouseWorldPos;

        if (distance < 5f)
        {
            currentState = ArmyState.Idle;
        }

        if (keyboard.rKey.wasPressedThisFrame)
        {
            currentState = ArmyState.Running;
        }

        if (totalHealth < cachedHealth / 2f)
        {
            currentState = ArmyState.Retreating;
        }
    }

    void HandleRunState()
    {
        agent.speed = runSpeed;
        agent.destination = mouseBehavior.mouseWorldPos;

        if (currentState == ArmyState.Running && keyboard.rKey.wasPressedThisFrame)
        {
            currentState = ArmyState.Marching;
        }

        if (distance < 5f)
        {
            currentState = ArmyState.Idle;
        }
    }

    void HandleAttackState()
    {
        
    }

    void HandleRetreatState()
    {
        
    }

    #endregion

    void CacheComponents()
    {
        agent = GetComponent<NavMeshAgent>();
        mouseBehavior = FindAnyObjectByType<PlayerMouseBehavior>();
        mesh = GetComponent<MeshRenderer>();

        crusader = FindObjectsByType<Crusader>(FindObjectsSortMode.InstanceID);

        currentState = ArmyState.Idle;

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
