using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetToDoProject
{
    public class User
    {
        public Guid Id { get; }
        public string Login { get; set; } = null!;
        public string Password { get; set; } = null!;

        public Profile? Profile { get; set; }

        public User() { }
    }
}
