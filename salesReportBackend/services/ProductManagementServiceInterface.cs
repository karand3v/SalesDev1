using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using salesReportBackend.context;
using salesReportBackend.Migrations;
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
                    Id = group.OrderBy(document => document.CreatedAt).First().Id,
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

        public async Task<SalesManagementData?> updateSalesManagementDataByIdAsync(Guid id, SalesManagementData updatedData)
        {
            await using var transaction = await context.Database.BeginTransactionAsync();

            var existing = await context.SalesManagementData
                .FromSqlInterpolated($"SELECT * FROM \"SalesManagementData\" WHERE \"Id\" = {id} FOR UPDATE")
                .FirstOrDefaultAsync();
                
            if (existing == null)
            {
                return null;
            }

            existing.DocumentDate = updatedData.DocumentDate.Kind == DateTimeKind.Local
                ? updatedData.DocumentDate.ToUniversalTime()
                : DateTime.SpecifyKind(updatedData.DocumentDate, DateTimeKind.Utc);
            existing.VoucherNo = updatedData.VoucherNo;
            existing.Narration = updatedData.Narration;
            existing.RoomNumber = updatedData.RoomNumber;

            await context.SaveChangesAsync();

            if (updatedData.Rows != null && updatedData.Rows.Count > 0)
            {
                await context.SalesManagementRows.Where(r => r.SalesManagementDataId == existing.Id).ExecuteDeleteAsync();

                var newRows = updatedData.Rows.Select((row, index) => new SalesManagementRow
                {
                    SalesManagementDataId = existing.Id,
                    LineNo = row.LineNo > 0 ? row.LineNo : index + 1,
                    ItemDetail = row.ItemDetail,
                    Qty = row.Qty,
                    Uom = row.Uom,
                    Rate = row.Rate,
                }).ToList();

                context.SalesManagementRows.AddRange(newRows);
                await context.SaveChangesAsync();
                existing.Rows = newRows;
            }
            //else
            //{
            //    await context.Entry(existing).Collection(d => d.Rows).LoadAsync();
            //}

            await transaction.CommitAsync();
            return existing;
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


        // get route for getting all the products
        public async Task<List<ProductDataModels>> GetProductsAsync()
        {
            return await context.ProductDataModels.ToListAsync();
        }



        // add new product Return true or false if created or not 
        public async Task<bool> AddNewProductAsync(ProductDataModels newProduct)
        {
            var product = new ProductDataModels
            {
                ProductName = newProduct.ProductName,
                ProductCategory = newProduct.ProductCategory,
                ProductDescription = newProduct.ProductDescription,
                ProductImage = newProduct.ProductImage,
                ProductPrice = newProduct.ProductPrice
            };

            context.ProductDataModels.Add(product);
            await context.SaveChangesAsync();
            return true;

        }




        // create new User
        public async Task<string> AddUserToDb(string UserNamee, string Passwordd, string Emaill)
        {
            //if ( UserNamee == "" || Passwordd == "" || Emaill == "" )
            //{
            //     throw new Exception("All Field Are Required to be filled");
            //}     

            if( string.IsNullOrWhiteSpace(UserNamee) || string.IsNullOrWhiteSpace(Passwordd) || string.IsNullOrWhiteSpace(Emaill)  )
            {
                return "invalid";
            }


            var userNameExist = await context.UserLoginCredentials.FirstOrDefaultAsync(u => u.UserName == UserNamee);
            var userEmailExist = await context.UserLoginCredentials.FirstOrDefaultAsync(u => u.UserEmail == Emaill);


            if (userNameExist != null || userEmailExist != null )
            {
                return "exist";
            }

            var Sher = new UserLoginCredentialData
            {               
                UserName = UserNamee,
                UserHashedPassword = Passwordd,
                UserEmail = Emaill, 
            };       
            
            await context.UserLoginCredentials.AddAsync(Sher);
            await context.SaveChangesAsync();
                    
            return "created";
        }

        public async Task<List<SalesManagementDataResponse>> GetProfileByUserName(string UserNamee)
        {
            var profile = await context.UserLoginCredentials.FirstOrDefaultAsync(p => p.UserName == UserNamee);
            var userId = profile.ID;
            var documents = await context.SalesManagementData
                .Include(document => document.Rows)
                .Where(document => document.UserId == userId)
                .ToListAsync();


            var user = documents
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
                    Id = group.OrderBy(document => document.CreatedAt).First().Id,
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
                return user; 
        
        }
    }
}
