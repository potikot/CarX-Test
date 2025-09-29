using System;
using UnityEngine;

namespace CarXTest
{
    public class LinearMonsterMovement : BaseMonsterMovement
    {
        public override event Action OnTargetReached;
        
        private readonly float m_reachDistance;
        private readonly float m_reachDistanceSqr;
        
        protected Vector3 m_targetPosition;
        protected Vector3 m_direction;
        protected Vector3 m_velocity;

        public override MovementType Type => MovementType.Linear;
        public override Vector3 Velocity => m_velocity;

        public LinearMonsterMovement(Vector3 targetPosition, Monster owner, BaseMonsterMovementConfigSO config) : base(owner, config)
        {
            m_targetPosition = targetPosition;
            m_direction = (targetPosition - owner.transform.position).normalized;
            
            if (TypeUtils.IsNotType(config, out LinearMonsterMovementConfigSO lmc, true))
                return;

            m_reachDistance = lmc.ReachDistance;
            m_reachDistanceSqr = m_reachDistance * m_reachDistance;
        }

        public override void Update(float dt)
        {
            if (!m_enabled) return;
            if (m_hasAcceleration)
                m_currentSpeed += m_acceleration * dt;

            m_velocity = m_currentSpeed * m_direction;
            Vector3 offset = dt * m_velocity;

            float sqrDistance = VectorUtils.SqrDistance(m_owner.transform.position, m_targetPosition);
            if (sqrDistance <= m_reachDistanceSqr || sqrDistance <= offset.sqrMagnitude)
            {
                m_owner.transform.position = m_targetPosition;
                TargetReached();
                return;
            }

            m_owner.transform.position += offset;
        }

        public override bool CalculateFuturePosition(float additionalTime, out Vector3 position)
        {
            position = Vector3.zero;
            if (!m_enabled) return false;

            float deltaMagnitude = m_hasAcceleration switch
            {
                true => m_currentSpeed * additionalTime + 0.5f * m_acceleration * additionalTime * additionalTime,
                false => m_currentSpeed * additionalTime
            };

            float sqrRemainingDistance = VectorUtils.SqrDistance(m_owner.transform.position, m_targetPosition);
            if (sqrRemainingDistance <= deltaMagnitude * deltaMagnitude)
                position = m_targetPosition;
            else
                position = m_owner.transform.position + deltaMagnitude * m_direction;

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