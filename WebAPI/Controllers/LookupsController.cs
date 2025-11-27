using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Interfaces;
using WebAPI.Models;
using WebAPI.Utilities;
using Microsoft.AspNetCore.Authorization;

namespace WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class LookupsController : Controller
    {
        public readonly ILookupService _repo;
        public LookupsController(ILookupService repo)
        {
            _repo = repo;
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<ResponseResult<List<LookupValue>>>> GetAll()
        {
            return await _repo.GetAll();
        }

        [HttpGet("GetLookupValues/{userId}/{search?}")]
        public async Task<ResponseResult<List<LookupValue>>> GetLookupValues(long userId, string search)
        {
            return await _repo.GetLookupValues(userId, search);
        }

        [HttpGet("GetLookups")]
        public async Task<ActionResult<ResponseResult<List<Lookup>>>> GetLookups()
        {
            return await _repo.GetLookups();
        }

        [HttpPost("Save")]
        public async Task<ResponseResult<List<LookupValue>>> Save([FromBody] LookupValue model)
        {
            return await _repo.Save(model);
        }

        [HttpPost("Delete")]
        public async Task<ResponseResult<List<LookupValue>>> Delete([FromBody] List<LookupValue> models)
        {
            return await _repo.Delete(models);
        }
    }
}
