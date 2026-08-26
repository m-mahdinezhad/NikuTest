using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Domain.Models
{

    public class User
    {
        public Guid Id { get; private set; }
        public string FullName { get; private set; } = null!; 
        public string Mobile { get; private set; } = null!;
        public bool IsActive { get; private set; }

        // سازنده مورد نیاز EF Core
        private User() { }

        // سازنده غنی دامین
        public User(Guid id, string fullName, string mobile, bool isActive = true)
        {
            Id = id;
            FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
            Mobile = mobile ?? throw new ArgumentNullException(nameof(mobile));
            IsActive = isActive;
        }
    }
}

