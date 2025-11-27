using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Models
{
    public partial class PaymentDetails
    {
        [NotMapped]
        public string CashTypeStr { get; set; }
        [NotMapped]
        public string BuyTypeStr { get; set; }
        [NotMapped]
        public decimal DebitAmount { get; set; }
    }
}
