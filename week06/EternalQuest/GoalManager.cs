using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine("\n=== ETERNAL QUEST ===");
            DisplayPlayerInfo();
            Console.WriteLine("\nMenu:");
            Console.WriteLine("1. Create a new goal");
            Console.WriteLine("2. List goals");
            Console.WriteLine("3. Record an event");
            Console.WriteLine("4. Save goals");
            Console.WriteLine("5. Load goals");
            Console.WriteLine("6. Quit");
            int choice = ReadInt("Select an option: ", 1, 6);

            switch (choice)
            {
                case 1: CreateGoal(); break;
                case 2: ListGoalDetails(); break;
                case 3: RecordEvent(); break;
                case 4: SaveGoals(); break;
                case 5: LoadGoals(); break;
                case 6: running = false; Console.WriteLine("Keep moving forward on your quest!"); break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = (_score / 500) + 1;
        int pointsIntoLevel = _score % 500;
        string rank = GetRank(level);
        Console.WriteLine($"Score: {_score} points | Level {level}: {rank} | {pointsIntoLevel}/500 points to next level");
    }

    private string GetRank(int level)
    {
        if (level >= 10) return "Quest Master";
        if (level >= 7) return "Champion";
        if (level >= 4) return "Pathfinder";
        return "Apprentice";
    }

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have not created any goals yet.");
            return;
        }

        Console.WriteLine("\nYour goals:");
        foreach (Goal goal in _goals)
        {
            Console.WriteLine(goal.GetDetailsString());
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("\nGoal types:");
        Console.WriteLine("1. Simple goal");
        Console.WriteLine("2. Eternal goal");
        Console.WriteLine("3. Checklist goal");
        int type = ReadInt("Which type of goal would you like to create? ", 1, 3);

        string name = ReadNonEmptyText("What is the name of your goal? ");
        string description = ReadNonEmptyText("What is a short description? ");
        int points = ReadInt("How many points should this goal be worth? ", 1, 1000000);

        if (type == 1)
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == 2)
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else
        {
            int target = ReadInt("How many times must it be completed? ", 1, 1000000);
            int bonus = ReadInt("How many bonus points should be awarded at the target? ", 0, 1000000);
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }

        Console.WriteLine("Goal created successfully.");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("Create a goal before recording an event.");
            return;
        }

        Console.WriteLine("\nThe goals are:");
        ListGoalNames();
        int selection = ReadInt("Which goal did you accomplish? ", 1, _goals.Count);
        Goal selectedGoal = _goals[selection - 1];

        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("That goal is already complete. No additional points were awarded.");
            return;
        }

        int pointsEarned = selectedGoal.RecordEvent();
        _score += pointsEarned;
        Console.WriteLine($"Well done! You earned {pointsEarned} points.");
        if (selectedGoal is ChecklistGoal && selectedGoal.IsComplete())
        {
            Console.WriteLine("Checklist target reached! Your completion bonus is included.");
        }
        DisplayPlayerInfo();
    }

    public void SaveGoals()
    {
        string filename = ReadNonEmptyText("Enter a filename to save to (for example goals.txt): ");
        try
        {
            List<string> lines = new List<string>();
            lines.Add($"SCORE|{_score}");
            foreach (Goal goal in _goals)
            {
                lines.Add(goal.GetStringRepresentation());
            }
            File.WriteAllLines(filename, lines);
            Console.WriteLine($"Goals and score saved to {filename}.");
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Could not save the file: {exception.Message}");
        }
    }

    public void LoadGoals()
    {
        string filename = ReadNonEmptyText("Enter the filename to load (for example goals.txt): ");
        try
        {
            if (!File.Exists(filename))
            {
                Console.WriteLine("That file could not be found.");
                return;
            }

            string[] lines = File.ReadAllLines(filename);
            List<Goal> loadedGoals = new List<Goal>();
            int loadedScore = 0;

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                if (parts[0] == "SCORE")
                {
                    if (parts.Length >= 2) loadedScore = int.Parse(parts[1]);
                    continue;
                }

                Goal loadedGoal = CreateGoalFromSaveLine(parts);
                if (loadedGoal != null) loadedGoals.Add(loadedGoal);
            }

            _goals = loadedGoals;
            _score = loadedScore;
            Console.WriteLine($"Loaded {_goals.Count} goal(s). Your score is {_score}.");
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Could not load the file. Check that it contains valid saved goal data. Details: {exception.Message}");
        }
    }

    private Goal CreateGoalFromSaveLine(string[] parts)
    {
        string type = parts[0];
        if (parts.Length < 4) throw new FormatException("A goal record is missing information.");

        string name = Decode(parts[1]);
        string description = Decode(parts[2]);
        int points = int.Parse(parts[3]);

        if (type == "SIMPLE")
        {
            if (parts.Length != 5) throw new FormatException("Invalid simple goal record.");
            SimpleGoal goal = new SimpleGoal(name, description, points);
            goal.SetComplete(bool.Parse(parts[4]));
            return goal;
        }
        if (type == "ETERNAL")
        {
            if (parts.Length != 4) throw new FormatException("Invalid eternal goal record.");
            return new EternalGoal(name, description, points);
        }
        if (type == "CHECKLIST")
        {
            if (parts.Length != 7) throw new FormatException("Invalid checklist goal record.");
            int completed = int.Parse(parts[4]);
            int target = int.Parse(parts[5]);
            int bonus = int.Parse(parts[6]);
            ChecklistGoal goal = new ChecklistGoal(name, description, points, target, bonus);
            goal.SetProgress(completed);
            return goal;
        }

        throw new FormatException("Unknown goal type in save file.");
    }

    private string Decode(string value)
    {
        return System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(value));
    }

    private int ReadInt(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            int number;
            if (int.TryParse(input, out number) && number >= minimum && number <= maximum)
            {
                return number;
            }
            Console.WriteLine($"Please enter a whole number from {minimum} to {maximum}.");
        }
    }

    private string ReadNonEmptyText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(value)) return value.Trim();
            Console.WriteLine("This field cannot be empty. Please try again.");
        }
    }
}
