using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _21._11._2025ParticipantTask
{
    public class Participant
    {
        public string FullName { get; set; }

        public string Email { get; set; }

        public Participant(string fullName, string email)
        {
            FullName = fullName;
            Email = email;
        }

        public override bool Equals(object obj)
        {
            if (obj is Participant other)
            {
                return this.Email.Equals(other.Email, StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }

        public override int GetHashCode()
        {
            return this.Email.ToLower().GetHashCode();
        }
    }
}
