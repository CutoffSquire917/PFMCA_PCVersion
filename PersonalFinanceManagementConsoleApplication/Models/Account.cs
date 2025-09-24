using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonalFinanceManagementConsoleApplication.Models
{
    public class Account
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string CardNumber { get; set; }
        public decimal Balance { get; set; }
        public DateTime CreatedAt { get; set; }

        public User? User { get; set; }
        public IEnumerable<Transaction> Transactions { get; set; }
    }
}
