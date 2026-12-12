using Microsoft.AspNetCore.Mvc;
using salesReportBackend.models;
namespace salesReportBackend.services
{
    public interface IProductManagementServiceInterface
    {   
        Task<SalesManagementData> CreateSalesManagementDataAsync(SalesManagementData data);
        Task<List<SalesManagementDataResponse>> GetSalesManagementDataByUserIdAsync(int userId);
        Task<SalesManagementData?> updateSalesManagementDataByIdAsync(Guid id, SalesManagementData updatedData);
        Task<UserLoginCredentialData> UserLoginCredentials(string UserName );

        Task<List<ProductDataModels>> GetProductsAsync();
        Task<bool> AddNewProductAsync(ProductDataModels newProduct);

        Task<List<SalesManagementDataResponse>> GetProfileByUserName(string UserName);
        Task<string> AddUserToDb(string UserName, string Password, string Email);

        //Task<ProductDataModels> getAllProductsAsync()
    }
}
