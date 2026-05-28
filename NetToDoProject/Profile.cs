using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetToDoProject
{
    public enum Gender
    {
        Male,
        Female
    }
    public class Profile
    {
        public Guid UserId { get; }
        public Profile(Guid userId)
        {
            UserId = userId;
        }
        public DateTime? BirthDate { get; set; }
        public Address? Address { get; set; }
        public Gender? Gender { get; set; }

        string? email;
        public string? Email
        {
            get => email;
            set
            {
                // regex validate
            }
        }

        string? phone;
        public string? Phone
        {
            get => phone;
            set
            {
                // regex validate
            }
        }
    }
}
