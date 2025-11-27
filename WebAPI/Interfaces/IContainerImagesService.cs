using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.DTOs;
using WebAPI.Utilities;

namespace WebAPI.Interfaces
{
    public interface IContainerImagesService
    {
        Task<ResponseResult<List<ContainerImageDto>>> GetImagesByContainer(long id);
        Task<ResponseResult<bool>> DeleteContainerImage(long id);
        Task<ResponseResult<bool>> DeleteAllImages(long id);
        Task<ResponseResult<bool>> DeleteContainersImages(List<Models.Container> model);
    }
}
