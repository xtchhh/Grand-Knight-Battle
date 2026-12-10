using UnityEngine;
using System.Collections.Generic;

namespace XandersAITools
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

        
    }
}


