using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _21._11._2025ParticipantTask
{
    public class Event
    {
        public string EventName { get; set; }

        private HashSet<Participant> attendees;

        public Event(string eventName)
        {
            EventName = eventName;
            attendees = new HashSet<Participant>();
        }

        public bool RegisterParticipant(Participant participant)
        {
            return attendees.Add(participant);
        }

        public static void PrintAttendees(IEnumerable<Participant> participants)
        {
            foreach (var participant in participants)
            {
                Console.WriteLine($"Name: {participant.FullName}, Email: {participant.Email}");
            }
        }

        public IEnumerable<Participant> GetAllAttendees()
        {
            return attendees;
        }
    }
}
