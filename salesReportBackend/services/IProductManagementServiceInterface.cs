using Microsoft.AspNetCore.Mvc;
using salesReportBackend.models;
namespace salesReportBackend.services
{
    public interface IProductManagementServiceInterface
    {
        Task<SalesManagementData> CreateSalesManagementDataAsync(SalesManagementData data);
        Task<List<SalesManagementData>> GetSalesManagementDataByUserIdAsync(int userId);
        Task<SalesManagementData> updateSalesManagementDataByIdAsync(Guid id, SalesManagementData updatedData);
        Task<bool> DeleteSalesManagementDataByIdAsync(Guid id);
    }
}
