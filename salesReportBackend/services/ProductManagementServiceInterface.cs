using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using salesReportBackend.context;
using salesReportBackend.models;
using salesReportBackend.services;


namespace salesReportBackend.services
{
    public class ProductManagementServiceInterface(ProductDbContext context) : IProductManagementServiceInterface
    {
        public async Task<SalesManagementData> CreateSalesManagementDataAsync(SalesManagementData data)
        {
            //foreach (var row in data.Rows)
            //{
            //    Console.WriteLine();
            //}
            if (data.DocumentDate.Kind == DateTimeKind.Unspecified)
            {
                data.DocumentDate = DateTime.SpecifyKind(data.DocumentDate, DateTimeKind.Utc);
            }

            context.SalesManagementData.Add(data);
            await context.SaveChangesAsync();
            return data;
        }

        public Task<bool> DeleteSalesManagementDataByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<SalesManagementDataResponse>> GetSalesManagementDataByUserIdAsync(int userId)
        {
            var documents = await context.SalesManagementData
                .Include(document => document.Rows)
                .Where(document => document.UserId == userId)
                .ToListAsync();
                
            return documents
                .GroupBy(document => new
                {
                    document.UserId,
                    document.DocumentDate,
                    document.VoucherNo,
                    document.Narration,
                    document.RoomNumber
                })
                .Select(group => new SalesManagementDataResponse
                {
                    UserId = group.Key.UserId,
                    DocumentDate = group.Key.DocumentDate,
                    VoucherNo = group.Key.VoucherNo,
                    Narration = group.Key.Narration,
                    RoomNumber = group.Key.RoomNumber,
                    Rows = group
                        .OrderBy(document => document.CreatedAt)
                        .SelectMany(document => document.Rows.OrderBy(row => row.LineNo))
                        .Select((row, index) => new SalesManagementRowResponse
                        {
                            LineNo = index + 1,
                            ItemDetail = row.ItemDetail,
                            Qty = row.Qty,
                            Uom = row.Uom,
                            Rate = row.Rate
                        })
                        .ToList()
                })
                .ToList();
        }

        public Task<SalesManagementData> updateSalesManagementDataByIdAsync(Guid id, SalesManagementData updatedData)
        {
            throw new NotImplementedException();
        }

        public async Task<UserLoginCredentialData?> UserLoginCredentials( string UserName )     
        {   
            var user = await context.UserLoginCredentials.FirstOrDefaultAsync(u => u.UserName == UserName); 
            if (user == null)   
            {       
                return null;    
            }           
            return user;    
        }

        public async Task<List<ProductDataModels>> GetProductsAsync()
        {
            return await context.ProductDataModels.ToListAsync();
        }

        public async Task<bool> AddNewProductAsync(string newProduct)
        {
            var product = new ProductDataModels
            {
                ProductName = newProduct
            };

            context.ProductDataModels.Add(product);
            await context.SaveChangesAsync();
            return true;

        }

        public async Task<bool> AddUserToDb(string UserNamee, string Passwordd, string Emaill)
        {
            //if ( UserNamee == "" || Passwordd == "" || Emaill == "" )
            //{
            //     throw new Exception("All Field Are Required to be filled");
            //}     
            var Sher = new UserLoginCredentialData
            {               
                UserName = UserNamee,
                UserHashedPassword = Passwordd,
                UserEmail = Emaill, 
            };                 
            await context.UserLoginCredentials.AddAsync(Sher);
            await context.SaveChangesAsync();
                    
            return true;
        }
    }
}
