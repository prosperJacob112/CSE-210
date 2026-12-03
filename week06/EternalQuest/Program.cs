// My personal creativity was that I added a Negative Goal type for tracking bad habits.
// Recording one deducts points from the user's score.

using System;

public class Program
{
    public static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine($"Score: {manager.GetScore()} | Level: {manager.GetLevel()}");
            Console.WriteLine("1. Create a new goal");
            Console.WriteLine("2. Show goals");
            Console.WriteLine("3. Record an event");
            Console.WriteLine("4. Save goals");
            Console.WriteLine("5. Load goals");
            Console.WriteLine("6. Quit");

            int choice = ReadInt("Choose an option: ");

            switch (choice)
            {
                case 1:
                    CreateGoal(manager);
                    break;
                case 2:
                    manager.DisplayGoals();
                    break;
                case 3:
                    manager.DisplayGoals();
                    int goalNumber = ReadInt("Which goal did you accomplish? ");
                    manager.RecordEvent(goalNumber);
                    break;
                case 4:
                    manager.SaveGoals("goals.txt");
                    break;
                case 5:
                    manager.LoadGoals("goals.txt");
                    break;
                case 6:
                    running = false;
                    break;
                default:
                    Console.WriteLine("Please choose a number from 1 to 6.");
                    break;
            }
        }

        Console.WriteLine("Goodbye!");
    }

    private static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine();
        Console.WriteLine("What kind of goal do you want to create?");
        Console.WriteLine("1. Simple goal");
        Console.WriteLine("2. Eternal goal");
        Console.WriteLine("3. Checklist goal");
        Console.WriteLine("4. Negative habit goal");

        int goalType = ReadInt("Choose a goal type: ");
        string name = ReadText("Enter the goal name: ");
        string description = ReadText("Enter a description: ");

        int points = ReadInt(
            goalType == 4
                ? "How many points should this habit cost? "
                : "How many points is it worth? ");

        if (goalType == 1)
        {
            manager.AddGoal(new SimpleGoal(name, description, points));
        }
        else if (goalType == 2)
        {
            manager.AddGoal(new EternalGoal(name, description, points));
        }
        else if (goalType == 3)
        {
            int targetCount = ReadInt("How many times must you complete it? ");
            int bonusPoints = ReadInt("How many bonus points for reaching the target? ");

            manager.AddGoal(
                new ChecklistGoal(name, description, points, targetCount, bonusPoints));
        }
        else if (goalType == 4)
        {
            manager.AddGoal(new NegativeGoal(name, description, points));
        }
        else
        {
            Console.WriteLine("That goal type is not valid. Choose 1 to 4.");
            return;
        }

        Console.WriteLine("Goal created.");
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (int.TryParse(input, out int number))
            {
                return number;
            }

            Console.WriteLine("Please enter a whole number.");
        }
    }

    private static string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? "";
    }
}