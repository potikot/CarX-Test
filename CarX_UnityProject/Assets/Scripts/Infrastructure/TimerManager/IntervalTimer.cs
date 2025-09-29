using System;

namespace CarXTest
{
    public class IntervalTimer : ITimer
    {
        public event Action OnStarted;
        public event Action<float> OnTick;
        public event Action OnExpired;
        public event Action OnInterval;

        private float m_remainingTime;
        
        public bool IsRunning { get; private set; }
        public bool IsEndless { get; private set; }
        
        public float Interval { get; private set; }
        public int MaxIntervals { get; private set; }
        public int IntervalsCount { get; private set; }
        
        public float Elapsed { get; private set; }
        
        public UpdateType UpdateType { get; }
        
        public IntervalTimer(float interval, int maxIntervals, UpdateType updateType)
        {
            Interval = interval;
            MaxIntervals = maxIntervals;
            UpdateType = updateType;
            
            IsEndless = maxIntervals <= 0;
        }

        public void Start()
        {
            if (IsRunning) return;
            Restart();
        }

        public void Start(float interval)
        {
            if (IsRunning || interval <= 0f) return;
            Restart();
        }

        public void Restart()
        {
            IsRunning = true;
            Elapsed = 0f;
            IntervalsCount = 0;
            m_remainingTime = Interval;
            OnStarted?.Invoke();
        }

        public void Pause() => IsRunning = false;

        public void Resume() => IsRunning = true;

        public bool Tick(float dt)
        {
            if (!IsRunning)
                return false;

            Elapsed += dt;
            m_remainingTime = Math.Max(m_remainingTime - dt, 0f);
            OnTick?.Invoke(dt);

            return m_remainingTime <= 0f
                   && Expire();
        }

        private bool Expire()
        {
            IsRunning = false;
            OnInterval?.Invoke();
            IntervalsCount++;

            bool restart = IsEndless || IntervalsCount <= MaxIntervals;
            if (restart)
                Restart();
            else
                OnExpired?.Invoke();

            return !restart;
        }
    }
}