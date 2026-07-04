using BackendAssignment.NotesApi.Dtos;
using BackendAssignment.NotesApi.Models;

namespace BackendAssignment.NotesApi
{
    public class NoteService : INoteService
    {
        private readonly List<Note> _notes = new();
        private int _nextId = 1;

        public IEnumerable<Note> GetAll()
        {
            return _notes;
        }

        public Note? GetById(int id)
        {
            return _notes.FirstOrDefault(x => x.Id == id);
        }

        public Note Create(CreateNoteDto dto)
        {
            var note = new Note
            {
                Id = _nextId++,
                Title = dto.Title,
                Content = dto.Content,
                CreatedAt = DateTime.UtcNow
            };

            _notes.Add(note);

            return note;
        }

        public Note? Update(int id, UpdateNoteDto dto)
        {
            var note = _notes.FirstOrDefault(x => x.Id == id);

            if (note == null)
                return null;

            note.Title = dto.Title;
            note.Content = dto.Content;

            return note;
        }

        public bool Delete(int id)
        {
            var note = _notes.FirstOrDefault(x => x.Id == id);

            if (note == null)
                return false;

            _notes.Remove(note);

            return true;
        }
    }
}
