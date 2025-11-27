using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs;
using WebAPI.Interfaces;
using WebAPI.Models;
using WebAPI.Utilities;

namespace WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AutoImagesController : Controller
    {
        public readonly IAutoImagesService _repo;
        public AutoImagesController(IAutoImagesService repo)
        {
            _repo = repo;
        }

        [HttpGet("GetImagesByAuto/{id}")]
        public async Task<ResponseResult<List<AutoImageDto>>> GetImagesByAuto(long id)
        {
            return await _repo.GetImagesByAuto(id);
        }

        [HttpGet("DeleteAutoImage/{id}")]
        public async Task<ResponseResult<bool>> DeleteAutoImage(long id)
        {
            return await _repo.DeleteAutoImage(id);
        }

        [HttpGet("DeleteAllImages/{id}")]
        public async Task<ResponseResult<bool>> DeleteAllImages(long id)
        {
            return await _repo.DeleteAllImages(id);
        }

        [HttpPost("DeleteAutosImages")]
        public async Task<ResponseResult<bool>> DeleteAutosImages([FromBody] List<Auto> model)
        {
            return await _repo.DeleteAutosImages(model);
        }
    }
}
