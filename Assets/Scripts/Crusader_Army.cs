using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class Crusader_Army : Crusader_Faction
{
    [Header("AI")]
    public ArmyState currentState;
    public NavMeshAgent agent;
    public float runSpeed = 6f;
    public float marchSpeed = 3f;
    public Crusader[] crusader;
    public float totalHealth;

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
        HandleStates();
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

    #region State Behaviour

    void HandleIdleState()
    {
        float moreDistance = Vector3.Distance(this.transform.position, closestArmy.transform.position);

        agent.speed = 0f;
        agent.destination = this.transform.position;

        if (mouseBehavior.isDestinationValid)
        {
            currentState = ArmyState.Marching;
        }

        if (moreDistance < 5f || mouseBehavior.isAttackValid)
        {
            currentState = ArmyState.Attacking;
        }
    }

    void HandleMarchState()
    {
        float distance = Vector3.Distance(this.transform.position, mouseBehavior.mouseWorldPos);
        float moreDistance = Vector3.Distance(this.transform.position, closestArmy.transform.position);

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

        if (moreDistance < 5f || mouseBehavior.isAttackValid)
        {
            currentState = ArmyState.Attacking;
        }
    }

    void HandleRunState()
    {
        float moreDistance = Vector3.Distance(this.transform.position, closestArmy.transform.position);

        float distance = Vector3.Distance(this.transform.position, mouseBehavior.mouseWorldPos);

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

        if (moreDistance < 5f || mouseBehavior.isAttackValid)
        {
            currentState = ArmyState.Attacking;
        }
    }

    void HandleAttackState()
    {
        //blah blah
    }

    void HandleRetreatState()
    {
        
    }

    #endregion

    float CacheHealth()
    {
        float total = 0;

        for (int i = 0; i < crusader.Length; i++)
        {
            total += crusader[i].health;
        }

        return total;
    }

    void CacheComponents()
    {
        agent = GetComponent<NavMeshAgent>();
        mouseBehavior = FindAnyObjectByType<PlayerMouseBehavior>();
        mesh = GetComponent<MeshRenderer>();

        crusader = FindObjectsByType<Crusader>(FindObjectsSortMode.InstanceID);

        currentState = ArmyState.Idle;

        totalHealth = CacheHealth();

        mesh.enabled = false;
        agent.autoBraking = false;
        agent.updateRotation = false;
        agent.stoppingDistance = 0f;
    }
}
