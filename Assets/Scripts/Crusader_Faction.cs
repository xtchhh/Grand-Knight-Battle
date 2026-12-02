using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Crusader_Faction : MonoBehaviour
{
    [Header("Enemy Collection")]
    private Skeleton_Faction[] enemiesArray;
    private Skeleton_Army[] enemyArmy;

    private List<Skeleton_Faction> enemies;
    protected Skeleton_Faction closestEnemy;
    protected Skeleton_Army closestArmy;

    private void CacheEnemy()
    {
        enemyArmy = FindObjectsByType<Skeleton_Army>(FindObjectsSortMode.InstanceID);
        enemiesArray = FindObjectsByType<Skeleton_Faction>(FindObjectsSortMode.InstanceID);
        enemies = enemiesArray.ToList();
    }

    void Awake()
    {
        CacheEnemy();
        InvokeRepeating(nameof(closestArmy), 0f, 2f);
    }

    protected void ClosestEnemy()
    {
        float distanceToEnemy = 0;
        Skeleton_Faction enemy = null;
        float closest = Mathf.Infinity;

        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i] == null)
            {
                continue;
            }

            distanceToEnemy = Vector3.Distance(this.transform.position, enemies[i].transform.position);

            if (distanceToEnemy < closest)
            {
                closest = distanceToEnemy;
                enemy = enemies[i];
            }
        }
        closestEnemy = enemy;
    }
    
    protected void ClosestArmy()
    {
        float distanceToArmy = 0;
        Skeleton_Army army = null;
        float closest = Mathf.Infinity;

        for (int i = 0; i < enemyArmy.Length; i++)
        {
            if (enemies[i] == null)
            {
                continue;
            }

            distanceToArmy = Vector3.Distance(this.transform.position, enemyArmy[i].transform.position);

            if (distanceToArmy < closest)
            {
                closest = distanceToArmy;
                army = enemyArmy[i];
            }
        }
        closestArmy = army;
    }
}