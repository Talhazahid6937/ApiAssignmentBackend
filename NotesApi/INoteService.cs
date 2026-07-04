using BackendAssignment.NotesApi.Dtos;
using BackendAssignment.NotesApi.Models;

namespace BackendAssignment.NotesApi
{
    public interface INoteService
    {
        IEnumerable<Note> GetAll();

        Note? GetById(int id);

        Note Create(CreateNoteDto dto);

        Note? Update(int id, UpdateNoteDto dto);

        bool Delete(int id);
    }
}
