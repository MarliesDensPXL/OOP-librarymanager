using LibraryManager.Domain.Common;
using LibraryManager.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Domain.Entities
{
    public sealed class Game : LibraryItem, ILoanable
    {
        public int? Pegi { get; set; }
        public string? Platform { get; set; }

        public bool IsAvailable => ReturnDate is null;
        public string? LoanedBy { get; internal set; }
        public DateTime? ReturnDate { get; internal set; }

        public void LoanTo(Member member, DateTime startDate)
        {
            ReturnDate = startDate.AddDays(28);
            LoanedBy = member.FullName;
        }

        public void Return()
        {
            LoanedBy = null;
            ReturnDate = null;
        }
    }
}
