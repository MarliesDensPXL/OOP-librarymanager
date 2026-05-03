using LibraryManager.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Domain.Entities
{
    public class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }
    }
}
