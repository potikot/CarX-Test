using UnityEngine;

namespace CarXTest
{
    public static class GizmoUtils
    {
        public static class Colors
        {
            public static Color TowerRange = new(1f, 0.5f, 0f);
            public static Color TowerTarget = Color.red;
            public static Color Waypoint = Color.yellow;
            public static Color ProjectileSpawn = Color.green;
        }
        
        public static class Values
        {
            public const float WaypointRadius = 0.1f;
            public const float TowerTargetRadius = 0.1f;
            public const float ProjectileSpawnRadius = 0.1f;
        }
    }
}