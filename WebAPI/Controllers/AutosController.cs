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
    public class AutosController : Controller
    {
        public readonly IAutoService _repo;
        public AutosController(IAutoService repo)
        {
            _repo = repo;
        }

        [HttpPost("GetAllByUser")]
        public async Task<ResponseResult<List<Auto>>> GetAllByUser([FromBody] AutoFilterParams param)
        {
            return await _repo.GetAllByUser(param.id, param.search, param.isArchive, param.carStatus, param.loadPortId);
        }

        [HttpPost("SaveAuto")]
        public async Task<ResponseResult<List<Auto>>> SaveAuto([FromBody] Auto model)
        {
            return await _repo.SaveAuto(model);
        }

        [HttpPost("Delete")]
        public async Task<ResponseResult<List<Auto>>> Delete([FromBody] List<Auto> model)
        {
            return await _repo.Delete(model);
        }

        [HttpGet("GetSideMenuByUser/{id}/{isArchive}/{search?}")]
        public dynamic GetSideMenuByUser(long id, string search, byte isArchive)
        {
            return _repo.GetSideMenuByUser(id, search, isArchive);
        }

        [HttpGet("GetAutoById/{id}")]
        public Task<ResponseResult<Auto>> GetAutoById(long id)
        {
            return _repo.GetAutoById(id);
        }
    }
}
