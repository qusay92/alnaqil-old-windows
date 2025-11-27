using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.DTOs;
using WebAPI.Models;
using WebAPI.Utilities;

namespace WebAPI.Interfaces
{
    public interface IResourcesService
    {
        Task<ResponseResult<List<Resources>>> HandleResourcesByUrl(string url);
        Task<ResponseResult<List<GroupedResources>>> GetResources(string search);
        Task<ResponseResult<List<GroupedResources>>> SaveResource(ResourceParamDto body, bool isNew);
        Task<ResponseResult<Resources>> GetResourceByKey(string key);
    }
}
