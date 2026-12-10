using System;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;
using DrawDebugTools;

public class Skeleton_Army : MonoBehaviour
{
    [Header("AI")]
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float marchSpeed = 3f;
    public ArmyState currentState;
    private NavMeshAgent agent;
    private float distanceToDestination;
    private float distanceToEnemy;
    private CacheTargetSF cacheTarget;
    [SerializeField] private float timer;

    public Skeleton[] skeleton;
    public float runTimeHealth;
    public float cachedHealth;
    private MeshRenderer mesh;

    [Header("State Transition Members")]
    [SerializeField] private float transitionTime;
    [SerializeField] private float attackDistance = 5f;
    [SerializeField] private float hostileDistance = 100f;
    private bool canGenerateNumber = true;
    private Navigation navPosition;

    public enum ArmyState
    {
        None,
        Idle,
        Marching,
        Hostile,
        Attacking,
        Retreating
    }

    void Start()
    {
        cachedHealth = CacheUnitHealth(ref skeleton);
    }

    void Awake()
    {
        CacheComponents();
        distanceToEnemy = attackDistance + 1f;
    }

    void Update()
    {
        HandleStates();

        DrawDebugTools.DebugTools.DrawVectorPoints(this.transform.position, cacheTarget.closestMassTarget.transform.position, Color.red);
        distanceToDestination = XandersAITools.AI_Tools.GetDistance(this.transform.position, agent.destination);
        distanceToEnemy = XandersAITools.AI_Tools.GetDistance(this.transform.position, cacheTarget.closestMassTarget.transform.position);
        runTimeHealth = CacheUnitHealth(ref skeleton);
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
            case ArmyState.Hostile:
                HandleHostileState();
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
        agent.speed = 0f;
        agent.destination = new Vector3(this.transform.position.x, this.transform.position.y, this.transform.position.z + 6f);

        if (canGenerateNumber)
        {
            transitionTime = Random.Range(5f, 20f);
            canGenerateNumber = false;
        }

        timer += Time.deltaTime;

        if (timer > transitionTime)
        {
            if (distanceToEnemy < hostileDistance)
            {
                currentState = ArmyState.Hostile;
            }
            else
            {
                currentState = ArmyState.Marching;
                timer = 0f;
                canGenerateNumber = true;
            }
        }

        if (distanceToEnemy < attackDistance)
        {
            currentState = ArmyState.Attacking;
        }
    }

    void HandleMarchState()
    {
        agent.speed = marchSpeed;

        if (canGenerateNumber)
        {
            agent.destination = navPosition.GetDestination();
            canGenerateNumber = false;
        }

        if (distanceToDestination < 4f)
        {
            currentState = ArmyState.Idle;
            canGenerateNumber = true;
        }

        if (distanceToEnemy < attackDistance)
        {
            currentState = ArmyState.Attacking;
            canGenerateNumber = true;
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
    }

    void HandleAttackState()
    {
        agent.speed = 0f;
        agent.destination = this.transform.position;

        if (runTimeHealth < cachedHealth/2f)
        {
            currentState = ArmyState.Retreating;
        }
    }

    void HandleRetreatState()
    {
        //TBA
    }

    #endregion

    void CacheComponents()
    {
        agent = GetComponent<NavMeshAgent>();
        mesh = GetComponent<MeshRenderer>();
        navPosition = gameObject.AddComponent<Navigation>();

        skeleton = FindObjectsByType<Skeleton>(FindObjectsSortMode.InstanceID);

        currentState = ArmyState.Idle;

        cacheTarget = GetComponent<CacheTargetSF>();

        if (cacheTarget == null)
        {
            cacheTarget = gameObject.AddComponent<CacheTargetSF>();
        }

        mesh.enabled = false;
        agent.autoBraking = false;
        agent.updateRotation = false;
        agent.stoppingDistance = 0f;
    }

    float CacheUnitHealth(ref Skeleton[] units)
    {
        try
        {
            float health = 0f;

            for (int i = 0; i < units.Length; i++)
            {
                if (units[i].GetComponent<Health>() != null)
                {
                    health += units[i].GetComponent<Health>().health;
                }
                else
                {
                    Debug.Log("Nada");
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
