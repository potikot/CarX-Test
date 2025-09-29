using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CarXTest
{
	public class MonsterSpawner : MonoBehaviour
	{
		[Header("General")]
		[SerializeField] private MonsterConfigSO[] m_monsterConfigs;
		[SerializeField] private Monster m_monsterPrefab;
		[Space]
		[SerializeField] private float m_spawnInterval = 1.5f;
		
		[Header("Linear Movement")]
		[SerializeField] private Transform m_moveTarget;
		
		[Header("Waypoint Movement")]
		[SerializeField] private Transform[] m_waypoints;

		private readonly List<Monster> m_monsters = new();

		private IntervalTimer m_intervalTimer;

		private void Awake()
		{
			ServiceLocator.RegisterAsList(typeof(List<MonsterSpawner>), this);
		}

		private void Start()
		{
			SetupIntervalTimer();
		}

		public List<Monster> GetMonsters() => m_monsters;

		private void SetupIntervalTimer()
		{
			var timerManager = ServiceLocator.Get<TimerManager>();
			m_intervalTimer = timerManager.CreateIntervalTimer(m_spawnInterval, -1);
			m_intervalTimer.OnInterval += Spawn;
			m_intervalTimer.Start();
		}
		
		private void Spawn()
		{
			var monsterInstance = Instantiate(m_monsterPrefab, transform.position, Quaternion.identity);
			var config = m_monsterConfigs.Random();

			monsterInstance.Initialize(config, GenerateMovement(config, monsterInstance));
			monsterInstance.OnDie += m => m_monsters.Remove(m);

			m_monsters.Add(monsterInstance);
		}
		
		private BaseMonsterMovement GenerateMovement(MonsterConfigSO config, Monster monster)
		{
			var movementConfig = config.Movement;
			switch (movementConfig.Type)
			{
				case MovementType.Linear:
					return new LinearMonsterMovement(m_moveTarget.position, monster, movementConfig);
				case MovementType.Circular:
					var towers = FindObjectsOfType<BaseTower>();
					return new CircularMonsterMovement(towers.Random().transform.position, transform.position.y, monster, movementConfig);
				case MovementType.WaypointPath:
					return new WaypointPathMonsterMovement(m_waypoints.Select(x => x.position).ToArray(), monster, movementConfig);
				default:
					Debug.LogError($"Unsupported movement type: {movementConfig.Type}");
					return null;
			}
		}

		private void OnDrawGizmosSelected()
		{
			Gizmos.color = GizmoUtils.Colors.Waypoint;
			foreach (var point in m_waypoints)
				Gizmos.DrawSphere(point.position, GizmoUtils.Values.WaypointRadius);
		}
	}
}