using System;

// Delegate definition for the match timer
public delegate void TimeControlDelegate(string matchType, int remainingMinutes);

public class BjjMatch
{
    // Private delegate field to store methods (Your "verideposu")
    private TimeControlDelegate _dataStorage;

    // Event with custom add and remove accessors
    public event TimeControlDelegate EventTimeControl
    {
        add
        {
            _dataStorage += value; // Adding a new subscriber
            Console.WriteLine("A user has logged in.");
        }
        remove
        {
            _dataStorage -= value; // Removing a subscriber
            Console.WriteLine("A user has logged out.");
        }
    }

    // Method to finish the match
    public void FinishTime(string type, int time)
    {
        int finishedTime = 0; // Target time to end

        // Logic from your project: check for "nogi" and time 0
        if (type == "nogi" && time == finishedTime)
        {
            if (_dataStorage != null) // Check if there are any subscribers
            {
                // Trigger the event
                _dataStorage.Invoke(type, time);
            }
        }
    }
}

public class Athletes
{
    // Response from the coach
    public void CoachReaction(string matchType, int remainingMin)
    {
        Console.WriteLine("Congratulations Ahmet, it was a good performance!");
    }

    // Response from the student
    public void StudentReaction(string matchType, int remainingMin)
    {
        Console.WriteLine("Well done brother!");
    }

    // Update for the scoreboard
    public void ScoreboardUpdate(string matchType, int remainingMin)
    {
        Console.WriteLine("We have reached the end of the No-Gi match, time is up.");
    }
}

public class Program
{
    public static void Main()
    {
        // Creating objects
        BjjMatch match1 = new BjjMatch();
        Athletes athlete1 = new Athletes();

        // Subscribing methods to the event
        match1.EventTimeControl += athlete1.CoachReaction;
        match1.EventTimeControl += athlete1.StudentReaction;
        match1.EventTimeControl += athlete1.ScoreboardUpdate;

        // Running the match finish logic
        match1.FinishTime("nogi", 0);
    }
}