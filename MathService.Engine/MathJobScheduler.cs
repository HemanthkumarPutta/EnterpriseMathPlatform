using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MathService.Engine
{
    public class MathJobScheduler
    {
        private Timer _timer;

        public void Start()
        {
            _timer = new Timer(Execute, null, TimeSpan.Zero, TimeSpan.FromSeconds(30));
        }

        private void Execute(object state)
        {
            int value = new Random().Next(1, 100);
            int result = value * 2;


            // In real systems this would be logged
            System.Diagnostics.EventLog.WriteEntry(
            "MathService",
            $"Background job executed. Result: {result}");
        }

        public void Stop()
        {
            _timer?.Dispose();
        }
    }
}
