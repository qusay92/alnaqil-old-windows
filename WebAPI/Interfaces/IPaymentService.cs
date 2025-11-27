using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPI.Models;
using WebAPI.Utilities;

namespace WebAPI.Interfaces
{
    public interface IPaymentService
    {
        Task<ResponseResult<object>> GetPayment(long autoId, int paymentType);
        Task<ResponseResult<object>> SavePaymentDetails(PaymentDetails model);
        Task<ResponseResult<object>> Delete(List<PaymentDetails> model);
        Task<ResponseResult<object>> SavePayment(Payment model);
    }
}
