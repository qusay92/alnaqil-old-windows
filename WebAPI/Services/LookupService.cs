using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Interfaces;
using WebAPI.Models;
using WebAPI.Utilities;
using static WebAPI.Utilities.Enum;

namespace WebAPI.Services
{
    public class LookupService : ILookupService
    {
        public readonly AmdDBContext _dbContext;
        public LookupService(AmdDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResponseResult<List<LookupValue>>> GetAll()
        {
            ResponseResult<List<LookupValue>> result = new ResponseResult<List<LookupValue>>();
            List<LookupValue> lookupValues = _dbContext.LookupValues.ToList();

            result.Data = lookupValues;
            result.Errors = null;
            result.Status = StatusType.Success;

            return result;
        }

        public async Task<ResponseResult<List<Lookup>>> GetLookups()
        {
            ResponseResult<List<Lookup>> result = new ResponseResult<List<Lookup>>();
            List<Lookup> lookups = _dbContext.Lookups.ToList();

            result.Data = lookups;
            result.Errors = null;
            result.Status = StatusType.Success;

            return result;
        }

        public async Task<ResponseResult<List<LookupValue>>> GetLookupValues(long userId, string search)
        {
            bool isSearch = !string.IsNullOrEmpty(search);
            ResponseResult<List<LookupValue>> result = new ResponseResult<List<LookupValue>>();
            List<LookupValue> lookupValues = _dbContext.LookupValues.Include(x => x.Lookup).ToList();

            List<LookupValue> models = lookupValues
                .Select(c => new LookupValue
                {
                    Id = c.Id,
                    LookupId = c.LookupId,
                    Name = c.Name,
                    Code = c.Code,
                    LookupName = c.Lookup.Name
                })
                .ToList();

            if (isSearch)
            {
                search = search.ToLower();
                models = models.Where(m => ((m.Name != null) ? m.Name.ToLower().Contains(search) : false)
                                        || ((m.LookupName != null) ? m.LookupName.ToLower().Contains(search) : false))
                    .ToList();
            }

            result.Data = models;
            result.Errors = null;
            result.Status = StatusType.Success;

            return result;
        }

        public async Task<ResponseResult<List<LookupValue>>> Save(LookupValue model)
        {
            ResponseResult<List<LookupValue>> result = new ResponseResult<List<LookupValue>>();
            result.Status = StatusType.Failed;
            bool isSaved = false;

            if (model.Id < 1)
            {
                _dbContext.LookupValues.Add(model);
            }
            else
            {
                _dbContext.LookupValues.Update(model);
            }
            try
            {
                isSaved = await _dbContext.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                ;
            }

            if (isSaved)
            {
                result = await GetLookupValues(0, null);
                result.Errors = null;
                result.Status = StatusType.Success;
            }

            return result;
        }

        public async Task<ResponseResult<List<LookupValue>>> Delete(List<LookupValue> models)
        {
            ResponseResult<List<LookupValue>> result = new ResponseResult<List<LookupValue>>();
            result.Status = StatusType.Failed;
            bool isSaved = false;

            try
            {
                _dbContext.LookupValues.RemoveRange(models);

                isSaved = await _dbContext.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                ;
            }

            if (isSaved)
            {
                result = await GetLookupValues(0, null);
                result.Errors = null;
                result.Status = StatusType.Success;
            }
            else
            {
                result.Data = null;
                result.Errors = new List<string> { "cannotdeletethislookupbecauseithasrelateddata" };
                result.Status = StatusType.Failed;
            }

            return result;
        }
    }
}
