using LibraryManager.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Domain.Entities
{
    public class Member : Entity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get => $"{FirstName} {LastName}"; }

        public Member(Guid id, string firstName, string lastName) 
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
        }

        public Member(string firstName, string lastName) : this(Guid.NewGuid(), firstName, lastName)
        {
        }
    }
}
