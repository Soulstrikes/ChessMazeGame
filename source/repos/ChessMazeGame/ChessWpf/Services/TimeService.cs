using System;
using System.Windows.Threading;

namespace ChessWPF.Services
{
    public interface ITimerService
    {
        void Start();
        void Stop();
        int ElapsedSeconds { get; }
    }

    public class TimerService : ITimerService
    {
        private readonly DispatcherTimer timer;
        private DateTime startTime;
        private int accumulatedSeconds;

        public int ElapsedSeconds => accumulatedSeconds + (int)(DateTime.Now - startTime).TotalSeconds;

        public TimerService()
        {
            timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            timer.Tick += (_, __) => { /* optional UI update via event */ };
        }

        public void Start()
        {
            startTime = DateTime.Now;
            timer.Start();
        }

        public void Stop()
        {
            timer.Stop();
            accumulatedSeconds += (int)(DateTime.Now - startTime).TotalSeconds;
        }
    }
}
