using System;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        Address lectureAddress = new Address(
            "100 University Avenue",
            "Provo",
            "Utah",
            "USA");

        Lecture lecture = new Lecture(
            "The Future of Technology",
            "A discussion about emerging technology and society.",
            "June 15, 2027",
            "7:00 PM",
            lectureAddress,
            "Dr. Taylor Morgan",
            250);

        Address receptionAddress = new Address(
            "25 Market Street",
            "San Francisco",
            "California",
            "USA");

        Reception reception = new Reception(
            "Annual Community Reception",
            "An evening of food, conversation, and community connections.",
            "July 20, 2027",
            "6:30 PM",
            receptionAddress,
            "rsvp@example.com");

        Address outdoorAddress = new Address(
            "500 Park Road",
            "Denver",
            "Colorado",
            "USA");

        OutdoorGathering outdoorGathering = new OutdoorGathering(
            "Summer Outdoor Festival",
            "A family-friendly festival with music, games, and local vendors.",
            "August 5, 2027",
            "10:00 AM",
            outdoorAddress,
            "Sunny with a high of 78 degrees.");

        
        List<Event> events = new List<Event>
        {
            lecture,
            reception,
            outdoorGathering
        };

        foreach (Event eventItem in events)
        {
            Console.WriteLine("STANDARD DETAILS");
            Console.WriteLine(eventItem.GetStandardDetails());

            Console.WriteLine("FULL DETAILS");
            Console.WriteLine(eventItem.GetFullDetails());

            Console.WriteLine("SHORT DESCRIPTION");
            Console.WriteLine(eventItem.GetShortDescription());
            Console.WriteLine();
        }
        
    }
}
