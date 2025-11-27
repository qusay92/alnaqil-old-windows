using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.DTOs;
using WebAPI.Models;
using WebAPI.Utilities;

namespace WebAPI.Interfaces
{
    public interface IClientService
    {
        Task<ResponseResult<List<User>>> GetClients(long userId, string search, bool hasPermission);
        Task<ResponseResult<List<User>>> SaveClient(User model, bool editPassword);
        Task<ResponseResult<List<User>>> Delete(List<User> models);
        Task<ResponseResult<ClientPaymentDetails>> GetClientDetails(long clientId, string search);
        Task<ResponseResult<ClientInfo>> GetClientsInfo(long userId, string search, bool hasPermission);
    }
}
