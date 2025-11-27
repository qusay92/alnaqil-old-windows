using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Utilities;

namespace WebAPI.Models
{
    public partial class Container
    {
        [NotMapped]
        public string DeparturePortName { get; set; }

        [NotMapped]
        public string DestinationName { get; set; }

        [NotMapped]
        public string ShippingCompanyName { get; set; }

        [NotMapped]
        public string ContainerStatusStr { get; set; }

        [NotMapped]
        public string RowColor { get; set; }

        [NotMapped]
        public string Image { get; set; }

        [NotMapped]
        public List<long> AutoIds { get; set; }

        [NotMapped]
        public List<Hook<long, string>> AutoVinNos { get; set; }
    }
}
