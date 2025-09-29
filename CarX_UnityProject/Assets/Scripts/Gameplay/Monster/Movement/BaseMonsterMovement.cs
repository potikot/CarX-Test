using System;
using UnityEngine;

namespace CarXTest
{
    public abstract class BaseMonsterMovement
    {
        public abstract event Action OnTargetReached;
		
        protected readonly Monster m_owner;
        
        protected readonly float m_speed;
        protected readonly bool m_hasAcceleration;
        protected readonly float m_acceleration;

        protected bool m_enabled = true;
        
        protected float m_currentSpeed;
        
        public abstract MovementType Type { get; }
        public abstract Vector3 Velocity { get; }
        
        protected BaseMonsterMovement(Monster owner, BaseMonsterMovementConfigSO config)
        {
            m_owner = owner;

            m_speed = config.Speed;
            m_hasAcceleration = config.HasAcceleration;
            m_acceleration = config.Acceleration;
            
            m_currentSpeed = m_speed;
        }

        public abstract void Update(float dt);
        public abstract bool CalculateFuturePosition(float additionalTime, out Vector3 position);
        protected abstract void TargetReached();
    }

}