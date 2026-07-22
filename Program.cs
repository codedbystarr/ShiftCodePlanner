using System;

namespace ShiftCodePlanner
{
    class Program
    {
        static void Main(string[] args)
        {
            bool keepRunning = true;
            while (keepRunning)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("=== [LAUNCHING: SHIFT-CODER PLANNER] ===");
                Console.ResetColor();

                Console.WriteLine("/\nThis tool calculates optimal coding blocks based on your sleep/shift schedules.");

                // Collect inputs from the user
                Console.Write("\nEnter your shift start time (e.g., 22:00): ");
                string shiftStartInput = Console.ReadLine();
                Console.Write("Enter your wake up time (e.g., 07:00): ");
                string sleepEndInput = Console.ReadLine();

                // Error Handling: Validates user input using TryParse to prevent application crashes
                if (!TimeSpan.TryParse(shiftStartInput, out TimeSpan shiftStart) ||
                    !TimeSpan.TryParse(sleepEndInput, out TimeSpan sleepEnd))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nError: Please use a valid 24-hour HH:MM format (like 22:00).");
                    Console.ResetColor();
                    Console.WriteLine("\nPress any key to return to Main Menu...");
                    Console.ReadKey();
                    return;
                }

                // Engineering Logic: Calculate low-fatigue energy windows
                // Window 1: Post-wakeup clarity block (1 hour after waking up)
                TimeSpan postWakeupBlock = sleepEnd.Add(TimeSpan.FromHours(1));

                // Window 2: Pre-shift focus block (2.5 hours before shift starts)
                TimeSpan preShiftBlock = shiftStart.Subtract(TimeSpan.FromHours(2.5));

                // Normalize times if they wrap past a 24-hour cycle
                if (postWakeupBlock.Days > 0) postWakeupBlock = postWakeupBlock.Subtract(TimeSpan.FromDays(1));
                if (preShiftBlock.Ticks < 0) preShiftBlock = preShiftBlock.Add(TimeSpan.FromDays(1));

                // Clean, professional data output
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n==================================================");
                Console.WriteLine("          Optimal Coding Windows Generated          ");
                Console.WriteLine("====================================================");
                Console.ResetColor();
                Console.WriteLine($"-> Post-Wakeup Energy Block: {postWakeupBlock:hh\\:mm}");
                Console.WriteLine($"-> Pre-Shift Focus Block: {preShiftBlock:hh\\:mm}");
                Console.WriteLine("-> Target Session Duration: 1 hour");
                Console.WriteLine("=====================================================");

                // Safety brake so they can read the calculation results
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nPress any key to restart...");
                Console.ResetColor();
                Console.ReadKey();
            }
        }
    }
}
