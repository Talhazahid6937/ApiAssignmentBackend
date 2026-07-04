using System.ComponentModel.DataAnnotations;

namespace BackendAssignment.NotesApi.Dtos
{
    public class CreateNoteDto
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;
    }
}
