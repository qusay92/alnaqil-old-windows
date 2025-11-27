using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.DTOs;
using WebAPI.Models;
using WebAPI.Utilities;

namespace WebAPI.Interfaces
{
    public interface IAutoImagesService
    {
        Task<bool> SaveImages(IFormFileCollection uploadFiles, long autoId, long userId);
        Task<ResponseResult<List<AutoImageDto>>> GetImagesByAuto(long id);
        Task<ResponseResult<bool>> DeleteAutoImage(long id);
        Task<ResponseResult<bool>> DeleteAllImages(long id);
        Task<ResponseResult<bool>> DeleteAutosImages(List<Auto> model);
    }
}
