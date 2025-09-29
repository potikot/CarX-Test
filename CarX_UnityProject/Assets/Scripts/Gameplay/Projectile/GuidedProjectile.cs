using UnityEngine;

namespace CarXTest
{
	public class GuidedProjectile : BaseProjectile
	{
		private const float MaxDistanceTolerance = 0.1f;
		
		private Transform m_target;

		private void Update()
		{
			if (m_target == null)
			{
				Destroy(gameObject);
				return;
			}

			var velocity = Time.deltaTime * m_speed * (m_target.position - transform.position).normalized;
			var newPos = transform.position + velocity;
			transform.position = VectorUtils.SqrDistance(m_target.position, newPos) <= MaxDistanceTolerance * MaxDistanceTolerance
				? m_target.position : newPos;
		}

		public void SetTarget(Transform target)
		{
			m_target = target;
		}
	}
}