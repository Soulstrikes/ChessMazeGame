using ChessWpf.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessWpf.Services
{
    public class StatusLoggerService : ILogger
    {
        public void Log(string message)
        {
            StatusLogger.Log(message);
        }
    }

}
