using System.ComponentModel.DataAnnotations;

namespace LibraryApi.DTOs;

public class BorrowDto
{
    [Required, StringLength(120)]
    public string Borrower { get; set; } = string.Empty;

    [Range(1, 90)]
    public int Days { get; set; } = 14;
}
