using System;

namespace CarXTest
{
    public class Stopwatch : ITimer
    {
        public event Action OnStarted;
        public event Action<float> OnTick;
        public event Action OnExpired;
        
        public bool IsRunning { get; private set; }
        public float Elapsed { get; private set; }

        public UpdateType UpdateType { get; }
        
        public Stopwatch(UpdateType updateType)
        {
            UpdateType = updateType;
        }
        
        public void Start()
        {
            if (IsRunning) return;
            Restart();
        }

        public void Restart()
        {
            IsRunning = true;
            OnStarted?.Invoke();
        }

        public void Pause() => IsRunning = false;

        public void Resume() => IsRunning = true;

        public bool Tick(float dt)
        {
            if (!IsRunning)
                return false;

            Elapsed += dt;
            OnTick?.Invoke(dt);
            return false;
        }

        private bool Expire()
        {
            IsRunning = false;
            OnExpired?.Invoke();
            return true;
        }
    }
}