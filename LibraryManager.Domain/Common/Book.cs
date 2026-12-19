using LibraryManager.Domain.Entities;
using LibraryManager.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Domain.Common
{
    public sealed class Book : LibraryItem, ILoanable
    {

        public string Author { get; }

        public string Isbn { get; }

        public bool IsAvailable => LoanedBy is null ? true : false;

        public string? LoanedBy { get; set; }

        public DateTime? ReturnDate { get; set; }

        public Book(BookResult result, string location) : base(result.Title, result.Year, location, result.Genre)
                {
            Isbn = result.ISBN;
           //  Isbn = result.ISBN ?? "Onbekend"; -> om de mogelijke null op te vangen?
            Author = result.Authors;
                }

        public Book(Guid id, string title, int?year, string location, string genre, string isbn, string author) : base(id, title, year, location, genre)
        {
            Isbn = isbn;
            Author = author;
        }

        public void LoanTo(Member member, DateTime startDate)
        {
            if (member is not null)
            {
                this.LoanedBy = member.FullName;
            }

            this.ReturnDate = startDate.AddDays(28);
            
        }

        public void Return()
        {
            this.LoanedBy = null;
            this.ReturnDate = null;
        }
    }
}
