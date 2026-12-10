using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using System;

public class CacheTargetSF : MonoBehaviour
{
    [Header("Enemy Target")]
    [SerializeField] private List<Crusader_Faction> entitiesDynamic;
    private Crusader_Faction entityTargetType;
    private Crusader_Faction[] entitiesFixed;

    [Header("Army Target")]
    [SerializeField] private List<Crusader_Army> massEntitiesDynamic;
    private Crusader_Army massEntityTargetType;
    private Crusader_Army[] massEntitiesFixed;

    [Header("Execution")]
    [SerializeField] private float callTime = 3f;
    [SerializeField] private float timer;

    public Crusader_Faction closestTarget { get; private set; }
    public Crusader_Army closestMassTarget { get; private set; }
    public Vector3 targetOffSetPoint { get; private set; }

    [SerializeField] private float targetOffSetZ = 5f;
    [SerializeField] private float targetOffSetX = 5f;

    void Awake()
    {
        CacheType();
        timer = callTime + 1f;
    }

    void CacheType()
    {
        entitiesFixed = FindObjectsByType<Crusader_Faction>(FindObjectsSortMode.InstanceID);
        entitiesDynamic = entitiesFixed.ToList();

        massEntitiesFixed = FindObjectsByType<Crusader_Army>(FindObjectsSortMode.InstanceID);
        massEntitiesDynamic = massEntitiesFixed.ToList();
    }

    void Update()
    {
        CallTimer(callTime);
        DefineTargetOffset(this.transform.position);
    }

    void CallTimer(float time)
    {
        timer += Time.deltaTime;

        if (timer > time)
        {
            DefineTarget(Mathf.Infinity, this.transform.position, ref entityTargetType, ref entitiesDynamic);
            DefineTarget(Mathf.Infinity, this.transform.position, ref massEntityTargetType, ref massEntitiesDynamic);

            timer = 0f;
        }
    }

    void DefineTarget(float detectRange, Vector3 currentPosition, ref Crusader_Faction entity, ref List<Crusader_Faction> entities)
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

    void DefineTarget(float detectRange, Vector3 currentPosition, ref Crusader_Army entity, ref List<Crusader_Army> entities)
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
        closestMassTarget = entity;
    }

    void DefineTargetOffset(Vector3 currentPosition, float xOffSet, float zOffSet)
    {
        BoxCollider c = closestMassTarget.GetComponent<BoxCollider>();

        Vector3 point = c.ClosestPoint(currentPosition);

        targetOffSetPoint = new Vector3(point.x + xOffSet, 0f, point.z + zOffSet);
    }

    void DefineTargetOffset(Vector3 currentPosition, float zOffSet)
    {
        BoxCollider c = closestMassTarget.GetComponent<BoxCollider>();

        Vector3 point = c.ClosestPoint(currentPosition);

        targetOffSetPoint = new Vector3(point.x, 0f, point.z + zOffSet);
    }

    void DefineTargetOffset(Vector3 currentPosition)
    {
        BoxCollider c = closestMassTarget.GetComponent<BoxCollider>();

        Vector3 point = c.ClosestPoint(currentPosition);

        targetOffSetPoint = new Vector3(point.x, 0f, point.z);
    }
}
