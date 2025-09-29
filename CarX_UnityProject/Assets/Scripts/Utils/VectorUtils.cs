using UnityEngine;

namespace CarXTest
{
    public static class VectorUtils
    {
        public static float SqrDistance(Vector3 from, Vector3 to)
        {
            return (to - from).sqrMagnitude;
        }
    }
}