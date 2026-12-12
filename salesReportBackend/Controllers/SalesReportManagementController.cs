using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using salesReportBackend.models;
using salesReportBackend.services;
using salesReportBackend.DTOs;
using Microsoft.EntityFrameworkCore;
namespace salesReportBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesReportManagementController(IProductManagementServiceInterface service) : ControllerBase
    {
        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetSalesManagementDataByUserId(int userId)
        {
            var data = await service.GetSalesManagementDataByUserIdAsync(userId);
            return Ok(data);
        }

        [HttpGet("products")]

        public async Task<IActionResult> GetProducts()
        {
            var products = await service.GetProductsAsync();
            return Ok(products);
        }

        [HttpPost("product")]
            
        public async Task<IActionResult> AddNewProduct([FromBody] ProductDataModels newProduct)
        {
            if (newProduct == null || string.IsNullOrWhiteSpace(newProduct.ProductName))
            {
                return BadRequest(new { message = "Product name is required." });
            }

            var products = await service.AddNewProductAsync(newProduct);
            return Ok("Product Created");
        }

        [HttpPost]
        public async Task<IActionResult> CreateSalesManagementData(SalesManagementData data)
        {
            var createdData = await service.CreateSalesManagementDataAsync(data);


            return CreatedAtAction(nameof(GetSalesManagementDataByUserId), new { userId = createdData.UserId }, createdData);
        }

        [HttpPost]
        [Route("login")]
        public async Task<ActionResult<UserLoginCredentialData>> LoginUser([FromBody] LoginRequestDTO loginRequest)
        {
            var UserName = loginRequest.UserName;
            var userPassword = loginRequest.UserHashedPassword;

            var user = await service.UserLoginCredentials(UserName);
            Console.WriteLine(user);
            if (user == null || user.UserHashedPassword != userPassword)
            {
                return Unauthorized(new { message = "Invalid user or Password" });
            }
            var resSendData = await service.GetProfileByUserName(UserName);
            //resSendData.Add(new { userInfo = user);
            //object resData = resSendData.Count > 0 ? resSendData : new { userInfo = user };
            var combinedList = resSendData.Cast<object>().ToList();
            combinedList.Add(new { userInfo = user });
            return Ok(new { message = "Login successfull", data = combinedList });
        }


        [HttpPost("signup")]
        public async Task<IActionResult> UserSignUp(SignUpReqDTO SignUpRquest)
        {
            var username = SignUpRquest.UserName;
            var password = SignUpRquest.UserHashedPassword;
            var email = SignUpRquest.UserEmail;

            var result = await service.AddUserToDb(username, password, email);

            if (result == "exist")
            {
                // return 409
                return Conflict("User Already Exist");
            }
            else if (result == "created")
            {   
                //return CreatedAtAction(nameof(GetSalesManagementDataByUserId), new { user = "newUser " } ,new { messsage = "User Created Successfully" });
                  return Ok("User Created Successfully");
                //  return 201
            }
            return BadRequest("User Not Created");
        }

        [HttpPut("update/{id:guid}")]
        public async Task<IActionResult> UpdateUserData(Guid id, [FromBody] SalesManagementData updatedData)
        {
            var updated = await service.updateSalesManagementDataByIdAsync(id, updatedData);
            if (updated == null)
            {
                return NotFound(new { message = "Record not found" });
            }
            return Ok(updated);
        }

    }
    //public class UserAuthContoller(IProductManagementServiceInterface service) : ControllerBase
    //{
    //    [HttpPost]
    //    // userSignUp 

    //}
}
