using LibraryManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Domain.Common
{
    public sealed class Game : LibraryItem, ILoanable
    {
        public Game(Guid id, string title, int? year, string location, string genre, int? pegi, string platform) : base(id, title, year, location, genre)
        {
            Pegi = pegi;
            Platform = platform;
        }

        public int? Pegi { get; }
        public string Platform { get; }

        public bool IsAvailable => this.LoanedBy == null ? true : false;

        public string? LoanedBy { get; set; }

        public DateTime? ReturnDate { get; set; }

        public void LoanTo(Member member, DateTime startDate)
        {
            if (member is not null)
            {
                this.LoanedBy = member.FullName;
            }

            this.ReturnDate = startDate.AddDays(14);
        }

        public void Return()
        {
            this.LoanedBy = null;
            this.ReturnDate = null;
        }
    }
}
