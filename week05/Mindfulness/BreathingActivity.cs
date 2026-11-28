using System;
using System.Threading;

public class BreathingActivity : Activity
{
    // Guides the user through alternating breathing intervals.
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.",
            0)
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(Duration);
        bool breatheIn = true;

        while (DateTime.Now < endTime)
        {
            int remainingTime = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);
            if (remainingTime <= 0)
            {
                break;
            }

            int interval = Math.Min(breatheIn ? 4 : 6, remainingTime);
            string prompt = breatheIn ? "Breathe in ..." : "Breathe out ...";

            Console.WriteLine();
            Console.Write($"{prompt} ");
            ShowCountDown(interval);
            Console.WriteLine();

            breatheIn = !breatheIn;
        }

        DisplayEndingMessage();
    }
}