using System;
using System.Collections.Generic;
using System.IO;

// GoalManager keeps the menu and the player's saved progress together.
public class GoalManager
{
    private List<Goal> goalList;
    private int totalPoints;

    public GoalManager()
    {
        goalList = new List<Goal>();
        totalPoints = 0;
    }

    public int Score
    {
        get { return totalPoints; }
    }

    // The Start method displays the main menu and waits for the user's choice.
    public void Start()
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine();
            Console.WriteLine($"You have {totalPoints} points.");
            Console.WriteLine($"Rank: {GetRank()}");
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            if (choice == "1")
            {
                CreateGoal();
            }
            else if (choice == "2")
            {
                ListGoalDetails();
            }
            else if (choice == "3")
            {
                SaveGoals();
            }
            else if (choice == "4")
            {
                LoadGoals();
            }
            else if (choice == "5")
            {
                RecordEvent();
            }
            else if (choice == "6")
            {
                running = false;
            }
        }
    }

    // This method asks the user for goal information and creates the selected goal type.
    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine();

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();
        Console.Write("What is the amount of points associated with this goal? ");
        int points = ReadInt();

        if (type == "1")
        {
            goalList.Add(new SimpleGoal(name, description, points));
        }
        else if (type == "2")
        {
            goalList.Add(new EternalGoal(name, description, points));
        }
        else if (type == "3")
        {
            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            int target = ReadInt();
            Console.Write("What is the bonus for accomplishing it that many times? ");
            int bonus = ReadInt();
            goalList.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else if (type == "4")
        {
            goalList.Add(new NegativeGoal(name, description, points));
        }
        else
        {
            Console.WriteLine("Invalid goal type.");
        }
    }

    // This method shows all goals and their current progress or completion state.
    public void ListGoalDetails()
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < goalList.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {goalList[i].GetDetailsString()}");
        }
    }

    // This method shows the names of the goals when the user records an event.
    public void ListGoalNames()
    {
        for (int i = 0; i < goalList.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {goalList[i].Name}");
        }
    }

    // This method records that a goal was completed and adds or subtracts points.
    public void RecordEvent()
    {
        if (goalList.Count == 0)
        {
            Console.WriteLine("There are no goals to record.");
            return;
        }

        Console.WriteLine("The goals are:");
        ListGoalNames();
        Console.Write("Which goal did you accomplish? ");
        int choice = ReadInt();

        if (choice < 1 || choice > goalList.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        int change = goalList[choice - 1].RecordEvent();
        totalPoints += change;
        if (change < 0)
        {
            Console.WriteLine($"You lost {-change} points.");
        }
        else
        {
            Console.WriteLine($"Congratulations! You have earned {change} points!");
        }
        Console.WriteLine($"You now have {totalPoints} points.");
    }

    // This method saves the score and every goal to a text file.
    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter writer = new StreamWriter(filename))
        {
            writer.WriteLine(totalPoints);
            foreach (Goal goal in goalList)
            {
                writer.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Goals saved.");
    }

    // This method reads a saved file and recreates all of the goal objects.
    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("The file could not be found.");
            return;
        }

        goalList = new List<Goal>();
        string[] lines = File.ReadAllLines(filename);
        if (lines.Length == 0)
        {
            return;
        }

        int.TryParse(lines[0], out totalPoints);

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            string[] parts = line.Split(':');
            if (parts.Length != 2)
            {
                continue;
            }

            string type = parts[0];
            string[] data = parts[1].Split(',');

            try
            {
                if (type == "SimpleGoal" && data.Length >= 4)
                {
                    SimpleGoal goal = new SimpleGoal(data[0], data[1], int.Parse(data[2]));
                    if (bool.TryParse(data[3], out bool complete) && complete)
                    {
                        goal.RecordEvent();
                    }
                    goalList.Add(goal);
                }
                else if (type == "EternalGoal" && data.Length >= 3)
                {
                    goalList.Add(new EternalGoal(data[0], data[1], int.Parse(data[2])));
                }
                else if (type == "ChecklistGoal" && data.Length >= 6)
                {
                    goalList.Add(new ChecklistGoal(
                        data[0],
                        data[1],
                        int.Parse(data[2]),
                        int.Parse(data[4]),
                        int.Parse(data[3]),
                        int.Parse(data[5])));
                }
                else if (type == "NegativeGoal" && data.Length >= 3)
                {
                    goalList.Add(new NegativeGoal(data[0], data[1], int.Parse(data[2])));
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("A line in the goal file could not be read.");
            }
        }

        Console.WriteLine("Goals loaded.");
    }

    // This extra feature gives the player a rank based on their total score.
    public string GetRank()
    {
        int level = Math.Max(0, totalPoints / 1000);
        string[] ranks = { "Seeker", "Disciple", "Hero", "Champion", "Legend", "Master" };
        int index = Math.Min(level, ranks.Length - 1);
        return $"{ranks[index]} (Level {level})";
    }

    private int ReadInt()
    {
        string input = Console.ReadLine();
        int value;
        while (!int.TryParse(input, out value) || value < 0)
        {
            Console.Write("Please enter a valid non-negative number: ");
            input = Console.ReadLine();
        }
        return value;
    }
}
