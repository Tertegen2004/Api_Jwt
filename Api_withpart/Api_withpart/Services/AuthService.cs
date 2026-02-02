using Api_withpart.DTO;
using Api_withpart.Helpers;
using Api_withpart.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Api_withpart.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> userManager;
        private readonly JWT jwt;

        public AuthService(UserManager<AppUser> userManager,IOptions<JWT> jwt)
        {
            this.userManager = userManager;
            this.jwt = jwt.Value;
        }
        public async Task<AuthModel> Register(Register_dto userfromreq)
        {
            var existuser = await userManager.FindByEmailAsync(userfromreq.Username);

            if (existuser != null)
            {
                return new AuthModel() { Message = "Username is Token" };
            }
            var user = new AppUser() {

                UserName = userfromreq.Username,
                FirstName = userfromreq.FirstName,
                LastName = userfromreq.LastName,

            };

            var result = await userManager.CreateAsync(user, userfromreq.Password);

            if (result.Succeeded)
            {
                //await CreateToken(user);
                // generate token
                return new AuthModel()
                {
                    Message = "Created",
                    Token = new JwtSecurityTokenHandler().WriteToken(await CreateToken(user)),
                    ExpireOn = DateTime.Now.AddDays(jwt.Duration),
                    Username=user.UserName
                };
            }

            return new AuthModel()
            {
                Message = "Something is Wrong"
            };
        }



        public async Task<JwtSecurityToken> CreateToken(AppUser user)
        {
            var roles = await userManager.GetRolesAsync(user);

            var claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id));
            claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
            claims.Add(new Claim(ClaimTypes.Name, user.UserName));
            foreach (var role in roles)
            {
                 claims.Add(new Claim(ClaimTypes.Role, role));
            }
            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key));
            SigningCredentials signing = new SigningCredentials(key, algorithm: SecurityAlgorithms.HmacSha256);

            JwtSecurityToken securityToken = new(

                issuer: jwt.Issuer,
                audience: jwt.Audience,
                claims: claims,
                expires: DateTime.Now.AddDays(jwt.Duration),
                signingCredentials: signing
            );
            return securityToken;
        }

        public async Task<AuthModel> Login(Login_dto userfromreq)
        {

            var authmodel = new AuthModel();
            var userfromdb = await userManager.FindByNameAsync(userfromreq.Username);
            if (userfromdb == null)
            {
                authmodel.Message = "Username or Password is Invalid";
                return authmodel;
            }
            var validpassword = await userManager.CheckPasswordAsync(userfromdb, userfromreq.Password);

            if (!validpassword)
            {
                authmodel.Message = "Username or Password is Invalid";
                return authmodel;

            }

            //generate token
            authmodel.Message = "Login Successfully";
            authmodel.Username = userfromreq.Username;
            authmodel.ExpireOn = DateTime.Now.AddDays(jwt.Duration);
            authmodel.Token = new JwtSecurityTokenHandler().WriteToken(await CreateToken(userfromdb));

            return authmodel;
        }
    }
}
