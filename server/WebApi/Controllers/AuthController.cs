using Application.Dtos;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]  // Označava da je ovo API kontroler
    [Route("api/[controller]")]  // URL: api/auth
    public class AuthController : ControllerBase
    {
        // Dependency Injection - ubacujemo servise preko konstruktora
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        // Konstruktor - prima servise
        public AuthController(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        // POST api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            // 1. Proveri da li email već postoji
            if (await _userRepository.EmailExistsAsync(request.Email))
            {
                return BadRequest(new RegisterResponse
                {
                    Success = false,
                    Message = "Registracija nije uspela",
                    User = null,
                    Errors = new List<string> { "Email već postoji u sistemu" }
                });
            }

            // 2. Proveri da li username već postoji
            if (await _userRepository.UsernameExistsAsync(request.Username))
            {
                return BadRequest(new RegisterResponse
                {
                    Success = false,
                    Message = "Registracija nije uspela",
                    User = null,
                    Errors = new List<string> { "Username je već zauzet" }
                });
            }

            // 3. Hashiraj password
            var passwordHash = _passwordHasher.HashPassword(request.Password);

            // 4. Kreiraj novog korisnika
            var user = new User(
                username: request.Username,
                email: request.Email,
                passwordHash: passwordHash,
                phoneNumber: request.PhoneNumber
            )
            {
                FirstName = request.FirstName,
                LastName = request.LastName
            };

            // 5. Sačuvaj u bazu
            await _userRepository.AddAsync(user);

            // 6. Vrati uspešan odgovor
            return Ok(new RegisterResponse
            {
                Success = true,
                Message = "Korisnik uspešno registrovan",
                User = new UserDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    Username = user.Username,
                    PhoneNumber = user.PhoneNumber,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    CreatedAt = user.CreatedAt
                },
                Errors = null
            });
        }

        // POST api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // 1. Pronađi korisnika (po email-u ili username-u)
            User? user;

            if (request.Email.Contains("@"))
            {
                // Ako sadrži @, traži po email-u
                user = await _userRepository.GetByEmailAsync(request.Email);
            }
            else
            {
                // Inače traži po username-u
                user = await _userRepository.GetByUsernameAsync(request.Email);
            }

            // 2. Proveri da li korisnik postoji
            if (user == null)
            {
                return Unauthorized(new LoginResponse
                {
                    Success = false,
                    Message = "Login nije uspeo",
                    Token = null,
                    User = null,
                    Errors = new List<string> { "Pogrešan email/username ili password" }
                });
            }

            // 3. Proveri da li je password tačan
            bool isPasswordValid = _passwordHasher.VerifyPassword(
                user.PasswordHash,
                request.Password
            );

            if (!isPasswordValid)
            {
                return Unauthorized(new LoginResponse
                {
                    Success = false,
                    Message = "Login nije uspeo",
                    Token = null,
                    User = null,
                    Errors = new List<string> { "Pogrešan email/username ili password" }
                });
            }

            // 4. Generiši JWT token
            var token = _jwtTokenGenerator.GenerateToken(user);

            // 5. Vrati uspešan odgovor
            return Ok(new LoginResponse
            {
                Success = true,
                Message = "Uspešno logovanje",
                Token = token,
                User = new UserDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    Username = user.Username,
                    PhoneNumber = user.PhoneNumber,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    CreatedAt = user.CreatedAt
                },
                Errors = null
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if(user == null)
            {
                return NotFound("User not found");

            }
            return Ok(user);
        }

        [HttpGet("username/{username}")]
        public async Task<IActionResult> GetByUsernameAsync(string username)
        {
            var user = await _userRepository.GetByUsernameAsync(username);
            if (username == null)
            {
                return NotFound("User not found.");
            }

            return Ok(user);
        }

    }
}