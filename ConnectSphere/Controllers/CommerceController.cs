using ConnectSphere.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConnectSphere.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommerceController : ControllerBase
    {
        private readonly ICommerceService _storeService;
        public CommerceController( ICommerceService e_storeService)
        {
       
            _storeService = e_storeService;
        }
        [HttpGet("listings")]
        public async Task<ActionResult<ServiceResponse<GetProductDto>>> Get()
        {
            // Logic to retrieve commerce data by id
            var response = await _storeService.GetListings();
            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }
        }
        [Authorize]
        [HttpPost("add-listing")]
        public async Task<ActionResult<ServiceResponse<Product>>> AddNewProduct(AddProductDto request)
        {
            // Logic to retrieve commerce data by id
            var response = await _storeService.AddNewProduct(request);
            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }
        }
        [Authorize]
        [HttpPost("add-Customer")]
        public async Task<ActionResult<ServiceResponse<Customer>>> AddCustomer(CustomerCreateDto request)
        {

            var response = await _storeService.AddCustomer(request);
            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }
        }
        [Authorize]
        [HttpPut("fund-Wallet")]
        public async Task<ActionResult<ServiceResponse<String>>> FundWallet(double request)
        {
            var response = await _storeService.FundWallet(request);
            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }
        }
        [Authorize]
        [HttpPost("add-Vendor")]
        public async Task<ActionResult<ServiceResponse<vendor>>> AddVendor(AddVendorDto request)
        {
           var response = await _storeService.AddVendor(request);
            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }
        }
        [Authorize]
        [HttpPut("Update-listing")]
        public async Task<ActionResult<ServiceResponse<Product>>> UpdateListing(UpdateProductDto request)
        {
           var response = await _storeService.UpdateListing(request);
            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }
        }
        [Authorize]
        [HttpPut("Purchase-Product")]
        public async Task<ActionResult<ServiceResponse<string>>> PurchaseProduct(PurchaseProductDto request)
        {
           var response = await _storeService.PurchaseProduct(request);
            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }
        }
    }
}
