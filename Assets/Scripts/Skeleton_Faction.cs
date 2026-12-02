using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Skeleton_Faction : Entity
{
    [Header("Health")]
    public float health = 100f;

    [Header("Enemy Collection")]

    protected Crusader_Faction[] enemiesArray;
    protected List <Crusader_Faction> enemies;

    protected void CacheEnemy()
    {
        enemiesArray = FindObjectsByType<Crusader_Faction>(FindObjectsSortMode.InstanceID);
        enemies = enemiesArray.ToList();
    }

    protected Crusader_Faction ClosestEnemy()
    {
        float distanceToEnemy = 0f;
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
        return enemy;
    }
}