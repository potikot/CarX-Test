using UnityEngine;

namespace CarXTest
{
    [CreateAssetMenu(menuName = "Config/Monster/General", order = -10)]
    public class MonsterConfigSO : ScriptableObject
    {
        [Min(0)] public int MaxHealth;
        public BaseMonsterMovementConfigSO Movement;
    }
}