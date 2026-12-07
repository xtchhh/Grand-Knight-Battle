using System;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;
using XandersDebugTools;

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
    public float totalHealth;
    public float cachedHealth;
    private MeshRenderer mesh;

    [Header("State")]
    private Navigation navPosition;
    private bool canTransition = true;

    [Header("Transitions")]
    public float transitionTimer;
    //public float transitionTime;
    //private bool canGenerateRandomAttack = true;
    //public int randomStateIndex;
    float transitionTime = 0f;
    bool canGeneratePosition = true;
    bool canGenerateNumber = true;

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
        cachedHealth = CacheUnitHealth();
    }

    void Awake()
    {
        CacheComponents();
    }

    void Update()
    {
        HandleStates();
        XandersDebugTools.DebugTools.DrawVectorPoints(this.transform.position, cacheTarget.targetOffSetPoint, Color.rebeccaPurple);

        distanceToDestination = GetDistance(this.transform.position, agent.destination);
        distanceToEnemy = GetDistance(this.transform.position, cacheTarget.targetOffSetPoint);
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

    float GetDistance(Vector3 position1, Vector3 position2)
    {
        return Vector3.Distance(position1, position2);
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
            if (distanceToEnemy < 100f)
            {
                currentState = ArmyState.Hostile;
                
            }
            else if (distanceToEnemy > 100f)
            {
                currentState = ArmyState.Marching;
                timer = 0f;
                canGenerateNumber = true;
            }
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

        if (distanceToEnemy < 5f)
        {
            currentState = ArmyState.Attacking;
            canGenerateNumber = true;
        }
    }

    void HandleHostileState()
    {
        agent.speed = runSpeed;
        agent.destination = cacheTarget.targetOffSetPoint;

        if (distanceToEnemy < 5f)
        {
            currentState = ArmyState.Attacking;
        }
    }

    void HandleAttackState()
    {
        //complex attack stuff

        // if (total health < cached health)
        {
            //enter retreat state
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

    float CacheUnitHealth()
    {
        try
        {
            float health = 0f;

            for (int i = 0; i < skeleton.Length; i++)
            {
                if (skeleton[i].GetComponent<Health>() != null)
                {
                    health += skeleton[i].GetComponent<Health>().health;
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
