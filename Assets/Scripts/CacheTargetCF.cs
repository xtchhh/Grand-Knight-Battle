using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;

public class CacheTargetCF : MonoBehaviour
{
    [SerializeField] private Skeleton_Faction entityTargetType;
    [SerializeField] private List<Skeleton_Faction> entitiesDynamic;
    [SerializeField] private float callTime = 3f;
    private Skeleton_Faction[] entitiesFixed;
    private float timer;

    public Entity closestTarget { get; private set; }

    void Awake()
    {
        CacheType();
        timer = callTime + 1f;
    }

    void CacheType()
    {
        entitiesFixed = FindObjectsByType<Skeleton_Faction>(FindObjectsSortMode.InstanceID);
        entitiesDynamic = entitiesFixed.ToList();
    }

    void Update()
    {
        CallTimer(callTime);
    }

    void CallTimer(float time)
    {
        timer += Time.deltaTime;

        if (timer > time)
        {
            DefineTarget(Mathf.Infinity, this.transform.position, ref entityTargetType, ref entitiesDynamic);
            timer = 0f;
        }
    }

    void DefineTarget(float detectRange, Vector3 currentPosition, ref Skeleton_Faction entity, ref List<Skeleton_Faction> entities)
    {
        entity = null;

        for (int i = 0; i < entities.Count; i++)
        {
            if (entities[i] == null)
            {
                continue;
            }

            float distanceToTarget = Vector3.Distance(this.transform.position, entities[i].transform.position);

            if (distanceToTarget < detectRange)
            {
                detectRange = distanceToTarget;
                entity = entities[i];
            }
        }
        closestTarget = entity;
    }
}
