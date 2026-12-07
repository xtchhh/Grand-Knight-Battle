using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class Skeleton_Faction : Entity
{
    [Header("Enemy Collection")]
    protected Crusader_Faction[] enemiesArray;
    protected Crusader_Army[] enemyArmy;

    protected List<Crusader_Faction> enemies;
    protected Crusader_Faction closestEnemy;
    protected Crusader_Army closestArmy;

    protected void CacheEnemy()
    {
        enemyArmy = FindObjectsByType<Crusader_Army>(FindObjectsSortMode.InstanceID);
        enemiesArray = FindObjectsByType<Crusader_Faction>(FindObjectsSortMode.InstanceID);
        enemies = enemiesArray.ToList();
    }

    /*void Awake()
    {
        CacheEnemy();
    }*/

    protected void ClosestEnemy()
    {
        float distanceToEnemy = 0;
        Crusader_Faction enemy = null;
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
        Crusader_Army army = null;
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