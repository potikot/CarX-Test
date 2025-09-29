using System;

namespace CarXTest
{
    public class CountdownTimer : ITimer
    {
        public event Action OnStarted;
        public event Action<float> OnTick;
        public event Action OnExpired;

        public bool IsRunning { get; private set; }
        public float Duration { get; private set; }
        public float RemainingTime { get; private set; }
        
        public bool AutoRestart { get; set; }
        public bool AutoRemove { get; set; }
        public UpdateType UpdateType { get; }
        
        public CountdownTimer(float duration, UpdateType updateType)
        {
            Duration = duration;
            RemainingTime = duration;

            AutoRemove = true;
            UpdateType = updateType;
        }

        public void Start()
        {
            if (IsRunning) return;
            Restart();
        }

        public void Start(float duration)
        {
            if (IsRunning || duration <= 0f) return;
            Duration = duration;
            Restart();
        }

        public void Restart()
        {
            IsRunning = true;
            RemainingTime = Duration;
            OnStarted?.Invoke();
        }

        public void Pause() => IsRunning = false;

        public void Resume() => IsRunning = true;

        public bool Tick(float dt)
        {
            if (!IsRunning)
                return false;

            RemainingTime = Math.Max(RemainingTime - dt, 0f);
            OnTick?.Invoke(dt);

            return RemainingTime <= 0f
                   && Expire();
        }

        private bool Expire()
        {
            IsRunning = false;
            OnExpired?.Invoke();
            
            if (AutoRestart)
                Restart();
            return !AutoRestart && AutoRemove;
        }
    }
}