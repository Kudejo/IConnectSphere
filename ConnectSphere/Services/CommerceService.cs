using ConnectSphere.Data;
using ConnectSphere.Dtos;
using ConnectSphere.Models.E_store;
using System.Security.Claims;

namespace ConnectSphere.Services
{
    public class CommerceService : ICommerceService
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public CommerceService(DataContext context, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _mapper = mapper;
            _httpContextAccessor=httpContextAccessor;
        }

        private int GetUserId() => int.Parse(_httpContextAccessor.HttpContext!.User
            .FindFirstValue(ClaimTypes.NameIdentifier)!);
        public async Task<ServiceResponse<Customer>> AddCustomer(CustomerCreateDto request)
        {
            var response = new ServiceResponse<Customer>();
            try 
            {
                var newCustomer = _mapper.Map<Customer>(request);
                newCustomer.User = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == GetUserId());

                await _context.Customers.AddAsync(newCustomer);
                await _context.SaveChangesAsync();
                response.Data = newCustomer;
                response.Message = "Customer added successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<ServiceResponse<Product>> AddNewProduct(AddProductDto product)
        {
            var response = new ServiceResponse<Product>();
            try {
                var newProduct = _mapper.Map<Product>(product);
                var vendor = await _context.Vendors
                    .FirstOrDefaultAsync(v => v.UserId == GetUserId());
                if (vendor == null)
                {
                    response.Success = false;
                    response.Message = "Current user is not a vendor.";
                    return response;
                }
                newProduct.Vendor = vendor;

                await _context.listings.AddAsync(newProduct);
                
                await _context.SaveChangesAsync();
                response.Data = newProduct;
                response.Message = "Product added successfully.";
            }
            catch (Exception ex)  
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<ServiceResponse<List<GetProductDto>>> GetListings()
        {
            var response = new ServiceResponse<List<GetProductDto>>();
            try
            { 
                var products = await _context.listings
                    .Include(p => p.Vendor)
                    .ToListAsync();

                response.Data = _mapper.Map<List<GetProductDto>>(products);
                response.Success = true;
                response.Message = "Products retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<ServiceResponse<string>> FundWallet(double request)
        {
            var response = new ServiceResponse<string>();
            try 
            {
                var customer = await _context.Customers
                     .FirstOrDefaultAsync(c => c.UserId == GetUserId());
                if (customer == null)
                {
                    response.Success = false;
                    response.Message = "Customer not found.";
                    return response;
                }
                customer.wallet += request;
                _context.Customers.Update(customer);
                await _context.SaveChangesAsync();
                
                response.Data = $"Wallet funded successfully. New balance: {customer.wallet}";
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<ServiceResponse<vendor>> AddVendor(AddVendorDto request)
        {
            var response = new ServiceResponse<vendor>();
            try
            {
                var newVendor =_mapper.Map<vendor>(request);
                
                newVendor.User = await _context.Users.FirstOrDefaultAsync(u => u.Id == GetUserId());
                newVendor.User.Role = UserRole.Vendor;
                _context.Users.Update(newVendor.User);
                await _context.Vendors.AddAsync(newVendor);
                await _context.SaveChangesAsync();
                response.Success = true;
                response.Data = newVendor;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<ServiceResponse<Product>> UpdateListing(UpdateProductDto request)
        {
            var response = new ServiceResponse<Product>();
            try { 
                var existingProduct = await _context.listings
                    .FirstOrDefaultAsync(p => p.Id == request.Id && p.Vendor.UserId == GetUserId());
                if (existingProduct == null)
                {
                    response.Success = false;
                    response.Data = null;
                    response.Message = "Product not found or you are not authorized to update it.";
                    return response;
                }
                _mapper.Map(request, existingProduct);

                
                await _context.SaveChangesAsync();
                
                response.Data = existingProduct;
                response.Success = true;
                response.Message = "Product updated successfully.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<ServiceResponse<string>> PurchaseProduct(PurchaseProductDto request)
        {
            var response = new ServiceResponse<string>();
            try {   
            
                var product = await _context.listings
                    .FirstOrDefaultAsync(p => p.Id == request.ProductId);
                if (product == null)
                {
                    response.Success = false;
                    response.Message = "Product not found.";
                    return response;
                }
                var customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.UserId == GetUserId());
                
                
                if (customer.wallet < product.Price)
                {
                    response.Success = false;
                    response.Message = "Insufficient wallet balance.";
                    return response;
                }
                customer.wallet -= product.Price;
                customer.OrderedProducts.Add(product);
                _context.Customers.Update(customer);
                product.OrderedBy.Add(customer);
                _context.listings.Update(product);
                // Here you would typically create a purchase record, but for simplicity, we just deduct the wallet.

                await _context.SaveChangesAsync();
                
                response.Data = $"{product.Name} has been purchased successfully. Remaining balance: {customer.wallet}";
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
    }
}
