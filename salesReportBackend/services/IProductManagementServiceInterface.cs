using Microsoft.AspNetCore.Mvc;
using salesReportBackend.models;
namespace salesReportBackend.services
{
    public interface IProductManagementServiceInterface
    {   
        Task<SalesManagementData> CreateSalesManagementDataAsync(SalesManagementData data);
        Task<List<SalesManagementDataResponse>> GetSalesManagementDataByUserIdAsync(int userId);
        Task<SalesManagementData> updateSalesManagementDataByIdAsync(Guid id, SalesManagementData updatedData);
        Task<bool> DeleteSalesManagementDataByIdAsync(Guid id);
        Task<UserLoginCredentialData> UserLoginCredentials(string UserName );

        Task<List<ProductDataModels>> GetProductsAsync();
        Task<bool> AddNewProductAsync(string newProduct);

        Task<bool> AddUserToDb(string UserName, string Password, string Email);
    }
}
