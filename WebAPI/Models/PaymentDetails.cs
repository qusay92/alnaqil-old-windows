using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using static WebAPI.Utilities.Enum;

namespace WebAPI.Models
{
    public partial class PaymentDetails
    {
        [Required]
        public long Id { get; set; }

        public CashType CashType { get; set; }
        public BuyType BuyType { get; set; }
        public string Notes { get; set; }
        public DateTime PayDate { get; set; }
        public decimal Amount { get; set; }

        [ForeignKey("PaymentId")]
        public long PaymentId { get; set; }
        public Payment Payment { get; set; }
    }
}
