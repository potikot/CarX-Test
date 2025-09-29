using System;
using UnityEngine;

namespace CarXTest
{
    public class CircularMonsterMovement : BaseMonsterMovement
    {
        public override event Action OnTargetReached;

        private readonly Vector3 m_center;
        private readonly float m_radius;
        
        private Vector3 m_position;
        private Vector3 m_velocity;
        private float m_angle;

        private Rigidbody m_rigidbody;
        
        public override MovementType Type => MovementType.Circular;
        public override Vector3 Velocity => m_velocity;

        public CircularMonsterMovement(Vector3 center, float y, Monster owner, BaseMonsterMovementConfigSO config) : base(owner, config)
        {
            m_rigidbody = owner.GetComponent<Rigidbody>();
            m_center = center;
            m_position.y = y;
            
            if (TypeUtils.IsNotType(config, out CircularMonsterMovementConfigSO cmc, true))
                return;

            m_radius = cmc.Radius;
            
            if (CalculateFuturePosition(0f, out Vector3 startPos))
                owner.transform.position = startPos;
        }
        
        public override void Update(float dt)
        {
            if (!m_enabled) return;
            if (m_hasAcceleration)
                m_currentSpeed += m_acceleration * dt;

            m_angle += m_currentSpeed * dt;
            m_position.x = Mathf.Cos(m_angle) * m_radius;
            m_position.z = Mathf.Sin(m_angle) * m_radius;
            m_velocity = m_center + m_position - m_rigidbody.position;

            m_rigidbody.MovePosition(m_rigidbody.position + m_velocity);
        }

        public override bool CalculateFuturePosition(float additionalTime, out Vector3 position)
        {
            position = m_rigidbody.position;
            if (!m_enabled) return false;

            float deltaAngle = m_hasAcceleration switch
            {
                true => m_currentSpeed * additionalTime + 0.5f * m_acceleration * additionalTime * additionalTime,
                false => m_currentSpeed * additionalTime
            };

            float angle = m_angle + deltaAngle;
            position = m_center + new Vector3(
                Mathf.Cos(angle) * m_radius,
                m_position.y,
                Mathf.Sin(angle) * m_radius);
            
            return true;
        }

        protected override void TargetReached()
        {
            m_enabled = false;
            m_currentSpeed = m_speed;
            m_velocity = Vector3.zero;
            OnTargetReached?.Invoke();
        }
    }
}