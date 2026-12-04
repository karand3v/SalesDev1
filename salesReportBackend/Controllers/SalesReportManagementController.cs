using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using salesReportBackend.models;
using salesReportBackend.services;
using salesReportBackend.DTOs;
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

        [HttpGet]

        public async Task<IActionResult> GetProducts()
        {
            var products = await service.GetProductsAsync();
            return Ok(products);
        }

        [HttpPost("{newProduct}")]

        public async Task<IActionResult> AddNewProduct(string newProduct)
        {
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
        [Route("/login")]
        public async Task<ActionResult> LoginUser([FromBody] LoginRequestDTO loginRequest)
        {
            var UserName = loginRequest.UserName;
            var userPassword = loginRequest.UserHashedPassword;

            var user = await service.UserLoginCredentials(UserName);
            Console.WriteLine(user);
            if (user == null || user.UserHashedPassword != userPassword) 
            {
                return Unauthorized(new { message = "Invalid user or Password" });
            }
            return Ok(new { message = "Login successfull" });
        }


        [HttpPost("/signup")]
        public async Task<IActionResult> UserSignUp(SignUpReqDTO SignUpRquest)
        {
            var username = SignUpRquest.UserName ;
            var password = SignUpRquest.UserHashedPassword;
            var email = SignUpRquest.UserEmail;

            var result = await service.AddUserToDb(username, password, email);

            if (result)
            {
                return Ok("User Created"); 
            }
            return BadRequest("User Not Created");
        }
    }
    //public class UserAuthContoller(IProductManagementServiceInterface service) : ControllerBase
    //{
    //    [HttpPost]
    //    // userSignUp 

    //}
}
