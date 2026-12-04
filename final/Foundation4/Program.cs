using System;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        
        List<Activity> activities = new List<Activity>
        {
            new Running("03 Nov 2022", 30, 3.0),
            new Cycling("04 Nov 2022", 30, 12.0),
            new Swimming("05 Nov 2022", 40, 40),
            new Running("06 Nov 2022", 105, 13.1)
        };

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }

        
    }
}
