using PatientInformationSystem.Helpers;
using PatientInformationSystem.Models;
using PatientInformationSystem.Repository;
namespace PatientInformationSystem.Services
{
    public class AuthService(IUserRepository userRepository, JwtTokenGenerator jwtTokenGenerator): IAuthService
    {
        public async Task<AuthResponse?> LoginAsync(UserLogin userLogin)
        {
            var user = await userRepository.GetByUsernameAsync(userLogin.Username);
            if(user == null)return null;
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(userLogin.Password, user.PasswordHash);
            if(!isPasswordValid)return null;
            return new AuthResponse
            {
                Token = jwtTokenGenerator.GenerateToken(user),
                Username = user.Username
            };
        }
    }
}
