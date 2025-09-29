using UnityEngine;

namespace CarXTest
{
    [CreateAssetMenu(menuName = "Config/Monster/Movement/Waypoint Path")]
    public class WaypointPathMonsterMovementConfigSO : BaseMonsterMovementConfigSO
    {
        [Header("Waypoint Path Movement")]
        [Min(0)] public float ReachDistance = 0.1f;
        public bool RestartOnComplete;

        public override MovementType Type => MovementType.WaypointPath;
    }
}