using System;

namespace CarXTest
{
    public interface ITimer
    {
        event Action OnStarted;
        event Action<float> OnTick;
        event Action OnExpired;
        
        bool IsRunning { get; }
        UpdateType UpdateType { get; }
        
        void Start();
        void Restart();
        void Pause();
        void Resume();
        bool Tick(float dt);
    }
}