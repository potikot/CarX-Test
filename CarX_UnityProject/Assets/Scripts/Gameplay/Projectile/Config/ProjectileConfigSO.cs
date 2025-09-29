using UnityEngine;

namespace CarXTest
{
    [CreateAssetMenu(menuName = "Config/Projectile/Base Projectile", order = -10)]
    public class ProjectileConfigSO : ScriptableObject
    {
        public int Damage = 10;
        public float Speed = 10f;
    }
}