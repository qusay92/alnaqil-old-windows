using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Interfaces;
using WebAPI.Models;
using WebAPI.Utilities;
using static WebAPI.Utilities.Enum;

namespace WebAPI.Services
{
    public class ContainersService : EnumExtension, IContainersService
    {
        public readonly AmdDBContext _dbContext;
        public ContainersService(AmdDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResponseResult<List<Container>>> GetAllByUser(long id, string search, byte isArchive, int containerStatus, long departurePortId)
        {
            bool isSearch = !string.IsNullOrEmpty(search);
            ResponseResult<List<Container>> result = new ResponseResult<List<Container>>();
            List<Container> containers = await _dbContext.Containers
                .Include(a => a.Autos)
                .Include(a => a.Destination)
                .Include(a => a.ShippingCompany)
                .Include(a => a.DeparturePort)
                .Include(a => a.Images)
                .Where(c => (c.CreationUserId == id || c.Autos.Any(x => x.BuyerId == id))
                && c.IsArchive == isArchive).ToListAsync();
          //  List<LookupValue> lookupValues = _dbContext.LookupValues.ToList();

            List<Container> models = containers
                .Where(c => ((containerStatus > 0) ? SwitchConditionalContainerStatus(c, containerStatus) : true)
                && ((departurePortId > 0) ? (c.DeparturePortId == departurePortId) : true))
                .Select(c => new Container
                {
                    Id = c.Id,
                    Name = c.Name,
                    SerialNumber = c.SerialNumber,
                    BookNo = c.BookNo,
                    DepartureDate = c.DepartureDate,
                    ArrivalDate = c.ArrivalDate,
                    DeparturePortId = c.DeparturePortId,
                    ShippingCompanyId = c.ShippingCompanyId,
                    CreationDate = c.CreationDate,
                    CreationUserId = c.CreationUserId,
                    DestinationId = c.DestinationId,
                    Status = c.Status,
                    ModificationUserId = c.ModificationUserId,
                    ModificationDate = c.ModificationDate,
                    DestinationName = c.Destination.Name,
                    ShippingCompanyName = c.ShippingCompany.Name,
                    DeparturePortName = c.DeparturePort.Name,
                    ContainerStatusStr = SwitchStatusByDate(c.DepartureDate, c.ArrivalDate).Status,
                    IsArchive = c.IsArchive,
                    RowColor = SwitchStatusByDate(c.DepartureDate, c.ArrivalDate).Color,
                    Image = c.Images.Count > 0 ? c.Images.FirstOrDefault().PreviewImageSrc : "",
                    AutoIds = c.Autos.Where(a => a.ContainerId == c.Id).Select(x => x.Id).ToList(),
                    AutoVinNos = c.Autos.Where(a => (a.CreationUserId == id || a.BuyerId == id)).Select(a => new Hook<long, string>
                    {
                        Value = a.Id,
                        Text = a.VinNo
                    }).ToList()
                })
                .OrderByDescending(x => x.CreationDate)
                .ToList();

            if (isSearch)
            {
                search = search.ToLower();
                models = models.Where(m => ((m.Name != null) ? m.Name.ToLower().Contains(search) : false)
                                        || ((m.SerialNumber != null) ? m.SerialNumber.ToLower().Contains(search) : false)
                                        || ((m.BookNo != null) ? m.BookNo.ToLower().Contains(search) : false)
                                        || ((m.DestinationName != null) ? m.DestinationName.ToLower().Contains(search) : false)
                                        || ((m.ShippingCompanyName != null) ? m.ShippingCompanyName.ToLower().Contains(search) : false)
                                        || ((m.DeparturePortName != null) ? m.DeparturePortName.ToLower().Contains(search) : false)
                                        || ((m.DestinationName != null) ? m.DestinationName.ToLower().Contains(search) : false)
                                        || ((m.ContainerStatusStr != null) ? m.ContainerStatusStr.ToLower().Contains(search) : false)
                                        || ((m.Name != null) ? m.Name.ToLower().Contains(search) : false)
                                        || ((m.DepartureDate.HasValue) ? m.DepartureDate.Value.ToString("dd/MM/yyyy").Contains(search) : false)
                                        || ((m.ArrivalDate.HasValue) ? m.ArrivalDate.Value.ToString("dd/MM/yyyy").Contains(search) : false))
                    .ToList();
            }

            result.Data = models;
            result.Errors = null;
            result.Status = StatusType.Success;

            return result;
        }

        public async Task<ResponseResult<List<Container>>> SaveContainer(Container model)
        {
            ResponseResult<List<Container>> result = new ResponseResult<List<Container>>();
            List<Container> dbContainsers = await _dbContext.Containers.AsNoTracking().ToListAsync();
            result.Status = StatusType.Failed;
            bool isSaved = false;

            if ((dbContainsers != null) && (dbContainsers.Count > 0) && dbContainsers.Any(a => a.SerialNumber == model.SerialNumber && a.Id != model.Id))
            {
                result.Data = null;
                result.Errors = new List<string> { "serialnumberalreadyexist" };
                result.Status = StatusType.Failed;

                return result;
            }

            if (model.ArrivalDate.HasValue)
            {
                model.ArrivalDate = model.ArrivalDate.Value.ToLocalTime();
            }
            if (model.DepartureDate.HasValue)
            {
                model.DepartureDate = model.DepartureDate.Value.ToLocalTime();
            }

            if (model.Id < 1)
            {
                model.IsArchive = 0;
                model.CreationDate = DateTime.Now;
                model.Status = (model.ArrivalDate.HasValue && model.ArrivalDate <= DateTime.Now) ? (int)ContainerStatus.Arrived : (int)ContainerStatus.Departured;
                _dbContext.Containers.Add(model);
            }
            else
            {
                model.ModificationDate = DateTime.Now;
                model.Status = (model.ArrivalDate.HasValue && model.ArrivalDate <= DateTime.Now) ? (int)ContainerStatus.Arrived : (int)ContainerStatus.Departured;
                _dbContext.Containers.Update(model);
            }

            isSaved = await _dbContext.SaveChangesAsync() > 0;

            if (isSaved)
            {
                result = await GetAllByUser(model.CreationUserId.Value, null, 0, 0, 0);
                await SaveContainerAutos(model, result.Data);
                result.Errors = null;
                result.Status = StatusType.Success;
            }

            return result;
        }

        private async Task<bool> SaveContainerAutos(Container container, List<Container> containers)
        {
            bool isSaved = false;
            long latestContainerId = 0;
            List<Auto> autos = new List<Auto>();
            List<Auto> autosByContainer = new List<Auto>();
            if (container.Id == 0) // Add mode
            {
                Container latestContainer = containers.OrderByDescending(x => x.CreationDate).FirstOrDefault();
                latestContainerId = latestContainer.Id;
                if ((container.AutoIds != null) && (container.AutoIds.Count > 0))
                {
                    autos = _dbContext.Autos.Where(a => container.AutoIds.Any(c => c == a.Id)).ToList();
                    foreach (var auto in autos)
                    {
                        auto.ContainerId = latestContainerId;
                    }
                }
            }
            else // Update mode
            {
                latestContainerId = container.Id;
                autosByContainer = _dbContext.Autos.Where(a => a.ContainerId == container.Id).ToList();
                foreach (var auto in autosByContainer)
                {
                    auto.ContainerId = null;
                }
                if ((container.AutoIds != null) && (container.AutoIds.Count > 0))
                {
                    autos = _dbContext.Autos.Where(a => container.AutoIds.Any(c => c == a.Id)).ToList();
                    foreach (var auto in autos)
                    {
                        auto.ContainerId = latestContainerId;
                        _dbContext.Autos.Update(auto);
                    }
                }
            }

            isSaved = await _dbContext.SaveChangesAsync() > 0;

            return isSaved;
        }


        public async Task<ResponseResult<List<Container>>> Delete(List<Container> models)
        {
            ResponseResult<List<Container>> result = new ResponseResult<List<Container>>();
            result.Status = StatusType.Failed;
            bool isSaved = false;

            List<Auto> relatedAutos = new List<Auto>();
            relatedAutos = _dbContext.Autos.Where(a => models.Any(x => x.Id == a.ContainerId)).ToList();

            if ((relatedAutos != null) && (relatedAutos.Count > 0))
            {
                foreach (var auto in relatedAutos)
                {
                    auto.ContainerId = null;
                }
            }

            List<ContainerImages> dbImagesByContainerId = _dbContext.ContainerImages.Where(i => models.Any(m => m.Id == i.ContainerId)).ToList();
            await DeleteFiles(dbImagesByContainerId);
            _dbContext.ContainerImages.RemoveRange(dbImagesByContainerId);

            _dbContext.Containers.RemoveRange(models);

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
                result = await GetAllByUser(models[0].CreationUserId.Value, null, 0, 0, 0);
                result.Errors = null;
                result.Status = StatusType.Success;
            }

            return result;
        }

        public dynamic GetSideMenuByUser(long id, string search, byte isArchive)
        {
            dynamic result = null;
            List<Container> containers = _dbContext.Containers.Include(x => x.Autos).Where(c => (c.CreationUserId == id || c.Autos.Any(a => a.Id == id)) && c.IsArchive == isArchive).ToList();
            List<LookupValue> departurePorts = _dbContext.LookupValues.Where(c => c.LookupId == 2).ToList();

            var all = new
            {
                Awaitingload = containers.Where(a => (a.DepartureDate > DateTime.Now && a.ArrivalDate > DateTime.Now)).Count(),
                Departured = containers.Where(b => b.DepartureDate <= DateTime.Now && b.ArrivalDate > DateTime.Now).Count(),
                Arrived = containers.Where(c => c.ArrivalDate <= DateTime.Now).Count()
            };

            var filteredContainers = departurePorts.Select(item => new
            {
                departurePortId = item.Id,
                departurePort = item.Name,
                Awaitingload = containers.Where(a => a.DeparturePortId == item.Id && ((a.DepartureDate > DateTime.Now && a.ArrivalDate > DateTime.Now))).Count(),
                Departured = containers.Where(b => b.DepartureDate <= DateTime.Now && b.ArrivalDate > DateTime.Now && b.DeparturePortId == item.Id).Count(),
                Arrived = containers.Where(c => c.ArrivalDate <= DateTime.Now && c.DeparturePortId == item.Id).Count()
            }).ToList();

            result = new { all, filteredContainers };

            return result;
        }

        public async Task<bool> SaveImages(IFormFileCollection uploadFiles, long containerId, long userId)
        {
            bool isSaved = false;
            string strFolderPath = SharedSettings.Attachmentspath;
            List<ContainerImages> dbImagesByAutoId = _dbContext.ContainerImages.Where(x => x.ContainerId == containerId).ToList();
            List<ContainerImages> newImages = new List<ContainerImages>();
            foreach (var file in uploadFiles)
            {
                var newFileName = file.FileName;
                if (file.FileName.Contains("."))
                {
                    var at = file.FileName.IndexOf('.');
                    newFileName = file.FileName.Substring(0, at) + "C" + containerId + file.FileName.Substring(at);
                }
                if (dbImagesByAutoId.Any(x => x.Title == newFileName))
                {
                    continue;
                }
                var filePath = Path.Combine(strFolderPath, newFileName);
                ContainerImages newImage = new ContainerImages()
                {
                    ContainerId = containerId,
                    Alt = newFileName,
                    Title = newFileName,
                    PreviewImageSrc = filePath,
                    ThumbnailImageSrc = filePath,
                    Extintion = null,
                    Path = filePath,
                    CreationDate = DateTime.Now,
                    CreationUserId = userId,
                    ModificationDate = null,
                    ModificationUserId = null
                };
                newImages.Add(newImage);
            }
            _dbContext.ContainerImages.AddRange(newImages);
            isSaved = await _dbContext.SaveChangesAsync() > 0;
            return isSaved;
        }

        public async Task<ResponseResult<Container>> GetContainerById(long id)
        {
            ResponseResult<Container> result = new ResponseResult<Container>();
            List<Container> containers = await _dbContext.Containers.Include(c => c.Autos).Where(c => c.Id == id).ToListAsync();
            List<LookupValue> lookupValues = _dbContext.LookupValues.ToList();

            Container models = containers.Select(c => new Container
            {
                Id = c.Id,
                Name = c.Name,
                BookNo = c.BookNo,
                SerialNumber = c.SerialNumber,
                DeparturePortId = c.DeparturePortId,
                DestinationId = c.DestinationId,
                ShippingCompanyId = c.ShippingCompanyId,
                DepartureDate = c.DepartureDate,
                ArrivalDate = c.ArrivalDate,
                Status = c.Status,
                IsArchive = c.IsArchive,
                DestinationName = lookupValues.Where(l => l.Id == c.DestinationId).FirstOrDefault().Name,
                ShippingCompanyName = lookupValues.Where(l => l.Id == c.ShippingCompanyId).FirstOrDefault().Name,
                DeparturePortName = lookupValues.Where(l => l.Id == c.DeparturePortId).FirstOrDefault().Name,
                ContainerStatusStr = SwitchContainerStatus(c.Status.Value),
                AutoIds = _dbContext.Autos.Where(a => a.ContainerId == c.Id).Select(x => x.Id).ToList(),
                AutoVinNos = c.Autos.Select(a => new Hook<long, string>
                {
                    Value = a.Id,
                    Text = a.VinNo
                }).ToList(),
                CreationDate = c.CreationDate,
                CreationUserId = c.CreationUserId,
                ModificationUserId = c.ModificationUserId,
                ModificationDate = c.ModificationDate,
            }).FirstOrDefault();

            result.Data = models;
            result.Errors = null;
            result.Status = StatusType.Success;

            return result;
        }

        public async Task<bool> DeleteFiles(List<ContainerImages> dbImages)
        {
            string[] files = Directory.GetFiles(SharedSettings.Attachmentspath);
            foreach (string file in files)
            {
                if (dbImages.Any(i => file.Contains(i.Title)))
                {
                    File.Delete(file);
                }
            }
            return true;
        }
    }
}
