using System.Diagnostics;

// Exceeding Requirements Summary:
// 1. Non-repeating prompt/question pools per session: ReflectingActivity and ListingActivity
//    cycle through all available prompts and reflection questions before reshuffling.
// 2. Session activity log & persistence: Tracks completed activity counts and elapsed time
//    per activity, and saves/loads those entries in "mindfulness_log.txt".
// 3. Multi-digit countdown erasure: ShowCountDown erases multi-character numbers cleanly
//    using repeated "\b \b" sequences.

class Program
{
    private const string LogFileName = "mindfulness_log.txt";

    static void Main()
    {
        Dictionary<string, int> sessionCounts = new()
        {
            { "Breathing Activity", 0 },
            { "Reflecting Activity", 0 },
            { "Listing Activity", 0 }
        };
        Dictionary<string, TimeSpan> sessionDurations = new()
        {
            { "Breathing Activity", TimeSpan.Zero },
            { "Reflecting Activity", TimeSpan.Zero },
            { "Listing Activity", TimeSpan.Zero }
        };

        LoadLog(LogFileName);

        bool running = true;
        while (running)
        {
            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. View session summary & saved log");
            Console.WriteLine("  5. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();
            if (choice is null)
            {
                break;
            }

            switch (choice)
            {
                case "1":
                    BreathingActivity breathing = new();
                    RunActivity(breathing.Run, "Breathing Activity", sessionCounts, sessionDurations);
                    break;

                case "2":
                    ReflectingActivity reflecting = new();
                    RunActivity(reflecting.Run, "Reflecting Activity", sessionCounts, sessionDurations);
                    break;

                case "3":
                    ListingActivity listing = new();
                    RunActivity(listing.Run, "Listing Activity", sessionCounts, sessionDurations);
                    break;

                case "4":
                    if (!Console.IsOutputRedirected)
                    {
                        Console.Clear();
                    }
                    Console.WriteLine("Current Session Completed Activities:");
                    foreach (KeyValuePair<string, int> entry in sessionCounts)
                    {
                        Console.WriteLine(
                            $"  - {entry.Key}: {entry.Value} session(s), {sessionDurations[entry.Key].TotalSeconds:F1} seconds");
                    }
                    Console.WriteLine();
                    DisplaySavedLog(LogFileName);
                    Console.WriteLine("\nPress Enter to return to the menu...");
                    Console.ReadLine();
                    break;

                case "5":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Please select a valid option (1-5).");
                    System.Threading.Thread.Sleep(1200);
                    break;
            }
        }
    }

    private static void RunActivity(
        Action runActivity,
        string activityName,
        Dictionary<string, int> sessionCounts,
        Dictionary<string, TimeSpan> sessionDurations)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        runActivity();
        stopwatch.Stop();

        sessionCounts[activityName]++;
        sessionDurations[activityName] += stopwatch.Elapsed;
        AppendToLog(LogFileName, activityName, stopwatch.Elapsed);
    }

    private static void LoadLog(string filePath)
    {
        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, $"# Mindfulness Activity Log - Started {DateTime.Now:yyyy-MM-dd HH:mm:ss}{Environment.NewLine}");
        }
    }

    private static void AppendToLog(string filePath, string activityName, TimeSpan duration)
    {
        string entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {activityName} | {duration.TotalSeconds:F1} seconds";
        File.AppendAllText(filePath, entry + Environment.NewLine);
    }

    private static void DisplaySavedLog(string filePath)
    {
        Console.WriteLine("Saved Activity Log:");
        if (File.Exists(filePath))
        {
            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                Console.WriteLine($"  {line}");
            }
        }
        else
        {
            Console.WriteLine("  No saved log entries found yet.");
        }
    }
}