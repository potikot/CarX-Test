using UnityEngine;

namespace CarXTest
{
    public abstract class BaseMonsterMovementConfigSO : ScriptableObject
    {
        [Header("General")]
        [SerializeField, Min(0)] protected float m_speed;

        [Header("Acceleration")]
        [SerializeField] protected bool m_hasAcceleration;
        [SerializeField] protected float m_acceleration;

        public virtual float Speed => m_speed;
        
        public virtual bool HasAcceleration => m_hasAcceleration;
        public virtual float Acceleration => m_acceleration;
        
        public abstract MovementType Type { get; }
    }
}