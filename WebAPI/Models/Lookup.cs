using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Models
{
    public class Lookup
    {
        [Key]
        public long Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Code { get; set; }
    }
}
