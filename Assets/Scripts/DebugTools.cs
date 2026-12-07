using UnityEngine;

namespace XandersDebugTools
{
    public static class DebugTools
    {
        public static void DrawVectorPoints(Vector3 point_1, Vector3 point_2, Color drawColor)
        {
            Debug.DrawLine(point_1, point_2, drawColor);
        }

        public static void DrawVectorDirection(Vector3 startPosition, Vector3 endDirection, Color drawColor)
        {
            Debug.DrawLine(startPosition, startPosition + endDirection, drawColor);
        }

        public static void DrawVectorDirection(Vector3 startPosition, Vector3 endDirection, float scaleDirectionSize, Color drawColor)
        {
            Debug.DrawLine(startPosition, (startPosition + endDirection) * scaleDirectionSize, drawColor);
        }
    }
}



