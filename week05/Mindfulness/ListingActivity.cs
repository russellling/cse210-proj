public class ListingActivity : Activity
{
    // Prompts the user to list responses during a timed session.
    private readonly List<string> _prompts;
    private List<string> _unusedPrompts;
    private readonly Random _random;
    private int _count;

    public ListingActivity()
        : base(
            "Listing Activity",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.",
            0)
    {
        _random = new Random();
        _count = 0;

        _prompts =
        [
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?"
        ];

        _unusedPrompts = [.. _prompts];
    }

    public void Run()
    {
        DisplayStartingMessage();

        string prompt = GetNextPrompt();
        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine($" --- {prompt} ---");
        Console.Write("You may begin in: ");
        ShowCountDown(5);
        Console.WriteLine();

        _count = 0;
        DateTime endTime = DateTime.Now.AddSeconds(Duration);

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            string item = Console.ReadLine();
            if (item is null)
            {
                break;
            }

            if (!string.IsNullOrWhiteSpace(item))
            {
                _count++;
            }
        }

        Console.WriteLine($"You listed {_count} items!");
        DisplayEndingMessage();
    }

    private string GetNextPrompt()
    {
        if (_unusedPrompts.Count == 0)
        {
            _unusedPrompts = [.. _prompts];
        }

        int index = _random.Next(_unusedPrompts.Count);
        string chosen = _unusedPrompts[index];
        _unusedPrompts.RemoveAt(index);
        return chosen;
    }
}