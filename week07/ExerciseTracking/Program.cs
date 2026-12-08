using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        Running running = new Running(new DateTime(2026, 12, 9), 30, 4.2);
        Cycling cycling = new Cycling(new DateTime(2026, 12, 9), 30, 16.6);
        Swimming swimming = new Swimming(new DateTime(2026, 12, 9),30, 28);

        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}