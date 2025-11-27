using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Models
{
    public partial class Container : BaseModel
    {
        public string Name { get; set; }
        public string BookNo { get; set; }
        public string SerialNumber { get; set; }

        [ForeignKey("DeparturePortId")]
        public long? DeparturePortId { get; set; }
        public LookupValue DeparturePort { get; set; }

        [ForeignKey("DestinationId")]
        public long? DestinationId { get; set; }
        public LookupValue Destination { get; set; }

        [ForeignKey("ShippingCompanyId")]
        public long? ShippingCompanyId { get; set; }
        public LookupValue ShippingCompany { get; set; }

        public DateTime? DepartureDate { get; set; }
        public DateTime? ArrivalDate { get; set; }

        public int? Status { get; set; }
        public byte? IsArchive { get; set; }

        public ICollection<ContainerImages> Images { get; set; }
        public ICollection<Auto> Autos { get; set; }
    }
}
