using System.Collections;
using System.Linq;
using UnityEngine;

namespace CarXTest
{
	public class CannonTower : BaseTower
	{
		private const float MaxRotationTolerance = 1f;
		
		[Header("Projectile")]
		[SerializeField] private TrajectoryProjectileConfigSO m_projectileConfig;
		[SerializeField] private TrajectoryProjectile m_projectilePrefab;
		[Space]
		[SerializeField] private bool m_autoDestroyProjectiles = true;
		[SerializeField] private float m_destroyProjectilesDelay = 5f;
		
		[Header("Visual")]
		[SerializeField] private Transform m_base;
		[SerializeField] private Transform m_cannon;
		[Space]
		[SerializeField] private float m_rotationSpeed = 10f;

		private Monster m_target;
		private InterceptResult m_lastInterception;
		private bool m_hasInterception;
		
		private bool IsTargetInRange => m_target != null
		                                && VectorUtils.SqrDistance(transform.position, m_target.transform.position) <= m_shootRangeSqr;
		private bool CanShoot => !m_isReloading;

		private void Update()
		{
			if (!IsTargetInRange) m_target = null;
			if (m_target == null
			    && !TrySearchTarget(out m_target))
				return;
			
			FollowTarget();
			if (CanShoot && IsRotatedTowardsTarget())
				Shoot(m_target);
		}

		protected override void Shoot(Monster target)
		{
			m_hasInterception = InterceptUtils.TryFindIntercept(m_shootPoint.position, m_projectileConfig, target, out m_lastInterception);
			if (!m_hasInterception)
				return;

			var projectile = Instantiate(m_projectilePrefab, m_shootPoint.position, Quaternion.identity);
			projectile.Initialize(m_projectileConfig);
			projectile.SetDirection(m_lastInterception.ShootDirection);

			if (m_autoDestroyProjectiles)
				Destroy(projectile.gameObject, m_destroyProjectilesDelay);

			m_isReloading = true;
			m_cooldownTimer.Restart();
		}

		private void FollowTarget()
		{
			m_hasInterception = InterceptUtils.TryFindIntercept(m_shootPoint.position, m_projectileConfig, m_target, out m_lastInterception);
			if (!m_hasInterception || VectorUtils.SqrDistance(transform.position, m_lastInterception.Point) > m_shootRangeSqr)
			{
				m_target = null;
				return;
			}

			var maxDelta = m_rotationSpeed * Time.deltaTime;
			var flatDir = new Vector3(m_lastInterception.ShootDirection.x, 0f, m_lastInterception.ShootDirection.z);
			if (flatDir.sqrMagnitude > 0.0001f)
			{
				var targetRot = Quaternion.LookRotation(flatDir);
				m_base.rotation = Quaternion.RotateTowards(m_base.rotation, targetRot, maxDelta);
			}

			var localShootDir = m_base.InverseTransformDirection(m_lastInterception.ShootDirection);
			var targetPitch = -Mathf.Atan2(localShootDir.y, new Vector2(localShootDir.x, localShootDir.z).magnitude) * Mathf.Rad2Deg;
			var cannonAngles = m_cannon.localEulerAngles;
			
			cannonAngles.x = Mathf.MoveTowardsAngle(cannonAngles.x, targetPitch, maxDelta);
			m_cannon.localEulerAngles = cannonAngles;
		}

		private bool IsRotatedTowardsTarget()
		{
			if (!m_hasInterception)
				return false;

			var neededRotation = Quaternion.LookRotation(m_lastInterception.ShootDirection);
			var angle = Quaternion.Angle(m_shootPoint.rotation, neededRotation);
			return angle <= MaxRotationTolerance;
		}
		
		protected override bool TrySearchTarget(out Monster target)
		{
			var monsters = m_spawners.SelectMany(x => x.GetMonsters());
			foreach (var monster in monsters)
			{
				if (VectorUtils.SqrDistance(transform.position, monster.transform.position) <= m_shootRangeSqr
				    && InterceptUtils.TryFindIntercept(m_shootPoint.position, m_projectileConfig, monster, out m_lastInterception)
				    && VectorUtils.SqrDistance(transform.position, m_lastInterception.Point) <= m_shootRangeSqr)
				{
					target = monster;
					return true;
				}
			}
			
			target = null;
			return false;
		}
		
		private void OnDrawGizmosSelected()
		{
			if (m_target != null)
			{
				Gizmos.color = GizmoUtils.Colors.TowerTarget;
				Gizmos.DrawSphere(m_target.CenterPoint.position + Vector3.up * 2f, GizmoUtils.Values.TowerTargetRadius);
			}
		}
	}
}