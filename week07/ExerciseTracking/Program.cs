using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // A List<Activity> can hold Running, Cycling, and Swimming objects.
        // This demonstrates polymorphism: the same GetSummary call works
        // with each activity, while its calculations come from the correct
        // derived class through overridden methods.

        List<Activity> activities = new List<Activity>();

        Running running = new Running(new DateTime(2026, 12, 1), 30, 3.0);
        Cycling cycling = new Cycling(new DateTime(2026, 12, 2), 30, 12.0);
        Swimming swimming = new Swimming(new DateTime(2026, 12, 3), 30, 40);

        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
