using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using WebAPI.DTOs;
using WebAPI.Interfaces;
using WebAPI.Models;
using WebAPI.Utilities;
using Microsoft.AspNetCore.Authorization;
using static WebAPI.Utilities.Enum;

namespace WebAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : Controller
    {
        public readonly IPaymentService _repo;
        public PaymentsController(IPaymentService repo)
        {
            _repo = repo;
        }

        [HttpGet("GetPayment/{autoId}/{paymentType}")]
        public async Task<ResponseResult<object>> GetPayment(long autoId, int paymentType)
        {
            return await _repo.GetPayment(autoId, paymentType);
        }

        [HttpPost("SavePayment")]
        public async Task<ResponseResult<object>> SavePayment([FromBody] Payment model)
        {
            return await _repo.SavePayment(model);
        }

        [HttpPost("SavePaymentDetails")]
        public async Task<ResponseResult<object>> SavePaymentDetails([FromBody] PaymentDetails model)
        {
            return await _repo.SavePaymentDetails(model);
        }

        [HttpPost("Delete")]
        public async Task<ResponseResult<object>> Delete([FromBody] List<PaymentDetails> model)
        {
            return await _repo.Delete(model);
        }
    }
}
