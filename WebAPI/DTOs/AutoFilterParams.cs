using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.DTOs
{
    public class AutoFilterParams
    {
        public long id { get; set; }
        public string search { get; set; }
        public byte isArchive { get; set; }
        public int carStatus { get; set; }
        public long loadPortId { get; set; }
    }
}
