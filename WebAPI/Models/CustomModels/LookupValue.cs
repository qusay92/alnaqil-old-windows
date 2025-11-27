using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Models
{
    public partial class LookupValue
    {
        [NotMapped]
        public string LookupName { get; set; }
    }
}
