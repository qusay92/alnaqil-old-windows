using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs;
using WebAPI.Interfaces;
using WebAPI.Utilities;
using Microsoft.AspNetCore.Authorization;
using WebAPI.Models;

namespace WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ContainerImagesController : Controller
    {
        public readonly IContainerImagesService _repo;
        public ContainerImagesController(IContainerImagesService repo)
        {
            _repo = repo;
        }

        [HttpGet("GetImagesByContainer/{id}")]
        public async Task<ResponseResult<List<ContainerImageDto>>> GetImagesByContainer(long id)
        {
            return await _repo.GetImagesByContainer(id);
        }

        [HttpGet("DeleteContainerImage/{id}")]
        public async Task<ResponseResult<bool>> DeleteContainerImage(long id)
        {
            return await _repo.DeleteContainerImage(id);
        }

        [HttpGet("DeleteAllImages/{id}")]
        public async Task<ResponseResult<bool>> DeleteAllImages(long id)
        {
            return await _repo.DeleteAllImages(id);
        }

        [HttpPost("DeleteContainersImages")]
        public async Task<ResponseResult<bool>> DeleteContainersImages([FromBody] List<Container> model)
        {
            return await _repo.DeleteContainersImages(model);
        }
    }
}
