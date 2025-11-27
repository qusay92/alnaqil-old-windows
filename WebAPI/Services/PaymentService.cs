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
    public class PaymentService : EnumExtension, IPaymentService
    {
        public readonly AmdDBContext _dbContext;
        public PaymentService(AmdDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResponseResult<object>> GetPayment(long autoId, int paymentType)
        {
            decimal debitAmount = 0;
            ResponseResult<object> result = new ResponseResult<object>();
            List<PaymentDetails> paymentDetails = new List<PaymentDetails>();
            Payment payment = await _dbContext.Payments.Where(c => c.AutoId == autoId && (int)c.PaymentType == paymentType).FirstOrDefaultAsync();
            List<PaymentDetails> debits = await _dbContext.PaymentDetails.Include(x => x.Payment).Where(c => c.Payment.AutoId == autoId && c.Payment.PaymentType == PaymentType.Debit).AsNoTracking().ToListAsync();
            List<LookupValue> lookupValues = _dbContext.LookupValues.ToList();

            if (debits != null && debits.Count > 0)
                debitAmount = debits.Sum(x => x.Amount);

            if (payment != null)
            {
                paymentDetails = _dbContext.PaymentDetails.Include(x => x.Payment).Where(x => x.Payment.AutoId == autoId && (int)x.Payment.PaymentType == paymentType).Select(c => new PaymentDetails
                {
                    Id = c.Id,
                    Amount = c.Amount,
                    BuyType = c.BuyType,
                    CashType = c.CashType,
                    Notes = c.Notes,
                    PayDate = c.PayDate,
                    PaymentId = c.PaymentId,
                    Payment = c.Payment,
                    BuyTypeStr = SwitchBuyType((int)c.BuyType),
                    CashTypeStr = System.Enum.GetName(typeof(CashType), c.CashType),
                    DebitAmount = debitAmount
                }).AsNoTracking().ToList();
            }

            result.Data = new { payment, paymentDetails, debitAmount };
            result.Errors = null;
            result.Status = StatusType.Success;

            return result;
        }

        public async Task<ResponseResult<object>> SavePaymentDetails(PaymentDetails model)
        {
            ResponseResult<object> result = new ResponseResult<object>();
            result.Status = StatusType.Failed;
            bool isSaved = false;

            model.PayDate = model.PayDate.ToLocalTime();
            if (model.Id < 1)
            {
                _dbContext.PaymentDetails.Add(model);
            }
            else
            {
                _dbContext.PaymentDetails.Update(model);
            }

            isSaved = await _dbContext.SaveChangesAsync() > 0;

            if (isSaved)
            {
                result.Data = null;
                result.Errors = null;
                result.Status = StatusType.Success;
            }

            return result;
        }

        public async Task<ResponseResult<object>> Delete(List<PaymentDetails> models)
        {
            ResponseResult<object> result = new ResponseResult<object>();
            result.Status = StatusType.Failed;
            bool isSaved = false;

            _dbContext.PaymentDetails.RemoveRange(models);

            isSaved = await _dbContext.SaveChangesAsync() > 0;

            if (isSaved)
            {
                result.Data = null;
                result.Errors = null;
                result.Status = StatusType.Success;
            }

            return result;
        }

        public async Task<ResponseResult<object>> SavePayment(Payment model)
        {
            ResponseResult<object> result = new ResponseResult<object>();
            result.Status = StatusType.Failed;
            bool isSaved = false;
            var payment = model;

            if (model.Id < 1)
            {
                payment = _dbContext.Payments.Add(model).Entity;
            }
            else
            {
                _dbContext.Payments.Update(model);
            }

            isSaved = await _dbContext.SaveChangesAsync() > 0;

            if (isSaved)
            {
                result.Data = payment;
                result.Errors = null;
                result.Status = StatusType.Success;
            }

            return result;
        }
    }
}
