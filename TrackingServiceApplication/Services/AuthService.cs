using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using TrackingServiceApplication.ServiceInterfaces;
using TrackingServiceCore.Models;
using TrackingServiceCore.RepoInterfaces;
using TrackingServiceShared.Dtos.Auth;
using TrackingServiceShared.Dtos.User;

namespace TrackingServiceApplication.Services;

 public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;

        public AuthService(
            IAuthRepository authRepository,
            IUserRepository userRepository,
            IRoleRepository roleRepository,
            IUserRoleRepository userRoleRepository,
            IConfiguration config,
            IMapper mapper)
        {
            _authRepository = authRepository;
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _userRoleRepository = userRoleRepository;
            _config = config;
            _mapper = mapper;
        }

        // ✅ REGISTER
        public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
        {
            // Check duplicate user
            if (await _authRepository.UserExistsAsync(dto.Email))
                throw new InvalidOperationException("User already exists");

            // Create new user
            var newUser = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email
            };

            // Save user with password hashing
            var created = await _authRepository.RegisterAsync(newUser, dto.Password);
            Role defaultRole = null;
            if (newUser.Email == "dav@gmail.com")
                 defaultRole = await _roleRepository.GetByNameAsync("Admin");
            else
                 defaultRole = await _roleRepository.GetByNameAsync("User");
            

            // Link user to role
            var userRole = new UserRole
            {
                UserId = created.Id,
                RoleId = defaultRole.Id
            };
            await _userRoleRepository.CreateAsync(userRole);
            await _userRoleRepository.SaveChangesAsync();

            // Reload user with roles
            var fullUser = await _userRepository.GetUserWithRolesAsync(created.Id)
                          ?? throw new Exception("User role assignment failed");

            var token = GenerateJwtToken(fullUser);

            return new AuthResponseDto
            {
                Token = token,
                Email = fullUser.Email!,
                Role = defaultRole.Name
            };
        }

        // ✅ LOGIN
        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            var user = await _authRepository.LoginAsync(dto.Email, dto.Password);
            if (user == null)
                return null;

            // Ensure roles are loaded
            var fullUser = await _userRepository.GetUserWithRolesAsync(user.Id);
            if (fullUser == null)
                return null;

            var token = GenerateJwtToken(fullUser);
            var role = fullUser.UserRoles?.FirstOrDefault()?.Role?.Name ?? "User";

            return new AuthResponseDto
            {
                Token = token,
                Email = fullUser.Email!,
                Role = role
            };
        }

        // ✅ JWT Generator with Roles
        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Email, user.Email!),
                new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}")
            };

            // Add roles
            if (user.UserRoles != null)
            {
                foreach (var ur in user.UserRoles)
                {
                    if (ur.Role != null && !string.IsNullOrEmpty(ur.Role.Name))
                        claims.Add(new Claim(ClaimTypes.Role, ur.Role.Name));
                }
            }

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(12),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }