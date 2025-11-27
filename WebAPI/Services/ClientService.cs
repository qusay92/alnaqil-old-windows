using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using WebAPI.DTOs;
using WebAPI.Interfaces;
using WebAPI.Models;
using WebAPI.Utilities;
using static WebAPI.Utilities.Enum;

namespace WebAPI.Services
{
    public class ClientService : IClientService
    {
        public readonly AmdDBContext _dbContext;
        public ClientService(AmdDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResponseResult<List<User>>> GetClients(long userId, string search, bool hasPermission)
        {
            bool isSearch = !string.IsNullOrEmpty(search);
            List<User> clients = new List<User>();
            ResponseResult<List<User>> result = new ResponseResult<List<User>>();
            if (hasPermission)
            {
                clients = _dbContext.Users.Where(u => (u.Type == (int)UserType.Client)).OrderBy(x => x.Name).ToList();
            }
            else
            {
                clients = _dbContext.Users.Where(u => (u.Type == (int)UserType.Client) && u.Id == userId).OrderBy(x => x.Name).ToList();
            }


            if (isSearch)
            {
                search = search.ToLower();
                clients = clients.Where(m => ((m.Name != null) ? m.Name.ToLower().Contains(search) : false)
                                        || ((m.UserName != null) ? m.UserName.ToLower().Contains(search) : false)
                                        || ((m.Address != null) ? m.Address.ToLower().Contains(search) : false)
                                        || ((m.Mobile != null) ? m.Mobile.ToLower().Contains(search) : false))
                    .ToList();
            }

            result.Data = clients;
            result.Errors = null;
            result.Status = StatusType.Success;

            return result;
        }

        public async Task<ResponseResult<List<User>>> SaveClient(User model, bool editPassword)
        {
            ResponseResult<List<User>> result = new ResponseResult<List<User>>();
            result.Status = StatusType.Failed;
            bool isSaved = false;

            var users = _dbContext.Users.AsNoTracking().ToList();
            if ((users != null) && (users.Count > 0) && users.Any(u => (u.Name.ToLower() == model.Name.ToLower()) && (u.Id != model.Id)))
            {
                result.Data = null;
                result.Errors = new List<string> { "namealreadyaexist" };
                result.Status = StatusType.Failed;
            }
            else if ((users != null) && (users.Count > 0) && users.Any(u => (u.UserName.ToLower() == model.UserName.ToLower()) && (u.Id != model.Id)))
            {
                result.Data = null;
                result.Errors = new List<string> { "usernamealreadyexist" };
                result.Status = StatusType.Failed;
            }
            else
            {

                if (model.Id < 1)
                {
                    model.Password = EncryptPassword(model.Password);
                    model.CreationDate = DateTime.Now;
                    _dbContext.Users.Add(model);
                }
                else
                {
                    model.Password = editPassword ? EncryptPassword(model.Password) : model.Password;
                    model.ModificationDate = DateTime.Now;
                    try
                    {
                        _dbContext.Users.Update(model);
                    }
                    catch (Exception ex)
                    {
                        ;
                    }
                    
                }

                isSaved = await _dbContext.SaveChangesAsync() > 0;

                if (isSaved)
                {
                    result = await GetClients(0, null, true);
                    result.Errors = null;
                    result.Status = StatusType.Success;
                }
        }

            return result;
        }

        public async Task<ResponseResult<List<User>>> Delete(List<User> models)
        {
            ResponseResult<List<User>> result = new ResponseResult<List<User>>();
            result.Status = StatusType.Failed;
            bool isSaved = false;

            try
            {
                _dbContext.Users.RemoveRange(models);

                isSaved = await _dbContext.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                ;
            }

            if (isSaved)
            {
                result = await GetClients(0, null, true);
                result.Errors = null;
                result.Status = StatusType.Success;
            }
            else
            {
                result.Data = null;
                result.Errors = new List<string> { "cannotdeletethisclientbecauseithasrelateddata" };
                result.Status = StatusType.Failed;
            }

            return result;
        }

        public async Task<ResponseResult<ClientPaymentDetails>> GetClientDetails(long clientId, string search)
        {
            ResponseResult<ClientPaymentDetails> result = new ResponseResult<ClientPaymentDetails>();
            string clientName = _dbContext.Users.Where(u => u.Id == clientId).FirstOrDefault().Name;
            var payments = await _dbContext.Payments.Include(x => x.Auto).ThenInclude(x => x.Container).Include(x => x.PaymentDetails).Where(p => p.Auto.BuyerId == clientId).OrderBy(x => x.Auto.BuyDate).ToListAsync();
            var paymentDetails = await _dbContext.PaymentDetails.Include(x => x.Payment).ThenInclude(x => x.Auto).ThenInclude(x => x.Container).Where(p => p.Payment.Auto.BuyerId == clientId).ToListAsync();
            List<LookupValue> lookupValues = _dbContext.LookupValues.ToList();
            bool isSearch = !string.IsNullOrEmpty(search);

            var groupedPayments = payments.GroupBy(g => g.AutoId).ToList();

            var details = groupedPayments.Select(p => new Details
            {
                Total = paymentDetails.Where(pd => (pd.Payment.PaymentType == PaymentType.Debit) && ((p.Key == pd.Payment.AutoId))).Sum(x => x.Amount),
                Payed = paymentDetails.Where(pd => (pd.Payment.PaymentType == PaymentType.Credit) && (p.Key == pd.Payment.AutoId)).Sum(x => x.Amount),
                Required = paymentDetails.Where(pd => (pd.Payment.PaymentType == PaymentType.Debit) && (p.Key == pd.Payment.AutoId)).Sum(x => x.Amount) - paymentDetails.Where(pd => (pd.Payment.PaymentType == PaymentType.Credit) && (p.Key == pd.Payment.AutoId)).Sum(x => x.Amount),
                Commission = paymentDetails.Where(pd => (pd.BuyType == BuyType.Commission) && (p.Key == pd.Payment.AutoId) && (pd.Payment.PaymentType == PaymentType.Debit)).Sum(x => x.Amount),
                CustomsClearance = paymentDetails.Where(pd => (pd.BuyType == BuyType.CustomsClearance) && (p.Key == pd.Payment.AutoId) && (pd.Payment.PaymentType == PaymentType.Debit)).Sum(x => x.Amount),
                PurchaseOrder = paymentDetails.Where(pd => (pd.BuyType == BuyType.PurchaseOrder) && (p.Key == pd.Payment.AutoId) && (pd.Payment.PaymentType == PaymentType.Debit)).Sum(x => x.Amount),
                Fees = paymentDetails.Where(pd => (pd.BuyType == BuyType.Fees) && (p.Key == pd.Payment.AutoId) && (pd.Payment.PaymentType == PaymentType.Debit)).Sum(x => x.Amount),
                InnerFreight = paymentDetails.Where(pd => (pd.BuyType == BuyType.InnerFreight) && (p.Key == pd.Payment.AutoId) && (pd.Payment.PaymentType == PaymentType.Debit)).Sum(x => x.Amount),
                Other = paymentDetails.Where(pd => (pd.BuyType == BuyType.Other) && (p.Key == pd.Payment.AutoId) && (pd.Payment.PaymentType == PaymentType.Debit)).Sum(x => x.Amount),
                PurchasePrice = paymentDetails.Where(pd => (pd.BuyType == BuyType.PurchasePrice) && (p.Key == pd.Payment.AutoId) && (pd.Payment.PaymentType == PaymentType.Debit)).Sum(x => x.Amount),
                SeaFreight = paymentDetails.Where(pd => (pd.BuyType == BuyType.SeaFreight) && (p.Key == pd.Payment.AutoId) && (pd.Payment.PaymentType == PaymentType.Debit)).Sum(x => x.Amount),
                StorageFees = paymentDetails.Where(pd => (pd.BuyType == BuyType.StorageFees) && (p.Key == pd.Payment.AutoId) && (pd.Payment.PaymentType == PaymentType.Debit)).Sum(x => x.Amount),
                ArrivalDate = (p.Where(i => i.AutoId == p.Key).FirstOrDefault().Auto.Container != null) ? p.Where(i => i.AutoId == p.Key).FirstOrDefault().Auto.Container.ArrivalDate : null,
                BuyDate = p.Where(i => i.AutoId == p.Key).FirstOrDefault().Auto.BuyDate,
                Container = (p.Where(i => i.AutoId == p.Key).FirstOrDefault().Auto.Container != null) ? p.Where(i => i.AutoId == p.Key).FirstOrDefault().Auto.Container.SerialNumber : null,
                Lot = p.Where(i => i.AutoId == p.Key).FirstOrDefault().Auto.Lot,
                Vin = p.Where(i => i.AutoId == p.Key).FirstOrDefault().Auto.VinNo,
                Car = lookupValues.Where(l => l.Id == p.Where(c => c.AutoId == p.Key).FirstOrDefault().Auto.BrandId).FirstOrDefault().Name + " " + p.Where(i => i.AutoId == p.Key).FirstOrDefault().Auto.Name + " " + p.Where(i => i.AutoId == p.Key).FirstOrDefault().Auto.Model,
                City = lookupValues.Where(l => l.Id == p.Where(c => c.AutoId == p.Key).FirstOrDefault().Auto.CityId).FirstOrDefault().Name,
                Destination = lookupValues.Where(l => l.Id == p.Where(c => c.AutoId == p.Key).FirstOrDefault().Auto.DestinationId).FirstOrDefault().Name,
                LoadPort = lookupValues.Where(l => l.Id == p.Where(c => c.AutoId == p.Key).FirstOrDefault().Auto.LoadPortId).FirstOrDefault().Name
            }).ToList();

            var header = new Header
            {
                Total = details.Sum(d => d.Total),
                Payed = details.Sum(d => d.Payed),
                Required = details.Sum(d => d.Required),
                Commission = details.Sum(d => d.Commission),
                CustomsClearance = details.Sum(d => d.CustomsClearance),
                PurchaseOrder = details.Sum(d => d.PurchaseOrder),
                Fees = details.Sum(d => d.Fees),
                InnerFreight = details.Sum(d => d.InnerFreight),
                Other = details.Sum(d => d.Other),
                PurchasePrice = details.Sum(d => d.PurchasePrice),
                SeaFreight = details.Sum(d => d.SeaFreight),
                StorageFees = details.Sum(d => d.StorageFees),
            };

            var footer = new Footer
            {
                Total = details.Sum(d => d.Total),
                Payed = details.Sum(d => d.Payed),
                Required = details.Sum(d => d.Required),
                Commission = details.Sum(d => d.Commission),
                CustomsClearance = details.Sum(d => d.CustomsClearance),
                PurchaseOrder = details.Sum(d => d.PurchaseOrder),
                Fees = details.Sum(d => d.Fees),
                InnerFreight = details.Sum(d => d.InnerFreight),
                Other = details.Sum(d => d.Other),
                PurchasePrice = details.Sum(d => d.PurchasePrice),
                SeaFreight = details.Sum(d => d.SeaFreight),
                StorageFees = details.Sum(d => d.StorageFees),
            };

            if (isSearch)
            {
                search = search.ToLower();
                details = details.Where(m => ((m.Car != null) ? m.Car.ToLower().Contains(search) : false)
                                        || ((m.Container != null) ? m.Container.ToLower().Contains(search) : false)
                                        || ((m.Lot != null) ? m.Lot.ToLower().Contains(search) : false)
                                        || ((m.Vin != null) ? m.Vin.ToLower().Contains(search) : false))
                    .ToList();

                footer = new Footer
                {
                    Total = details.Sum(d => d.Total),
                    Payed = details.Sum(d => d.Payed),
                    Required = details.Sum(d => d.Required),
                    Commission = details.Sum(d => d.Commission),
                    CustomsClearance = details.Sum(d => d.CustomsClearance),
                    PurchaseOrder = details.Sum(d => d.PurchaseOrder),
                    Fees = details.Sum(d => d.Fees),
                    InnerFreight = details.Sum(d => d.InnerFreight),
                    Other = details.Sum(d => d.Other),
                    PurchasePrice = details.Sum(d => d.PurchasePrice),
                    SeaFreight = details.Sum(d => d.SeaFreight),
                    StorageFees = details.Sum(d => d.StorageFees),
                };
            }

            result.Data = new ClientPaymentDetails
            {
                Header = header,
                Details = details,
                Footer = footer,
                ClientName = clientName
            };

            result.Errors = null;
            result.Status = StatusType.Success;


            return result;
        }

        public async Task<ResponseResult<ClientInfo>> GetClientsInfo(long userId, string search, bool hasPermission)
        {
            ResponseResult<ClientInfo> result = new ResponseResult<ClientInfo>();
            try
            {
                List<User> clients = new List<User>();
                clients = await _dbContext.Users.Where(u => u.Type == (int)UserType.Client && (hasPermission == true ? true : u.Id == userId)).ToListAsync();
                var autos = await _dbContext.Autos.ToListAsync();
                var paymentDetails = await _dbContext.PaymentDetails.Include(x => x.Payment).ThenInclude(x => x.Auto).ThenInclude(x => x.Container).ToListAsync();
                bool isSearch = !string.IsNullOrEmpty(search);

                var details = clients.Select(p => new InfoDetails
                {
                    Id = p.Id,
                    Name = p.Name,
                    CarCount = autos.Where(a => a.BuyerId == p.Id).Count(),
                    Total = paymentDetails.Where(pd => (pd.Payment.PaymentType == PaymentType.Debit) && ((pd.Payment.Auto.BuyerId == p.Id))).Sum(x => x.Amount),
                    Payed = paymentDetails.Where(pd => (pd.Payment.PaymentType == PaymentType.Credit) && (pd.Payment.Auto.BuyerId == p.Id)).Sum(x => x.Amount),
                    Required = paymentDetails.Where(pd => (pd.Payment.PaymentType == PaymentType.Debit) && (pd.Payment.Auto.BuyerId == p.Id)).Sum(x => x.Amount) - paymentDetails.Where(pd => (pd.Payment.PaymentType == PaymentType.Credit) && (pd.Payment.Auto.BuyerId == p.Id)).Sum(x => x.Amount),
                    Commission = paymentDetails.Where(pd => (pd.BuyType == BuyType.Commission) && (pd.Payment.Auto.BuyerId == p.Id) && (pd.Payment.PaymentType == PaymentType.Debit)).Sum(x => x.Amount),
                    CustomsClearance = paymentDetails.Where(pd => (pd.BuyType == BuyType.CustomsClearance) && (pd.Payment.Auto.BuyerId == p.Id) && (pd.Payment.PaymentType == PaymentType.Debit)).Sum(x => x.Amount),
                    PurchaseOrder = paymentDetails.Where(pd => (pd.BuyType == BuyType.PurchaseOrder) && (pd.Payment.Auto.BuyerId == p.Id) && (pd.Payment.PaymentType == PaymentType.Debit)).Sum(x => x.Amount),
                    Fees = paymentDetails.Where(pd => (pd.BuyType == BuyType.Fees) && (pd.Payment.Auto.BuyerId == p.Id) && (pd.Payment.PaymentType == PaymentType.Debit)).Sum(x => x.Amount),
                    InnerFreight = paymentDetails.Where(pd => (pd.BuyType == BuyType.InnerFreight) && (pd.Payment.Auto.BuyerId == p.Id) && (pd.Payment.PaymentType == PaymentType.Debit)).Sum(x => x.Amount),
                    Other = paymentDetails.Where(pd => (pd.BuyType == BuyType.Other) && (pd.Payment.Auto.BuyerId == p.Id) && (pd.Payment.PaymentType == PaymentType.Debit)).Sum(x => x.Amount),
                    PurchasePrice = paymentDetails.Where(pd => (pd.BuyType == BuyType.PurchasePrice) && (pd.Payment.Auto.BuyerId == p.Id) && (pd.Payment.PaymentType == PaymentType.Debit)).Sum(x => x.Amount),
                    SeaFreight = paymentDetails.Where(pd => (pd.BuyType == BuyType.SeaFreight) && (pd.Payment.Auto.BuyerId == p.Id) && (pd.Payment.PaymentType == PaymentType.Debit)).Sum(x => x.Amount),
                    StorageFees = paymentDetails.Where(pd => (pd.BuyType == BuyType.StorageFees) && (pd.Payment.Auto.BuyerId == p.Id) && (pd.Payment.PaymentType == PaymentType.Debit)).Sum(x => x.Amount),
                })
                    .OrderBy(x => x.Name)
                    .ToList();

                var footer = new InfoFooter
                {
                    Total = details.Sum(d => d.Total),
                    Payed = details.Sum(d => d.Payed),
                    Required = details.Sum(d => d.Required),
                    Commission = details.Sum(d => d.Commission),
                    CustomsClearance = details.Sum(d => d.CustomsClearance),
                    PurchaseOrder = details.Sum(d => d.PurchaseOrder),
                    Fees = details.Sum(d => d.Fees),
                    InnerFreight = details.Sum(d => d.InnerFreight),
                    Other = details.Sum(d => d.Other),
                    PurchasePrice = details.Sum(d => d.PurchasePrice),
                    SeaFreight = details.Sum(d => d.SeaFreight),
                    StorageFees = details.Sum(d => d.StorageFees),
                };

                if (isSearch)
                {
                    search = search.ToLower();
                    details = details.Where(m => ((m.Name != null) ? m.Name.ToLower().Contains(search) : false))
                        .ToList();

                    footer = new InfoFooter
                    {
                        Total = details.Sum(d => d.Total),
                        Payed = details.Sum(d => d.Payed),
                        Required = details.Sum(d => d.Required),
                        Commission = details.Sum(d => d.Commission),
                        CustomsClearance = details.Sum(d => d.CustomsClearance),
                        PurchaseOrder = details.Sum(d => d.PurchaseOrder),
                        Fees = details.Sum(d => d.Fees),
                        InnerFreight = details.Sum(d => d.InnerFreight),
                        Other = details.Sum(d => d.Other),
                        PurchasePrice = details.Sum(d => d.PurchasePrice),
                        SeaFreight = details.Sum(d => d.SeaFreight),
                        StorageFees = details.Sum(d => d.StorageFees),
                    };
                }

                result.Data = new ClientInfo
                {
                    InfoDetails = details,
                    InfoFooter = footer
                };
                result.Errors = null;
                result.Status = StatusType.Success;

            }
            catch (Exception ex)
            {
                ;
            }

            return result;
        }

        private bool ValidatePassword(string password, User user)
        {
            string savedPasswordHash = user.Password;
            byte[] hashBytes = Convert.FromBase64String(savedPasswordHash);
            byte[] salt = new byte[16];
            Array.Copy(hashBytes, 0, salt, 0, 16);

            var pdkdf2 = new Rfc2898DeriveBytes(password, salt, 10000);
            byte[] hash = pdkdf2.GetBytes(20);

            int ok = 1;
            for (int i = 0; i < 20; i++)
            {
                if (hashBytes[i + 16] != hash[i])
                    ok = 0;
            }
            if (ok == 1)
            {
                return true;
            }

            return false;
        }

        private string EncryptPassword(string password)
        {
            byte[] salt;
            new RNGCryptoServiceProvider().GetBytes(salt = new byte[16]);

            var pdk = new Rfc2898DeriveBytes(password, salt, 10000);
            byte[] hash = pdk.GetBytes(20);
            byte[] hashBytes = new byte[36];

            Array.Copy(salt, 0, hashBytes, 0, 16);
            Array.Copy(hash, 0, hashBytes, 16, 20);

            string savedPasswordHash = Convert.ToBase64String(hashBytes);

            return savedPasswordHash;
        }
    }
}
