using System;
using System.Collections.Generic;
using System.Threading;

public class Activity
{
    // Provides shared timing and display behavior for mindfulness activities.
    private readonly string _name;
    private readonly string _description;
    private int _duration;

    public Activity(string name, string description, int duration)
    {
        _name = name;
        _description = description;
        _duration = duration;
    }
    protected int Duration
    {
        get { return _duration; }
        set { _duration = value; }
    }
    protected string Name
    {
        get { return _name; }
    }
    public void DisplayStartingMessage()
    {
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }
        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();
        Console.WriteLine("How long, in seconds, would you like for your session?");

        string input = Console.ReadLine();
        if (int.TryParse(input, out int seconds) && seconds > 0)
        {
            _duration = seconds;
        }
        else
        {
            Console.WriteLine("Invalid input; defaulting session duration to 30 seconds.");
            Thread.Sleep(1500);
            _duration = 30;
        }
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }
        Console.WriteLine("Get ready...");
        ShowSpinner(4);
    }
    public void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Well done!!");
        ShowSpinner(3);
        Console.WriteLine();
        Console.WriteLine($"You have completed another {_duration} seconds of the {_name}.");
        ShowSpinner(4);
    }
    public void ShowSpinner(int seconds)
    {
        List<string> spinnerFrames = new List<string> { "|", "/", "-", "\\" };
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        int frameIndex = 0;

        while (DateTime.Now < endTime)
        {
            string frame = spinnerFrames[frameIndex % spinnerFrames.Count];
            Console.Write(frame);
            Thread.Sleep(250);
            Console.Write("\b");
            frameIndex++;
        }

        Console.Write(" \b");
    }
    public void ShowCountDown(int seconds)
    {
        for (int i = seconds; i >= 1; i--)
        {
            string countText = i.ToString();
            Console.Write(countText);
            Thread.Sleep(1000);

            // Erase each character of the countdown number clearly with backspaces.
            for (int c = 0; c < countText.Length; c++)
            {
                Console.Write("\b \b");
            }
        }
    }
}