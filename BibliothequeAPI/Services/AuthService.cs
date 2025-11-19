using BCrypt.Net;
using BibliothequeAPI.Models;
using BibliothequeAPI.Repositories;

namespace BibliothequeAPI.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<User?> GetUserByIdAsync(string id);
}

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(IUserRepository userRepository, IJwtTokenService jwtTokenService)
    {
        _userRepository = userRepository;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        try
        {
            // Vérifier si l'utilisateur existe déjà
            var existingUser = await _userRepository.GetByUsernameAsync(request.Username);
            if (existingUser != null)
                return new AuthResponse { Success = false, Message = "L'utilisateur existe déjà" };

            var existingEmail = await _userRepository.GetByEmailAsync(request.Email);
            if (existingEmail != null)
                return new AuthResponse { Success = false, Message = "Cet email est déjà utilisé" };

            // Créer un nouvel utilisateur
            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                FullName = request.FullName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                IsActive = true,
                Role = "user"
            };

            var userId = await _userRepository.CreateAsync(user);
            user.Id = userId;

            // Générer le token
            var token = _jwtTokenService.GenerateToken(user);

            return new AuthResponse
            {
                Success = true,
                Message = "Inscription réussie",
                Token = token,
                User = user
            };
        }
        catch (Exception ex)
        {
            return new AuthResponse { Success = false, Message = $"Erreur: {ex.Message}" };
        }
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        try
        {
            var user = await _userRepository.GetByUsernameAsync(request.Username);
            if (user == null)
                return new AuthResponse { Success = false, Message = "Utilisateur ou mot de passe incorrect" };

            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return new AuthResponse { Success = false, Message = "Utilisateur ou mot de passe incorrect" };

            if (!user.IsActive)
                return new AuthResponse { Success = false, Message = "Le compte est désactivé" };

            var token = _jwtTokenService.GenerateToken(user);

            return new AuthResponse
            {
                Success = true,
                Message = "Connexion réussie",
                Token = token,
                User = user
            };
        }
        catch (Exception ex)
        {
            return new AuthResponse { Success = false, Message = $"Erreur: {ex.Message}" };
        }
    }

    public async Task<User?> GetUserByIdAsync(string id)
    {
        return await _userRepository.GetByIdAsync(id);
    }
}
