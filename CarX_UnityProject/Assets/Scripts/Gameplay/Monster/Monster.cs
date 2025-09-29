using System;
using UnityEngine;

namespace CarXTest
{
	[RequireComponent(typeof(Rigidbody))]
	public class Monster : MonoBehaviour, IHittable
	{
		public event Action<Monster> OnDie;

		[SerializeField] private Transform m_centerPoint;
		
		private int m_maxHP = 30;
		private int m_hp;

		private TimerManager m_timerManager;
		private Stopwatch m_updateStopwatch;

		public Transform CenterPoint => m_centerPoint;
		public Vector3 CenterOffset => m_centerPoint.position - transform.position;

		public BaseMonsterMovement Movement { get; private set; }
		
		private void Awake()
		{
			m_hp = m_maxHP;
		}

		private void Start()
		{
			m_timerManager = ServiceLocator.Get<TimerManager>();
			m_updateStopwatch = m_timerManager.CreateStopwatch(UpdateType.FixedUpdate);
			m_updateStopwatch.OnTick += OnUpdate;
			if (Movement != null)
				m_updateStopwatch.Start();
		}

		public void Hit(int damage)
		{
			if (damage <= 0f || m_hp <= 0)
				return;

			m_hp -= damage;
			if (m_hp <= 0)
				Die();
		}

		public void Initialize(MonsterConfigSO config, BaseMonsterMovement movement)
		{
			m_maxHP = config.MaxHealth;
			m_hp = config.MaxHealth;

			Movement = movement;
			Movement.OnTargetReached += Die;

			m_updateStopwatch?.Restart();
		}

		private void OnUpdate(float dt) => Movement?.Update(dt);

		private void Die()
		{
			m_updateStopwatch.OnTick -= OnUpdate;
			m_timerManager.Remove(m_updateStopwatch);
			
			OnDie?.Invoke(this);
			Destroy(gameObject);
		}
	}
}