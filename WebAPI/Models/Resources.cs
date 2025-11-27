using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Models
{
    public class Resources
    {
        [Key]
        public long Id { get; set; }
        public string Url { get; set; }
        public string Key { get; set; }
        public string Text { get; set; }
        public string Culture { get; set; }
    }
}
