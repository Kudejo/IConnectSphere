using AutoMapper.Configuration.Annotations;
using ConnectSphere.Dtos.User;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ConnectSphere.Data
{
    public interface IAuthRepository
    {
        Task<ServiceResponse<User>> Register(UserRegisterDto userRegisterDto);
        Task<ServiceResponse<string>> Login(UserLoginDto userLoginDto); 
    }
    public class AuthRepository : IAuthRepository
    {
        private readonly DataContext _context;
        private readonly IConfiguration _configuration;

        public AuthRepository(DataContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration=configuration;
        }

        public async Task<ServiceResponse<string>> Login(UserLoginDto userLoginDto)
        {
            var response = new ServiceResponse<string>();
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == userLoginDto.Username && u.Password == userLoginDto.Password);
            if (user is null) { 
                response.Success = false;
                response.Message = "User Does Not Exist.";
            }
            else
            {
                response.Data = CreateToken(user);
                response.Success = true;
                response.Message = "Login Successful";
            }
            return response;
        }

        public async Task<ServiceResponse<User>> Register(UserRegisterDto userRegisterDto)
        {
            var response = new ServiceResponse<User>();
            if (UserExists(userRegisterDto.Username))
            {
                response.Success = false;
                response.Message = "User already exists.";
            }
            else
            {
                var user = new User
                {
                    Username = userRegisterDto.Username,
                    Password = userRegisterDto.Password, // In a real application, hash the password before saving
                    Role = userRegisterDto.Role
                };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                response.Success = true;
                response.Message = "User Created Successfully";
            }
            return response;
        }


        private bool UserExists(string username)
        {
            var ExistingUser = _context.Users.FirstOrDefault(u => u.Username == username);
            if (ExistingUser is null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        private string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username)
            };
            var appSettingsTokem = _configuration.GetSection("Token").Value;
            if (appSettingsTokem is null)
                throw new Exception("AppSettings Token is null!");

            SymmetricSecurityKey Key = new SymmetricSecurityKey(System.Text.Encoding.UTF8
                .GetBytes(appSettingsTokem));

            SigningCredentials creds = new SigningCredentials(Key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(1),
                SigningCredentials = creds
            };

            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
            SecurityToken token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);

        }

    }
}
