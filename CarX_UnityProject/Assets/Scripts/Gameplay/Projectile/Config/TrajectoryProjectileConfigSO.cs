using UnityEngine;

namespace CarXTest
{
    [CreateAssetMenu(menuName = "Config/Projectile/Trajectory Projectile")]
    public class TrajectoryProjectileConfigSO : ProjectileConfigSO
    {
        public TrajectoryType Trajectory = TrajectoryType.Linear;
        public Vector3 Gravity = Physics.gravity;
    }
}