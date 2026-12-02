using UnityEngine;
using UnityEngine.AI;

public class Skeleton_Army : MonoBehaviour
{
    [Header("AI")]
    public ArmyState currentState;
    public NavMeshAgent agent;

    private MeshRenderer mesh;

    public enum ArmyState
    { 
        None,
        Idle,
        Moving,
        Running,
        Attacking,
        Retreating
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        CacheComponents();
    }

    // Update is called once per frame
    void Update()
    {
        //TransitionState();
    }

    /*void TransitionState()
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
    }*/

    void CacheComponents()
    {
        agent = GetComponent<NavMeshAgent>();
        mesh = GetComponent<MeshRenderer>();

        mesh.enabled = false;
        agent.autoBraking = false;
        agent.updateRotation = false;
        agent.stoppingDistance = 0f;
    }
}
