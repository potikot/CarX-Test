using UnityEngine;

namespace CarXTest
{
	[RequireComponent(typeof(Rigidbody))]
	public class TrajectoryProjectile : BaseProjectile
	{
		private Rigidbody m_rigidbody;
		private Vector3 m_direction;

		private TrajectoryType m_trajectory;
		private Vector3 m_gravity;
		private Vector3 m_velocity;
		
		private void Awake()
		{
			m_rigidbody = GetComponent<Rigidbody>();
		}

		private void FixedUpdate()
		{
			float fdt = Time.fixedDeltaTime;
			if (m_trajectory == TrajectoryType.Ballistic)
				m_velocity += fdt * m_gravity;

			m_rigidbody.MovePosition(m_rigidbody.position + fdt * m_velocity);
		}

		public override void Initialize(ProjectileConfigSO config)
        {
        	base.Initialize(config);
	        if (TypeUtils.IsNotType(config, out TrajectoryProjectileConfigSO tpc, true))
		        return;

	        m_trajectory = tpc.Trajectory;
	        m_gravity = tpc.Gravity;
        }

		public void SetDirection(Vector3 dir)
		{
			m_direction = dir.normalized;
			m_velocity = m_speed * m_direction;
		}
	}
}