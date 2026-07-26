using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HappyHomes.Data.Entities
{
    public class Payment
    {
        public int PaymentId { get; set; }

        public int StudentId { get; set; }
        public virtual Student Student { get; set; }

        public int PaymentMonth { get; set; }
        public int PaymentYear { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        public string PaymentMode { get; set; } // Cash / UPI / Bank
        public string PaymentStatus { get; set; } // Paid / Pending

        public DateTime CreatedDate { get; set; }
    }
}
