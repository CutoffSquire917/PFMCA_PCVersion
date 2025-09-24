using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceManagementConsoleApplication.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public decimal Sum { get; set; }
        public DateTime CreatedAt { get; set; }

        public Guid? AccountId { get; set; }
        public Account? Account {  get; set; }

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

    }
}
