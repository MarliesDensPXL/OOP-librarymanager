using LibraryManager.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Domain.Common
{
    public abstract class LibraryItem : Entity
    {
        public string? Title { get; set; }
        public int? Year { get; set; }
        public string? Location { get; set; }
        public string? Genre { get; set; }

        public override string ToString()
        {
            return $""""
                {Title} ({Year}) 
                    Genre: {Genre}
                    Locatie: {Location}
                """";
        }
    }
}
