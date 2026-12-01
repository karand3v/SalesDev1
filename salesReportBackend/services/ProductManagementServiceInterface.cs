using salesReportBackend.context;
using salesReportBackend.models;
using salesReportBackend.services;


namespace salesReportBackend.services
{
    public class ProductManagementServiceInterface(ProductDbContext context) : IProductManagementServiceInterface
    {
        public async Task<SalesManagementData> CreateSalesManagementDataAsync(SalesManagementData data)
        {
            context.SalesManagementData.Add(data);
            context.SalesManagementData.Attach(data);
            await context.SaveChangesAsync();
            return data;
        }

        public Task<bool> DeleteSalesManagementDataByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<List<SalesManagementData>> GetSalesManagementDataByUserIdAsync(int userId)
        {

            var data = context.SalesManagementData.Where(sm => sm.UserId == userId).ToList();
            return Task.FromResult(data);

        }

        public Task<SalesManagementData> updateSalesManagementDataByIdAsync(Guid id, SalesManagementData updatedData)
        {
            throw new NotImplementedException();
        }
    }
}
