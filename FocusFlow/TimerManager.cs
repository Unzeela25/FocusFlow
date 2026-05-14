using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;

namespace FocusFlow
{
    public class TimerManager
    {
        private static readonly Lazy<TimerManager> _instance = new Lazy<TimerManager>(() => new TimerManager());
        private System.Threading.Timer _timer;
        private int _remainingSeconds;
        public bool IsRunning { get; private set; }

        private TimerManager() { }

        public static TimerManager Instance => _instance.Value;

        public int RemainingSeconds => _remainingSeconds;

        public void Start(int totalSeconds, TimerCallback callback)
        {
            if (IsRunning)
                return;

            _remainingSeconds = totalSeconds;
            IsRunning = true;

            _timer = new System.Threading.Timer(callback, null, 1000, 1000);
        }

        public void Tick()
        {
            if (!IsRunning) return;

            _remainingSeconds--;
            if (_remainingSeconds <= 0)
            {
                Stop();
            }
        }

        public void Stop()
        {
            IsRunning = false;
            _remainingSeconds = 0;
            _timer?.Dispose();
            _timer = null;
        }
    }
}