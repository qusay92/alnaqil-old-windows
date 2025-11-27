using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.DTOs;
using WebAPI.Models;
using WebAPI.Utilities;

namespace WebAPI.Interfaces
{
    public interface IAttachmentService
    {
        Task<ResponseResult<bool>> UploadImages(UploadParams model);
    }
}
