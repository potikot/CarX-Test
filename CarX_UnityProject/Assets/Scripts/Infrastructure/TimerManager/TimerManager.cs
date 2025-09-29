using System;
using System.Collections.Generic;
using UnityEngine;

namespace CarXTest
{
    public enum UpdateType
    {
        Update = 0,
        FixedUpdate = 1
    }
    
    public class TimerManager : MonoBehaviour
    {
        private readonly List<ITimer> m_updateTimers = new();
        private readonly List<ITimer> m_fixedUpdateTimers = new();

        private void Awake()
        {
            ServiceLocator.Register(this);
        }

        public CountdownTimer CreateCountdownTimer(float duration, bool autoRemove = true, bool autoRestart = false, UpdateType updateType = UpdateType.Update)
        {
            var timer = new CountdownTimer(duration, updateType)
            {
                AutoRestart = autoRestart,
                AutoRemove = autoRemove
            };
            
            GetTimersOfType(updateType).Add(timer);
            return timer;
        }

        public IntervalTimer CreateIntervalTimer(float interval, int maxIntervals, UpdateType updateType = UpdateType.Update)
        {
            var timer = new IntervalTimer(interval, maxIntervals, updateType);
            GetTimersOfType(updateType).Add(timer);
            return timer;
        }

        public Stopwatch CreateStopwatch(UpdateType updateType = UpdateType.Update)
        {
            var timer = new Stopwatch(updateType);
            GetTimersOfType(updateType).Add(timer);
            return timer;
        }
        
        public bool Remove(ITimer timer)
        {
            return GetTimersOfType(timer.UpdateType)
                .Remove(timer);
        }
        
        private void Update()
        {
            float dt = Time.deltaTime;
            for (int i = 0; i < m_updateTimers.Count; i++)
                if (m_updateTimers[i].Tick(dt))
                    m_updateTimers.RemoveAt(i--);
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            for (int i = 0; i < m_fixedUpdateTimers.Count; i++)
                if (m_fixedUpdateTimers[i].Tick(dt))
                    m_fixedUpdateTimers.RemoveAt(i--);
        }
        
        private List<ITimer> GetTimersOfType(UpdateType updateType)
        {
            return updateType switch
            {
                UpdateType.Update => m_updateTimers,
                UpdateType.FixedUpdate => m_fixedUpdateTimers,
                _ => throw new ArgumentOutOfRangeException(nameof(updateType), updateType, null)
            };
        }
    }
}