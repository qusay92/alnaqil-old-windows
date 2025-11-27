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
    public class ContainersController : Controller
    {
        public readonly IContainersService _repo;
        public ContainersController(IContainersService repo)
        {
            _repo = repo;
        }

        [HttpPost("GetAllByUser")]
        public async Task<ResponseResult<List<Container>>> GetAllByUser([FromBody] ContainerFilterParams param)
        {
            return await _repo.GetAllByUser(param.id, param.search, param.isArchive, param.containerStatus, param.departurePortId);
        }

        [HttpPost("SaveContainer")]
        public async Task<ResponseResult<List<Container>>> SaveContainer([FromBody] Container model)
        {
            return await _repo.SaveContainer(model);
        }

        [HttpPost("Delete")]
        public async Task<ResponseResult<List<Container>>> Delete([FromBody] List<Container> model)
        {
            return await _repo.Delete(model);
        }

        [HttpGet("GetSideMenuByUser/{id}/{isArchive}/{search?}")]
        public dynamic GetSideMenuByUser(long id, string search, byte isArchive)
        {
            return _repo.GetSideMenuByUser(id, search, isArchive);
        }

        [HttpGet("GetContainerById/{id}")]
        public Task<ResponseResult<Container>> GetContainerById(long id)
        {
            return _repo.GetContainerById(id);
        }
    }
}
