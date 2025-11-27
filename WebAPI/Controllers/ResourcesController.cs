using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using WebAPI.DTOs;
using WebAPI.Interfaces;
using WebAPI.Models;
using WebAPI.Utilities;
using Microsoft.AspNetCore.Authorization;
using static WebAPI.Utilities.Enum;

namespace WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ResourcesController : Controller
    {
        public readonly IResourcesService _repo;
        public ResourcesController(IResourcesService repo)
        {
            _repo = repo;
        }

        [HttpGet("HandleResourcesByUrl")]
        public async Task<ResponseResult<List<Resources>>> HandleResourcesByUrl([FromQuery] string url)
        {
            return await _repo.HandleResourcesByUrl(url);
        }

        [HttpGet("GetResources/{search?}")]
        public async Task<ResponseResult<List<GroupedResources>>> GetResources(string search)
        {
            return await _repo.GetResources(search);
        }

        [HttpPost("SaveResource/{isNew}")]
        public async Task<ResponseResult<List<GroupedResources>>> SaveResource([FromBody] ResourceParamDto body, bool isNew)
        {
            return await _repo.SaveResource(body, isNew);
        }
        
        [HttpGet("GetResourceByKey/{key}")]
        public async Task<ResponseResult<Resources>> GetResourceByKey(string key)
        {
            return await _repo.GetResourceByKey(key);
        }
    }
}
