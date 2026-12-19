using LibraryManager.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Domain.Common
{
    public abstract class LibraryItem : Entity
    {
        public string Genre { get; }
        public string Location { get; }
        public string Title { get; }

        public int? Year { get;}

        protected LibraryItem(Guid id, string title, int? year, string location, string genre) : base(id) 
        {
            Title = title;
            Year = year;
            Location = location;
            Genre = genre;
        }

        protected LibraryItem(string title, int? year, string location, string genre) : this(Guid.Empty, title, year, location, genre)
        {
            
        }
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
