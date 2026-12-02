using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class Crusader_Army : Crusader_Faction
{
    [Header("AI")]
    [SerializeField] private ArmyState currentState;
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float marchSpeed = 3f;
    private NavMeshAgent agent;

    public Crusader[] crusader;
    public float totalHealth;

    private MeshRenderer mesh;

    [Header("Input")]
    private PlayerMouseBehavior mouseBehavior;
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
        totalHealth = CacheHealth();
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
        //float moreDistance = Vector3.Distance(this.transform.position, closestArmy.transform.position);

        agent.speed = 0f;
        agent.destination = this.transform.position;

        if (mouseBehavior.isDestinationValid)
        {
            currentState = ArmyState.Marching;
        }

        /*if (moreDistance < 5f || mouseBehavior.isAttackValid)
        {
            currentState = ArmyState.Attacking;
        }*/
    }

    void HandleMarchState()
    {
        float distance = Vector3.Distance(this.transform.position, mouseBehavior.mouseWorldPos);
        //float moreDistance = Vector3.Distance(this.transform.position, closestArmy.transform.position);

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

        /*if (moreDistance < 5f || mouseBehavior.isAttackValid)
        {
            currentState = ArmyState.Attacking;
        }*/
    }

    void HandleRunState()
    {
        //float moreDistance = Vector3.Distance(this.transform.position, closestArmy.transform.position);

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

        /*if (moreDistance < 5f || mouseBehavior.isAttackValid)
        {
            currentState = ArmyState.Attacking;
        }*/
    }

    void HandleAttackState()
    {
        if (totalHealth < 200f)
        {
            currentState = ArmyState.Retreating;
        }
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


        mesh.enabled = false;
        agent.autoBraking = false;
        agent.updateRotation = false;
        agent.stoppingDistance = 0f;
    }
}
