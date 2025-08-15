using ConnectSphere.Dtos;

namespace ConnectSphere.Interfaces
{
    public interface ICommerceService
    {
       Task<ServiceResponse<List<GetProductDto>>> GetListings();
       Task<ServiceResponse<Product>> UpdateListing(UpdateProductDto product);
       Task<ServiceResponse<Product>> AddNewProduct(AddProductDto product);
       Task<ServiceResponse<Customer>> AddCustomer(CustomerCreateDto customer);
       Task<ServiceResponse<String>> FundWallet(double request);
       Task<ServiceResponse<String>> PurchaseProduct(PurchaseProductDto request);
       Task<ServiceResponse<vendor>> AddVendor(AddVendorDto request);

    }
}
