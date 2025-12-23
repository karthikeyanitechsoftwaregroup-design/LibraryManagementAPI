using System.ComponentModel.DataAnnotations;

namespace LibraryManagementAPI.Model
{
    public class BookModel
    {
        public int BookUid { get; set; }

        [Required, MaxLength(255)]
        public string Title { get; set; }

        [Required, MaxLength(255)]
        public string Author { get; set; }

        [Required, StringLength(13, MinimumLength = 10)]
        public string ISBN { get; set; }

        [Range(1500, 2025)]
        public int? PublishedYear { get; set; }

        [Required, Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        [Required, Range(0, int.MaxValue)]
        public int AvailableCopies { get; set; }

        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; } 
    }

    public class ApiResponse<T>
    {
        public T? Data { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool Success { get; set; }
    }
}
