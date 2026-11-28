public class ReflectingActivity : Activity
{
    // Guides reflection with prompts and follow-up questions.
    private readonly List<string> _prompts;
    private readonly List<string> _questions;
    private List<string> _unusedPrompts;
    private List<string> _unusedQuestions;
    private readonly Random _random;

    public ReflectingActivity()
        : base(
            "Reflecting Activity",
            "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.",
            0)
    {
        _random = new Random();

        _prompts =
        [
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something really difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you did something truly selfless."
        ];
        _questions =
        [
            "Why was this experience meaningful to you?",
            "Have you ever done anything like this before?",
            "How did you get started?",
            "How did you feel when it was complete?",
            "What made this time different than other times when you were not as successful?",
            "What is your favorite thing about this experience?",
            "What could you learn from this experience that applies to other situations?",
            "What did you learn about yourself through this experience?",
            "How can you keep this experience in mind in the future?"
        ];

        _unusedPrompts = [.. _prompts];
        _unusedQuestions = [.. _questions];
    }
    public void Run()
    {
        DisplayStartingMessage();

        string selectPrompt = GetNextPrompt();
        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();
        Console.WriteLine($" --- {selectPrompt} ---");
        Console.WriteLine();
        Console.WriteLine("When you have something in mind, press enter to continue.");
        Console.ReadLine();

        Console.WriteLine("Now ponder on each of the following questions as they relate to this experience.");
        Console.Write("You may begin in: ");
        ShowCountDown(5);
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }

        DateTime endTime = DateTime.Now.AddSeconds(Duration);

        while (DateTime.Now < endTime)
        {
            int remainingSeconds = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);
            if (remainingSeconds <= 0)
            {
                break;
            }

            string question = GetNextQuestion();
            Console.Write($"> {question} ");
            int pauseSeconds = Math.Min(8, remainingSeconds);
            ShowSpinner(pauseSeconds);
            Console.WriteLine();
        }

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

    private string GetNextQuestion()
    {
        if (_unusedQuestions.Count == 0)
        {
            _unusedQuestions = [.. _questions];
        }

        int index = _random.Next(_unusedQuestions.Count);
        string chosen = _unusedQuestions[index];
        _unusedQuestions.RemoveAt(index);
        return chosen;
    }
}
