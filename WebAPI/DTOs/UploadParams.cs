using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.DTOs
{
    public class UploadParams
    {
        public ICollection<IFormFile> Files { get; set; }
        public long AutoId { get; set; }
        public string Path { get; set; }
    }
}
