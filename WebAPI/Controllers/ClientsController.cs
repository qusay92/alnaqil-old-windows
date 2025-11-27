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
    public class ClientsController : Controller
    {
        public readonly IClientService _repo;
        public ClientsController(IClientService repo)
        {
            _repo = repo;
        }

        [HttpGet("GetClients/{userId}/{hasPermission}/{search?}")]
        public async Task<ResponseResult<List<User>>> GetClients(long userId, string search, bool hasPermission)
        {
            return await _repo.GetClients(userId, search, hasPermission);
        }

        [HttpPost("SaveClient/{editPassword}")]
        public async Task<ResponseResult<List<User>>> SaveClient([FromBody] User model, bool editPassword)
        {
            return await _repo.SaveClient(model, editPassword);
        }

        [HttpPost("Delete")]
        public async Task<ResponseResult<List<User>>> Delete([FromBody] List<User> models)
        {
            return await _repo.Delete(models);
        }

        [HttpGet("GetClientDetails/{clientId}/{search?}")]
        public async Task<ResponseResult<ClientPaymentDetails>> GetClientDetails(long clientId, string search)
        {
            return await _repo.GetClientDetails(clientId, search);
        }

        [HttpGet("GetClientsInfo/{userId}/{hasPermission}/{search?}")]
        public async Task<ResponseResult<ClientInfo>> GetClientsInfo(long userId, string search, bool hasPermission)
        {
            return await _repo.GetClientsInfo(userId, search, hasPermission);
        }
    }
}
