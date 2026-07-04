using BackendAssignment.NotesApi;
using BackendAssignment.NotesApi.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BackendAssignment.Controllers
{
    [ApiController]
    [Route("notes")]
    public class NotesController : ControllerBase
    {
        private readonly INoteService _noteService;

        public NotesController(INoteService noteService)
        {
            _noteService = noteService;
        }

        [HttpPost]
        public IActionResult Create(CreateNoteDto dto)
        {
            var note = _noteService.Create(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = note.Id },
                note);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var notes = _noteService.GetAll();

            return Ok(notes);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var note = _noteService.GetById(id);

            if (note == null)
                return NotFound(new
                {
                    Message = $"Note with Id {id} not found."
                });

            return Ok(note);
        }

        
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, UpdateNoteDto dto)
        {
            var note = _noteService.Update(id, dto);

            if (note == null)
                return NotFound(new
                {
                    Message = $"Note with Id {id} not found."
                });

            return Ok(note);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var deleted = _noteService.Delete(id);

            if (!deleted)
                return NotFound(new
                {
                    Message = $"Note with Id {id} not found."
                });

            return NoContent();
        }
    }
}
