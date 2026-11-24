using UnityEngine;
using UnityEngine.AI;

public class Army : MonoBehaviour
{
    [Header("AI")]
    public ArmyState currentState;
    public NavMeshAgent agent;

    private MeshRenderer mesh;

    [Header("Mouse Input")]
    public PlayerMouseBehavior mouseBehavior;

    public enum ArmyState
    { 
        Idle,
        Moving,
        Running,
        Attacking
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        CacheComponents();
    }

    // Update is called once per frame
    void Update()
    {
        TransitionState();
    }

    void TransitionState()
    {
        if (mouseBehavior.isDestinationValid)
        {
            agent.destination = mouseBehavior.mouseWorldPos;
            agent.speed = 4f;
            currentState = ArmyState.Moving;
        }

        if (this.transform.position == mouseBehavior.mouseWorldPos)
        {
            agent.destination = this.transform.position;
        }
    }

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
}
