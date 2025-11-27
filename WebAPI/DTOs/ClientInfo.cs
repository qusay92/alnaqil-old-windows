using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.DTOs
{
    public class ClientInfo
    {
        public List<InfoDetails> InfoDetails { get; set; }
        public InfoFooter InfoFooter { get; set; }
    }

    public class InfoDetails
    {
        public int MyProperty { get; set; }
        public long Id { get; set; }
        public string Name { get; set; }
        public int CarCount { get; set; }
        public decimal Required { get; set; }
        public decimal Payed { get; set; }
        public decimal Total { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SeaFreight { get; set; }
        public decimal InnerFreight { get; set; }
        public decimal Fees { get; set; }
        public decimal PurchaseOrder { get; set; }
        public decimal Commission { get; set; }
        public decimal CustomsClearance { get; set; }
        public decimal StorageFees { get; set; }
        public decimal Other { get; set; }
    }

    public class InfoFooter
    {
        public decimal Required { get; set; }
        public decimal Payed { get; set; }
        public decimal Total { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SeaFreight { get; set; }
        public decimal InnerFreight { get; set; }
        public decimal Fees { get; set; }
        public decimal PurchaseOrder { get; set; }
        public decimal Commission { get; set; }
        public decimal CustomsClearance { get; set; }
        public decimal StorageFees { get; set; }
        public decimal Other { get; set; }
    }
}
