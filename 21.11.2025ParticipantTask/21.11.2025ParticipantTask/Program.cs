using _21._11._2025ParticipantTask;

public class Program
{
    public static void Main(string[] args)
    { 
        Event event1 = new Event("C# devoloper day");

        Participant participant1 = new Participant("A", "a@gmail.com");
        Participant participant2 = new Participant("B", "b@gmail.com");
        Participant participant3 = new Participant("AA", "a@gmail.com");
        Participant participant4 = new Participant("C", "c@gmail.com");

        Console.WriteLine($"Qeydiyyat 1: {event1.RegisterParticipant(participant1)}");
        Console.WriteLine($"Qeydiyyat 2: {event1.RegisterParticipant(participant2)}");
        Console.WriteLine($"Qeydiyyat 3: {event1.RegisterParticipant(participant3)}");
        Console.WriteLine($"Qeydiyyat 4: {event1.RegisterParticipant(participant4)}");

        Console.WriteLine("----------------------------------------------------------------------------------");

        Event.PrintAttendees(event1.GetAllAttendees());
    }
}