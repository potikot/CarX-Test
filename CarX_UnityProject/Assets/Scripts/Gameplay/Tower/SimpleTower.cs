using UnityEngine;

namespace CarXTest
{
	public class SimpleTower : BaseTower
	{
		[Header("Projectile")]
		[SerializeField] private ProjectileConfigSO m_projectileConfig;
		[SerializeField] private GuidedProjectile m_projectilePrefab;
		
		private void Update()
		{
			if (m_isReloading
			    || !TrySearchTarget(out Monster target))
				return;
			
			Shoot(target);
		}
		
		protected override void Shoot(Monster target)
		{
			var projectile = Instantiate(m_projectilePrefab, m_shootPoint.position, Quaternion.identity);
			projectile.Initialize(m_projectileConfig);
			projectile.SetTarget(target.CenterPoint);

			m_isReloading = true;
			m_cooldownTimer.Restart();
		}
	}
}