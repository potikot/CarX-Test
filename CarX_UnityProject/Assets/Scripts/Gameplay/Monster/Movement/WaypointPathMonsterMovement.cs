using System;
using UnityEngine;

namespace CarXTest
{
    public class WaypointPathMonsterMovement : BaseMonsterMovement
    {
        public override event Action OnTargetReached;

        private readonly Vector3[] m_waypoints;

        private readonly float m_reachDistance;
        private readonly float m_reachDistanceSqr;
        private readonly bool m_restartOnComplete;
        
        protected int m_waypointIndex;
        protected Vector3 m_direction;
        protected Vector3 m_velocity;
        
        public override MovementType Type => MovementType.WaypointPath;
        public override Vector3 Velocity => m_velocity;

        public WaypointPathMonsterMovement(Vector3[] waypoints, Monster owner, BaseMonsterMovementConfigSO config) : base(owner, config)
        {
            m_waypoints = waypoints;
            m_waypointIndex = 0;
            m_direction = (m_waypoints[m_waypointIndex] - m_owner.transform.position).normalized;

            if (TypeUtils.IsNotType(config, out WaypointPathMonsterMovementConfigSO wpmc, true))
                return;

            m_restartOnComplete = wpmc.RestartOnComplete;
            m_reachDistance = wpmc.ReachDistance;
            m_reachDistanceSqr = m_reachDistance * m_reachDistance;
            
            m_owner.transform.position = m_waypoints[0];
            TargetReached();
        }

        public override void Update(float dt)
        {
            if (!m_enabled) return;
            if (m_hasAcceleration)
                m_currentSpeed += m_acceleration * dt;

            m_velocity = m_currentSpeed * m_direction;
            Vector3 offset = dt * m_velocity;

            float sqrDistance = VectorUtils.SqrDistance(m_owner.transform.position, m_waypoints[m_waypointIndex]);
            if (sqrDistance <= m_reachDistanceSqr || sqrDistance <= offset.sqrMagnitude)
            {
                m_owner.transform.position = m_waypoints[m_waypointIndex];
                TargetReached();
                return;
            }

            m_owner.transform.position += offset;
        }

        public override bool CalculateFuturePosition(float additionalTime, out Vector3 position)
        {
            position = Vector3.zero;
            if (!m_enabled) return false;

            float deltaMagnitudeSqr = m_hasAcceleration switch
            {
                true => m_currentSpeed * additionalTime + 0.5f * m_acceleration * additionalTime * additionalTime,
                false => m_currentSpeed * additionalTime
            };
            deltaMagnitudeSqr *= deltaMagnitudeSqr;
            
            Vector3 fromWaypoint = m_owner.transform.position;
            float remainingDistanceSqr = VectorUtils.SqrDistance(fromWaypoint, m_waypoints[m_waypointIndex]);
            int toWaypointIndex = m_waypointIndex;

            while (remainingDistanceSqr < deltaMagnitudeSqr)
            {
                deltaMagnitudeSqr -= remainingDistanceSqr;
                fromWaypoint = m_waypoints[toWaypointIndex];
                if (!m_waypoints.InRange(++toWaypointIndex))
                {
                    if (!m_restartOnComplete)
                    {
                        position = m_waypoints[^1];
                        return false;
                    }
                    toWaypointIndex = 0;
                }
                remainingDistanceSqr = VectorUtils.SqrDistance(fromWaypoint, m_waypoints[toWaypointIndex]);
            }

            position = fromWaypoint + Mathf.Sqrt(deltaMagnitudeSqr) * (m_waypoints[toWaypointIndex] - fromWaypoint).normalized;
            return true;
        }

        protected override void TargetReached()
        {
            if (m_waypoints.InRange(++m_waypointIndex))
            {
                m_direction = (m_waypoints[m_waypointIndex] - m_owner.transform.position).normalized;
                return;
            }
            if (m_restartOnComplete)
            {
                m_waypointIndex = 0;
                m_direction = (m_waypoints[m_waypointIndex] - m_owner.transform.position).normalized;
                return;
            }

            m_enabled = false;
            m_waypointIndex = 0;
            m_currentSpeed = m_speed;
            m_velocity = Vector3.zero;
            OnTargetReached?.Invoke();
        }
    }
}