using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebAppCoreDemo.Model;
using WebAppCoreDemo.Repository;

namespace WebAppCoreDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
   // [Authorize]
    public class AuthController : ControllerBase
    {
        ILogger<AuthController> _logger; //logging
        IConfiguration _config;
        AzureAIService _aiservice;
        IUserRepository _userRepository; //repo pattern 
        public AuthController(IConfiguration configuration,IUserRepository userRepository, ILogger<AuthController> logger, AzureAIService aiservice) { 
            _config = configuration;
              _userRepository = userRepository;
            _logger = logger;
            _aiservice = aiservice;
        }

        [HttpGet]
        public IActionResult Get()
        {
            _logger.LogInformation("info");
            return Ok("Hello from AuthController !");
        }

        [HttpPost]
        [Route("/authenticate")]
        [AllowAnonymous]
        public IActionResult Authenticate([FromBody] LoginInfo logininfo)
        {
            if(logininfo.username == "admin" && logininfo.password == "passowrd")
            {
                var accesstoken = generateToken(logininfo.username);
                //retrun accestoken
                var response = new { loginstatus = "success", accesstoken = accesstoken };
                return Ok(response);

            }
            else
            {
                 return Unauthorized(logininfo);
            }
        }


        [HttpGet]
        [Route("/getAllUsers")]        
        //[Authorize]
        public IActionResult getAllUsers()
        {
            HttpClient client = new HttpClient();
            var response = client.GetAsync("https://dummyjson.com/users");
            
            return Ok(response);
        }



        [HttpGet]
        [Route("/getAllDBUsers")]
        //[Authorize]
        public IActionResult getAllDBUsers()
        {
            var task = new List<Task<string>>();
            for (int i = 0; i<=10;i++ )
            {
                Console.WriteLine($"URL {i + 1} length:" + i);
                task.Add(Task.Run(() =>  i.ToString()));
            }
            var results = Task.WhenAll(task);

            var response = _userRepository.GetAllUsers();

            return Ok(response);
        }

        [HttpGet]
        [Route("/getUser")]
        //[Authorize]
        [ServiceFilter(typeof(ValidateRequestFilter))]   // thsi iss IActionFIlter 
        public IActionResult getAllDBUsers(int Id)
        {
            var response = _userRepository.GetAllUsers();

            return Ok(response);
        }

        [HttpGet]
        [Route("/chat")]
        public IActionResult getChat(string  prompt)
        {
            var response = _aiservice.GetAgentResponseAsync(prompt);

            return Ok(response);
        }

        //private string generateToken(string identifier)
        //{  
        //    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config.GetSection("JWTSettings:SECURITYKEY").Value));


        //    JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
        //    var token = handler.CreateToken(new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor()
        //    {
        //        Subject = new ClaimsIdentity(new Claim[]
        //         {
        //             new Claim(ClaimTypes.NameIdentifier, identifier),
        //             new Claim(ClaimTypes.Name, identifier),
        //             new Claim(ClaimTypes.Role,"admin")
        //         }),
        //        Expires = DateTime.Now.AddHours(1),
        //        SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        //    });  

        //    return handler.WriteToken(token); 
        //}

        private string generateToken(string identifier)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config.GetSection("JWTSettings:SECURITYKEY").Value));
           // var creds = new SigningCredentials(key, SecurityAlgorithms.Sha256);


            var claimsList = new[] {
                new Claim(ClaimTypes.NameIdentifier, identifier),
                 new Claim(ClaimTypes.Name, identifier),
                   new Claim(ClaimTypes.Role, "Admin"),
            };            
           
            var token = new JwtSecurityToken(
                issuer: "tenentid",
                audience: "aud-lcientid",
                claims : claimsList,
                expires: DateTime.UtcNow,
                signingCredentials: new SigningCredentials(key,SecurityAlgorithms.Sha256)
            );
           
            return new JwtSecurityTokenHandler().WriteToken(token);
        }


    }
}
