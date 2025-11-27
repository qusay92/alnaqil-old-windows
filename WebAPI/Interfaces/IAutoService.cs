using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using WebAPI.DTOs;
using WebAPI.Models;
using WebAPI.Utilities;

namespace WebAPI.Interfaces
{
    public interface IAutoService
    {
        Task<ResponseResult<List<Auto>>> GetAllByUser(long id, string search, byte isArchive, int carStatus, long loadPortId);
        Task<ResponseResult<List<Auto>>> SaveAuto(Auto model);
        Task<ResponseResult<List<Auto>>> Delete(List<Auto> model);
        dynamic GetSideMenuByUser(long id, string search, byte isArchive);
        Task<ResponseResult<Auto>> GetAutoById(long id);
    }
}
