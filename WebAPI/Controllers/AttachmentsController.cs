using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using WebAPI.DTOs;
using WebAPI.Interfaces;
using WebAPI.Models;
using WebAPI.Utilities;
using static WebAPI.Utilities.Enum;

namespace WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AttachmentsController : Controller
    {
        public readonly IAttachmentService _repo;
        public readonly IAutoImagesService _auto;
        public readonly IContainersService _container;
        public IHttpContextAccessor _httpContextAccessor;
        public AttachmentsController(IAttachmentService repo, IAutoImagesService autoImages, IContainersService container, IHttpContextAccessor httpContextAccessor)
        {
            _repo = repo;
            _auto = autoImages;
            _container = container;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpPost("UploadImages/{type}/{autoId}/{userId}/{containerId}")]
        public async Task<IActionResult> UploadImages(long containerId, long autoId, long userId, UploadType type)
        {
            try
            {
                var uploadFiles = Request.Form.Files;
                var result = new List<string>();
                string strFolderPath = SharedSettings.Attachmentspath;
                bool isSavedimages = false;

                if (type == UploadType.Auto)
                {
                    isSavedimages = await _auto.SaveImages(uploadFiles, autoId, userId);
                }
                else
                {
                    isSavedimages = await _container.SaveImages(uploadFiles, containerId, userId);
                }
                if (isSavedimages)
                {
                    foreach (var file in uploadFiles)
                    {
                        var newFileName = file.FileName;
                        if (file.FileName.Contains("."))
                        {
                            var at = file.FileName.IndexOf('.');
                            newFileName = (type == UploadType.Auto) ? (file.FileName.Substring(0, at) + "A" + autoId + file.FileName.Substring(at)) : (file.FileName.Substring(0, at) + "C" + containerId + file.FileName.Substring(at));
                        }
                        var filePath = Path.Combine(strFolderPath, newFileName);
                        Task<string> task = Task.Run(() =>
                        {
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                file.CopyTo(stream);
                            }
                            return file.FileName;
                        });
                        await task;

                        result.Add(task.Result.ToString());
                    }
                }
                
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
