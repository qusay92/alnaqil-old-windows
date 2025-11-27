using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Models
{
    public class ContainerImages : BaseModel
    {
        public string PreviewImageSrc { get; set; }
        public string ThumbnailImageSrc { get; set; }
        public string Alt { get; set; }
        public string Title { get; set; }
        public string Path { get; set; }
        public string Extintion { get; set; }

        [ForeignKey("ContainerId")]
        public long ContainerId { get; set; }
        public Container Container { get; set; }
    }
}
