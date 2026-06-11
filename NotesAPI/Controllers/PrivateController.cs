using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NoteAPI.Data;
using NoteAPI.Models;
using NotesAPI.DTOs;
using System.Security.Claims;

namespace NotesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrivateController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PrivateController(AppDbContext context) // Isso seria uma injeção de dependência, onde o contexto do banco de dados é fornecido ao controlador
        {
            _context = context;
        }

        [HttpGet("GetNotes")]

        public async Task<IActionResult> GetNotes()
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized();
            }
            var notes = await _context.Notes
                .Where(n => n.UserId == int.Parse(userId))
                .ToListAsync();
            return Ok(notes);
        }

        [HttpGet("GetNote/{id}")]

        public async Task<IActionResult> GetNoteById(int id)
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized();
            }
            var note = await _context.Notes
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == int.Parse(userId));
            if (note == null)
            {
                return NotFound();
            }
            return Ok(note);
        }

        [HttpPost("Add Note")]

        public async Task<IActionResult> CreateNote(NoteDto dto)
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized();
            }
            Note note = new Note
            {
                Title = dto.Title,
                Content = dto.Content,
                UserId = int.Parse(userId)
            };
            _context.Notes.Add(note);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetNoteById), new { id = note.Id }, note);
        }

        [HttpPut("Modifie Note/{id}")]
        public async Task<IActionResult> UpdateNote(int id, NoteDto dto)
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized();
            }
            var note = await _context.Notes
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == int.Parse(userId));
            if (note == null)
            {
                return NotFound();
            }
            note.Title = dto.Title;
            note.Content = dto.Content;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("Delete Note/{id}")]

        public async Task<IActionResult> DeleteNote(int id)
        {
            var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized();
            }
            var note = await _context.Notes
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == int.Parse(userId));
            if (note == null)
            {
                return NotFound();
            }
            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
