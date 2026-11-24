using UnityEngine;

public class AI_Tools
{
    public static Vector3 GetDirectionToDestination(ref Vector3 destination, ref Vector3 currentPosition)
    {
        return (destination - currentPosition).normalized;
    }
}
