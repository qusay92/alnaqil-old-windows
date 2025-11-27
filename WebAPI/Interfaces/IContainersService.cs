using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models;
using WebAPI.Utilities;

namespace WebAPI.Interfaces
{
    public interface IContainersService
    {
        Task<ResponseResult<List<Container>>> GetAllByUser(long id, string search, byte isArchive, int containerStatus, long departurePortId);
        Task<ResponseResult<List<Container>>> SaveContainer(Container model);
        Task<ResponseResult<List<Container>>> Delete(List<Container> model);
        Task<bool> SaveImages(IFormFileCollection uploadFiles, long containerId, long userId);
        Task<ResponseResult<Container>> GetContainerById(long id);
        dynamic GetSideMenuByUser(long id, string search, byte isArchive);
    }
}
