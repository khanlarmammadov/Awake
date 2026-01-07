using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Awake
{
    class Program
    {
        [DllImport("kernel32.dll")]
        private static extern ExecutionState SetThreadExecutionState(ExecutionState esFlags);

        // Flags that control system sleep behavior
        [Flags]
        private enum ExecutionState : uint
        {
            ES_CONTINUOUS = 0x80000000,
            ES_SYSTEM_REQUIRED = 0x00000001,
            ES_DISPLAY_REQUIRED = 0x00000002
        }

        static void Main()
        {
            Console.WriteLine("Awake activated. Press Ctrl+C to exit.");

            // Prevent sleep + display timeout
            SetThreadExecutionState(
                ExecutionState.ES_CONTINUOUS |
                ExecutionState.ES_SYSTEM_REQUIRED |
                ExecutionState.ES_DISPLAY_REQUIRED
            );

            // Keep process alive
            try
            {
                while (true)
                {
                    Task.Delay(TimeSpan.FromSeconds(59));
                }
            }
            finally
            {
                // Restore default behavior on exit
                SetThreadExecutionState(ExecutionState.ES_CONTINUOUS);
            }
        }
    }
}
