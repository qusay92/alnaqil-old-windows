using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.DTOs;
using WebAPI.Interfaces;
using WebAPI.Models;
using WebAPI.Utilities;
using static WebAPI.Utilities.Enum;

namespace WebAPI.Services
{
    public class ResourcesService : IResourcesService
    {
        public readonly AmdDBContext _dbContext;
        public ResourcesService(AmdDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResponseResult<List<Resources>>> HandleResourcesByUrl(string url)
        {
            ResponseResult<List<Resources>> result = new ResponseResult<List<Resources>>();
            List<Resources> resources = _dbContext.Resources.ToList();

            try
            {
                var enJson = new Dictionary<string, string>();
                var arJson = new Dictionary<string, string>();

                var enResources = resources.Where(x => x.Culture == "en").ToList();
                var arResources = resources.Where(x => x.Culture == "ar").ToList();

                foreach (var res in enResources)
                {
                    enJson.Add(res.Key, res.Text);
                }

                foreach (var res in arResources)
                {
                    arJson.Add(res.Key, res.Text);
                }

                System.IO.File.WriteAllText(SharedSettings.ArResourcesPath, JsonConvert.SerializeObject(arJson));
                System.IO.File.WriteAllText(SharedSettings.EnResourcesPath, JsonConvert.SerializeObject(enJson));

                result.Data = resources;
                result.Errors = null;
                result.Status = StatusType.Success;
            }
            catch (Exception ex)
            {
                result.Data = null;
                result.Errors = new List<string> { ex.Message };
                result.Status = StatusType.Failed;
            }
            

            return result;
        }

        public async Task<ResponseResult<List<GroupedResources>>> GetResources(string search)
        {
            bool isSearch = !string.IsNullOrEmpty(search);
            List<GroupedResources> model = new List<GroupedResources>();
            ResponseResult<List<GroupedResources>> result = new ResponseResult<List<GroupedResources>>();

            var resources = _dbContext.Resources.GroupBy(x => x.Key)
                .Select(g => new { key = g.Key, english = g.Where(x => x.Culture == "en").FirstOrDefault().Text, arabic = g.Where(x => x.Culture == "ar").FirstOrDefault().Text })
                .ToList();

            if (resources != null && resources.Count > 0)
            {
                model = resources.Select(r => new GroupedResources
                {
                    Key = r.key,
                    English = r.english,
                    Arabic = r.arabic
                }).ToList();
            }

            if (isSearch)
            {
                search = search.ToLower();
                model = model.Where(m => ((m.Key != null) ? m.Key.ToLower().Contains(search) : false)
                                        || ((m.English != null) ? m.English.ToLower().Contains(search) : false)
                                        || ((m.Arabic != null) ? m.Arabic.ToLower().Contains(search) : false))
                    .ToList();
            }

            result.Data = model;
            result.Errors = null;
            result.Status = StatusType.Success;

            return result;
        }

        public async Task<ResponseResult<List<GroupedResources>>> SaveResource(ResourceParamDto body, bool isNew)
        {
            ResponseResult<List<GroupedResources>> result = new ResponseResult<List<GroupedResources>>();
            result.Status = StatusType.Failed;
            bool isSaved = false;

            if (isNew)
            {
                var resourcesByKey = _dbContext.Resources.Where(x => x.Key == body.Key).ToList();
                if (resourcesByKey != null && resourcesByKey.Count > 0)
                {
                    result.Data = null;
                    result.Errors = new List<string> { "keyalreadyexist" };
                    result.Status = StatusType.Failed;

                    return result;
                }
                var newResources = new List<Resources>();
                newResources.Add(new Resources
                {
                    Id = 0,
                    Url = null,
                    Key = body.Key,
                    Text = body.English,
                    Culture = "en"
                });
                newResources.Add(new Resources
                {
                    Id = 0,
                    Url = null,
                    Key = body.Key,
                    Text = body.Arabic,
                    Culture = "ar"
                });
                _dbContext.Resources.AddRange(newResources);
            }
            else
            {
                var resourcesByKey = _dbContext.Resources.Where(x => x.Key == body.Key).ToList();
                resourcesByKey.Where(x => x.Culture == "en").FirstOrDefault().Text = body.English;
                resourcesByKey.Where(x => x.Culture == "ar").FirstOrDefault().Text = body.Arabic;
                _dbContext.Resources.UpdateRange(resourcesByKey);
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
                result = await GetResources(null);
                result.Errors = null;
                result.Status = StatusType.Success;
            }

            return result;
        }

        public async Task<ResponseResult<Resources>> GetResourceByKey(string key)
        {
            throw new NotImplementedException();
        }
    }
}
