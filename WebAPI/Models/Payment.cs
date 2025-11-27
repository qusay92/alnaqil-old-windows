using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using static WebAPI.Utilities.Enum;

namespace WebAPI.Models
{
    public class Payment : BaseModel
    {
        public PaymentType PaymentType { get; set; } // Credit or Debit
        public decimal TotalAmount { get; set; }

        [ForeignKey("AutoId")]
        public long AutoId { get; set; }
        public Auto Auto { get; set; }

        public virtual ICollection<PaymentDetails> PaymentDetails { get; set; }
    }
}
