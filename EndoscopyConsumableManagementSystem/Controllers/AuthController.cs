using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EndoscopyConsumableManagementSystem.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ILogger<AuthController> _logger;
        
        // 模拟用户数据
        private static readonly Dictionary<string, UserInfo> Users = new Dictionary<string, UserInfo>
        {
            { "admin", new UserInfo { Username = "admin", Password = "123456", Name = "系统管理员", Role = "admin" } },
            { "user", new UserInfo { Username = "user", Password = "123456", Name = "普通用户", Role = "user" } }
        };

        public AuthController(ILogger<AuthController> logger)
        {
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            _logger.LogInformation("接收到登录请求");
            _logger.LogInformation($"请求参数: username={request?.username}, password={request?.password}");
            
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState验证失败");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    _logger.LogWarning($"验证错误: {error.ErrorMessage}");
                }
                return Ok(new { code = 400, message = "请求参数错误" });
            }

            if (Users.TryGetValue(request.username, out var user) && user.Password == request.password)
            {
                // 模拟生成token
                var token = $"token-{user.Username}-{System.DateTime.Now.Ticks}";
                _logger.LogInformation($"登录成功: username={request.username}");
                
                return Ok(new {
                    code = 200,
                    message = "登录成功",
                    data = new {
                        token = token,
                        user = new {
                            username = user.Username,
                            name = user.Name,
                            role = user.Role
                        }
                    }
                });
            }

            _logger.LogWarning($"登录失败: username={request.username}");
            return Ok(new { code = 401, message = "账号或密码错误" });
        }

        public class LoginRequest
        {
            public string username { get; set; }
            public string password { get; set; }
        }

        public class UserInfo
        {
            public string Username { get; set; }
            public string Password { get; set; }
            public string Name { get; set; }
            public string Role { get; set; }
        }
    }
}