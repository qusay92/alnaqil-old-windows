using Microsoft.AspNetCore.Mvc;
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
    public class AutoService : EnumExtension, IAutoService
    {
        public readonly AmdDBContext _dbContext;
        public AutoService(AmdDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResponseResult<List<Auto>>> GetAllByUser(long id, string search, byte isArchive, int carStatus, long loadPortId)
        {
            bool isSearch = !string.IsNullOrEmpty(search);
            ResponseResult<List<Auto>> result = new ResponseResult<List<Auto>>();
            List<Auto> autos = await _dbContext.Autos
                .Include(x => x.Container)
                .Include(x => x.Buyer)
                .Include(x => x.Brand)
                .Include(x => x.Images)
                .Include(x=>x.Auction)
                .Include(x=>x.City)
                .Include(x => x.Destination)
                .Include(x => x.LoadPort)
                .Include(x => x.BuyingAccount)

                .Where(c => (c.CreationUserId == id || c.BuyerId == id)
                && c.IsArchive == isArchive)
                .ToListAsync();
          

            List<Auto> models = autos
                .Where(c => ((carStatus > 0) ? SwitchConditionalCarStatus(c, carStatus) : true)
                && ((loadPortId > 0) ? (c.LoadPortId == loadPortId) : true))
                .Select(c => new Auto
                {
                    Id = c.Id,
                    Description = c.Description,
                    CarStatus = c.CarStatus,
                    Type = 0,
                    BrandId = c.BrandId,
                    AuctionId = c.AuctionId,
                    ArrivalDate = c.ContainerId.HasValue ? c.Container.ArrivalDate : null,
                    DepartureDate = c.ContainerId.HasValue ? c.Container.DepartureDate : null,
                    BuyDate = c.BuyDate,
                    BuyingAccountId = c.BuyingAccountId,
                    CityId = c.CityId,
                    Color = c.Color,
                    ContainerId = c.ContainerId,
                    CreationDate = c.CreationDate,
                    CreationUserId = c.CreationUserId,
                    DestinationId = c.DestinationId,
                    BuyerId = c.BuyerId,
                    Engine = c.Engine,
                    LoadPortId = c.LoadPortId,
                    VinNo = c.VinNo,
                    DisplayStatus = c.DisplayStatus,
                    Lot = c.Lot,
                    Model = c.Model,
                    RemainingPayment = c.RemainingPayment,
                    PaperStatus = c.PaperStatus,
                    ModificationUserId = c.ModificationUserId,
                    ModificationDate = c.ModificationDate,
                    Name = c.Name,
                    IsArchive = c.IsArchive,
                    CarStr = c.Brand.Name + " " + c.Name + " " + c.Model,
                    RowColor = c.ContainerId.HasValue ? SwitchStatusByDate(c.Container.DepartureDate, c.Container.ArrivalDate).Color : "",
                    Image = c.Images.Count > 0 ? c.Images.FirstOrDefault().PreviewImageSrc : "", 
                    AuctionName = c.Auction.Name,
                    BrandName = c.Brand.Name,
                    BuyerName = c.Buyer.Name,
                    CityName =  c.City.Name,
                    DestinationName = c.Destination.Name,
                    LoadPortName = c.LoadPort.Name,
                    BuyAccountName = c.BuyingAccountId.HasValue ? c.BuyingAccount.Name : "N/A",
                    ContainerSerial = c.Container != null ? c.Container.SerialNumber : "N/A",
                    DisplayStatusStr = System.Enum.GetName(typeof(DisplayStatus), c.DisplayStatus),
                    PaperStatusStr = SwitchPaperStatus(c.PaperStatus.Value),
                    CarStatusStr = c.ContainerId.HasValue ? SwitchStatusByDate(c.Container.DepartureDate, c.Container.ArrivalDate, true).Status : "Bought New"
                })
                .OrderByDescending(x => x.CreationDate)
                .ToList();

            if (isSearch)
            {
                search = search.ToLower();
                models = models.Where(m => ((m.CarName != null) ? m.CarName.ToLower().Contains(search) : false)
                                        || ((m.AuctionName != null) ? m.AuctionName.ToLower().Contains(search) : false)
                                        || ((m.Color != null) ? m.Color.ToLower().Contains(search) : false)
                                        || ((m.BrandName != null) ? m.BrandName.ToLower().Contains(search) : false)
                                        || ((m.BuyerName != null) ? m.BuyerName.ToLower().Contains(search) : false)
                                        || ((m.CityName != null) ? m.CityName.ToLower().Contains(search) : false)
                                        || ((m.DestinationName != null) ? m.DestinationName.ToLower().Contains(search) : false)
                                        || ((m.LoadPortName != null) ? m.LoadPortName.ToLower().Contains(search) : false)
                                        || ((m.ContainerSerial != null) ? m.ContainerSerial.ToLower().Contains(search) : false)
                                        || ((m.DisplayStatusStr != null) ? m.DisplayStatusStr.ToLower().Contains(search) : false)
                                        || ((m.PaperStatusStr != null) ? m.PaperStatusStr.ToLower().Contains(search) : false)
                                        || ((m.CarStatusStr != null) ? m.CarStatusStr.ToLower().Contains(search) : false)
                                        || ((m.Name != null) ? m.Name.ToLower().Contains(search) : false)
                                        || ((m.Lot != null) ? m.Lot.ToLower().Contains(search) : false)
                                        || ((m.VinNo != null) ? m.VinNo.ToLower().Contains(search) : false)
                                        || ((m.RemainingPayment != null) ? m.RemainingPayment.ToString().ToLower().Contains(search) : false)
                                        || ((m.ArrivalDate.HasValue) ? m.ArrivalDate.Value.ToString("dd/MM/yyyy").Contains(search) : false)
                                        || (m.BuyDate.ToString("dd/MM/yyyy").Contains(search)))
                    .ToList();
            }

            result.Data = models;
            result.Errors = null;
            result.Status = StatusType.Success;

            return result;
        }

        public async Task<ResponseResult<List<Auto>>> SaveAuto(Auto model)
        {
            ResponseResult<List<Auto>> result = new ResponseResult<List<Auto>>();
            List<Auto> dbAutos = await _dbContext.Autos.AsNoTracking().ToListAsync();
            result.Status = StatusType.Failed;
            bool isSaved = false;

            if ((dbAutos != null) && (dbAutos.Count > 0) && dbAutos.Any(a => a.VinNo == model.VinNo && a.Id != model.Id))
            {
                result.Data = null;
                result.Errors = new List<string> { "vinnoalreadyexist" };
                result.Status = StatusType.Failed;

                return result;
            }

            model.BuyDate = model.BuyDate.ToLocalTime();
            if (model.ArrivalDate.HasValue)
            {
                model.ArrivalDate = model.ArrivalDate.Value.ToLocalTime();
            }

            if (model.Id < 1)
            {
                model.CreationDate = DateTime.Now;
                _dbContext.Autos.Add(model);
            }
            else
            {
                model.ModificationDate = DateTime.Now;
                _dbContext.Autos.Update(model);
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
                result = await GetAllByUser(model.CreationUserId.Value, null, 0, 0, 0);
                result.Errors = null;
                result.Status = StatusType.Success;
            }

            return result;
        }

        public async Task<ResponseResult<List<Auto>>> Delete(List<Auto> models)
        {
            ResponseResult<List<Auto>> result = new ResponseResult<List<Auto>>();
            result.Status = StatusType.Failed;
            bool isSaved = false;

            List<AutoImage> dbImagesByAutoId = _dbContext.AutoImages.Where(i => models.Any(m => m.Id == i.AutoId)).ToList();
            await DeleteFiles(dbImagesByAutoId);
            _dbContext.AutoImages.RemoveRange(dbImagesByAutoId);

            _dbContext.Autos.RemoveRange(models);

            isSaved = await _dbContext.SaveChangesAsync() > 0;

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
            List<Auto> autos = _dbContext.Autos.Include(x => x.Container).Where(c => (c.CreationUserId == id || c.BuyerId == id) && c.IsArchive == isArchive).ToList();
            List<LookupValue> loadPorts = _dbContext.LookupValues.Where(c => c.LookupId == 2).ToList();

            var all = new
            {
                BoughtNew = autos.Where(a => a.ContainerId == null || (a.Container.DepartureDate > DateTime.Now && a.Container.ArrivalDate > DateTime.Now)).Count(),
                Loaded = autos.Where(b => b.ContainerId != null && b.Container.DepartureDate <= DateTime.Now && b.Container.ArrivalDate > DateTime.Now).Count(),
                Arrived = autos.Where(c => c.ContainerId != null && c.Container.ArrivalDate <= DateTime.Now).Count()
            };

            var filteredAutos = loadPorts.Select(item => new
            {
                loadPortId = item.Id,
                loadPort = item.Name,
                BoughtNew = autos.Where(a => a.LoadPortId == item.Id && (a.ContainerId == null || (a.Container.DepartureDate > DateTime.Now && a.Container.ArrivalDate > DateTime.Now))).Count(),
                Loaded = autos.Where(b => b.ContainerId != null && b.Container.DepartureDate <= DateTime.Now && b.Container.ArrivalDate > DateTime.Now && b.LoadPortId == item.Id).Count(),
                Arrived = autos.Where(c => c.ContainerId != null && c.Container.ArrivalDate <= DateTime.Now && c.LoadPortId == item.Id).Count()
            }).ToList();

            result = new { all, filteredAutos };

            return result;
        }

        public async Task<ResponseResult<Auto>> GetAutoById(long id)
        {
            ResponseResult<Auto> result = new ResponseResult<Auto>();
            List<Auto> autos = await _dbContext.Autos.Include(c => c.Container).Where(c => c.Id == id).ToListAsync();
            List<LookupValue> lookupValues = _dbContext.LookupValues.ToList();

            Auto models = autos.Select(c => new Auto
            {
                Id = c.Id,
                Description = c.Description,
                CarStatus = c.CarStatus,
                Type = c.Type,
                BrandId = c.BrandId,
                AuctionId = c.AuctionId,
                ArrivalDate = c.ContainerId.HasValue ? c.Container.ArrivalDate : null,
                BuyDate = c.BuyDate,
                BuyingAccountId = c.BuyingAccountId,
                CityId = c.CityId,
                Color = c.Color,
                ContainerId = c.ContainerId,
                CreationDate = c.CreationDate,
                CreationUserId = c.CreationUserId,
                DestinationId = c.DestinationId,
                BuyerId = c.BuyerId,
                Engine = c.Engine,
                LoadPortId = c.LoadPortId,
                VinNo = c.VinNo,
                DisplayStatus = c.DisplayStatus,
                Lot = c.Lot,
                Model = c.Model,
                RemainingPayment = c.RemainingPayment,
                PaperStatus = c.PaperStatus,
                ModificationUserId = c.ModificationUserId,
                ModificationDate = c.ModificationDate,
                Name = c.Name,
                IsArchive = c.IsArchive,
                AuctionName = lookupValues.Where(l => l.Id == c.AuctionId).FirstOrDefault().Name,
                BrandName = lookupValues.Where(l => l.Id == c.BrandId).FirstOrDefault().Name,
                BuyerName = _dbContext.Users.Where(u => u.Id == c.BuyerId).FirstOrDefault().Name,
                BuyerUsername = _dbContext.Users.Where(u => u.Id == c.BuyerId).FirstOrDefault().UserName,
                BuyerMobile = _dbContext.Users.Where(u => u.Id == c.BuyerId).FirstOrDefault().Mobile,
                CityName = lookupValues.Where(l => l.Id == c.CityId).FirstOrDefault().Name,
                DestinationName = lookupValues.Where(l => l.Id == c.DestinationId).FirstOrDefault().Name,
                LoadPortName = lookupValues.Where(l => l.Id == c.LoadPortId).FirstOrDefault().Name,
                BuyAccountName = c.BuyingAccountId.HasValue ? lookupValues.Where(l => l.Id == c.BuyingAccountId).FirstOrDefault().Name : "N/A",
                ContainerSerial = c.ContainerId.HasValue ? c.Container.SerialNumber : null,
                DisplayStatusStr = System.Enum.GetName(typeof(DisplayStatus), c.DisplayStatus),
                PaperStatusStr = SwitchPaperStatus(c.PaperStatus.Value),
                CarStatusStr = SwitchCarStatus(c.CarStatus),
                TypeStr = SwitchCarType(c.CarType),
                BookNo = c.ContainerId.HasValue ? c.Container.BookNo : null,
                DepartureDate = c.ContainerId.HasValue ? c.Container.DepartureDate : null,
                ShippingCompany = c.ContainerId.HasValue ? lookupValues.Where(l => l.Id == c.Container.ShippingCompanyId).FirstOrDefault().Name : null
            }).FirstOrDefault();

            result.Data = models;
            result.Errors = null;
            result.Status = StatusType.Success;
            return result;
        }

        public async Task<bool> DeleteFiles(List<AutoImage> dbImages)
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
