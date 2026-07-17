using Microsoft.EntityFrameworkCore;
using Test.Data;
using Test.Models;
using Microsoft.AspNetCore.Mvc;
using Test.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

namespace Test.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly FakeUserService _userService;

        public AccountController(FakeUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel loginModel)
        {
            // Kiểm tra thông tin đăng nhập
            var user  = _userService.Login(loginModel.Username, loginModel.Password);

            // Nếu thông tin đăng nhập không hợp lệ, trả về Unauthorized
            if (user == null)
            {
                return Unauthorized("Tên đăng nhập hoặc mật khẩu không đúng.");
            }

            // Tạo danh sách các claim cho người dùng
            var claims = new List<System.Security.Claims.Claim>
            {
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Name, user.Username),
                new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.Role, user.Role)
            };

            // Tạo ClaimsIdentity và ClaimsPrincipal
            var claimsIdentity = new System.Security.Claims.ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
                );
            // Tạo ClaimsPrincipal từ ClaimsIdentity
            var principal = new System.Security.Claims.ClaimsPrincipal(claimsIdentity);

            // Thực hiện đăng nhập bằng cách sử dụng cookie authentication
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return Ok("Đăng nhập thành công.");
        }

        // Phương thức đăng xuất
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Ok("Đăng xuất thành công.");
        }

        // Phương thức xử lý khi người dùng không có quyền truy cập
        [HttpGet("access-denied")]
        public IActionResult AccessDenied()
        {
            return Unauthorized("Truy cập bị từ chối.");
        }
    }
}