using UnityEngine;

namespace CarXTest
{
    [CreateAssetMenu(menuName = "Config/Monster/Movement/Circular")]
    public class CircularMonsterMovementConfigSO : BaseMonsterMovementConfigSO
    {
        [Header("Circular Movement")]
        [Min(0)] public float Radius;

        public override float Speed => m_speed * Mathf.Deg2Rad;
        public override float Acceleration => m_acceleration * Mathf.Deg2Rad;

        public override MovementType Type => MovementType.Circular;
    }
}