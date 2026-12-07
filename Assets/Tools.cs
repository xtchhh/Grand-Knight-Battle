using UnityEngine;
using System.Collections.Generic;

namespace XandersTools
{
    public class AI_Tools
    {
        public static Vector3 GetDirection(Vector3 destination, Vector3 currentPosition)
        {
            return (destination - currentPosition).normalized;
        }

        public static float GetDistance(Vector3 position1, Vector3 position2)
        {
            return Vector3.Distance(position1, position2);
        }

        public static Entity GetClosestEnemy(float detectRange, Vector3 currentPosition, ref Entity entity, ref List<Entity> entities)
        {
            Entity closestEntity = null;
            entity = null;

            for (int i = 0; i < entities.Count; i++)
            {
                if (entities[i] == null)
                {
                    continue;
                }

                float distanceToEntity = Vector3.Distance(currentPosition, entities[i].transform.position);

                if (distanceToEntity < detectRange)
                {
                    detectRange = distanceToEntity;
                    entity = entities[i];
                }
            }
            return closestEntity = entity;
        }
    }
}


