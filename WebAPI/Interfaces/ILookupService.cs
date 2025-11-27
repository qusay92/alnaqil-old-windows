using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models;
using WebAPI.Utilities;

namespace WebAPI.Interfaces
{
    public interface ILookupService
    {
        Task<ResponseResult<List<LookupValue>>> GetAll();
        Task<ResponseResult<List<LookupValue>>> GetLookupValues(long userId, string search);
        Task<ResponseResult<List<Lookup>>> GetLookups();
        Task<ResponseResult<List<LookupValue>>> Save(LookupValue model);
        Task<ResponseResult<List<LookupValue>>> Delete(List<LookupValue> models);
    }
}
