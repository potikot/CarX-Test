using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CarXTest
{
    public abstract class BaseTower : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] protected Transform m_shootPoint;
        
        [SerializeField] protected float m_shootInterval = 0.5f;
        [SerializeField] protected float m_shootRange = 4f;
        
        protected float m_shootRangeSqr;
        
        protected List<MonsterSpawner> m_spawners;
        
        protected TimerManager m_timerManager;
        protected CountdownTimer m_cooldownTimer;
        protected bool m_isReloading;

        private void OnValidate()
        {
            m_shootRangeSqr = m_shootRange * m_shootRange;
        }

        private void Awake()
        {
            m_shootRangeSqr = m_shootRange * m_shootRange;
        }

        protected virtual void Start()
        {
            m_spawners = ServiceLocator.Get<List<MonsterSpawner>>();
            m_timerManager = ServiceLocator.Get<TimerManager>();
            CreateTimer();
        }

        private void OnDestroy()
        {
            var timerManager = ServiceLocator.Get<TimerManager>();
            timerManager.Remove(m_cooldownTimer);
        }
        
        protected abstract void Shoot(Monster target);
        
        protected virtual bool TrySearchTarget(out Monster target)
        {
            var monsters = m_spawners.SelectMany(x => x.GetMonsters());
            foreach (var monster in monsters)
            {
                if (VectorUtils.SqrDistance(transform.position, monster.transform.position) <= m_shootRangeSqr)
                {
                    target = monster;
                    return true;
                }
            }
			
            target = null;
            return false;
        }

        protected virtual void CreateTimer()
        {
            m_cooldownTimer = m_timerManager.CreateCountdownTimer(m_shootInterval, false);
            m_cooldownTimer.OnExpired += () => m_isReloading = false;
            m_cooldownTimer.Start();
        }
        
        protected virtual void OnDrawGizmos()
        {
            Gizmos.color = GizmoUtils.Colors.TowerRange;
            Gizmos.DrawWireSphere(transform.position, m_shootRange);
            
            if (m_shootPoint != null)
            {
                Gizmos.color = GizmoUtils.Colors.ProjectileSpawn;
                Gizmos.DrawSphere(m_shootPoint.position, GizmoUtils.Values.ProjectileSpawnRadius);
            }
        }
    }
}