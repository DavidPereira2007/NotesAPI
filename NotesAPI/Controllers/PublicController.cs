using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoteAPI.Data;
using NoteAPI.Models;
using NoteAPI.Services;
using NoteAPI.DTOs;
using System.Security.Claims;

namespace NotesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublicController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PublicController(AppDbContext context) // Isso seria uma injeção de dependência, onde o contexto do banco de dados é fornecido ao controlador
        {
            _context = context;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var userExists =
                await _context.Users
                    .AnyAsync(u => u.Name == dto.Name);

            if (userExists)
            {
                return BadRequest("User already exists.");
            }

            string passwordHash =
                BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                Name = dto.Name,
                PasswordHash = passwordHash,
            };


            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return Ok("User created.");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto, [FromServices] TokenService tokenService)
        {
            var user =
                await _context.Users
                    .FirstOrDefaultAsync(u => u.Name == dto.Name);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                return Unauthorized("Invalid credentials.");
            }
            string token = tokenService.GenerateJwtToken(user);
            return Ok(new { Token = token });
        }

     }
}
