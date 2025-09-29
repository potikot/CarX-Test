using UnityEngine;

namespace CarXTest
{
    [CreateAssetMenu(menuName = "Config/Monster/Movement/Linear")]
    public class LinearMonsterMovementConfigSO : BaseMonsterMovementConfigSO
    {
        [Header("Linear Movement")]
        [Min(0)] public float ReachDistance = 0.1f;
        
        public override MovementType Type => MovementType.Linear;
    }
}