using System.ComponentModel.DataAnnotations;

namespace MaxRecept.Application.ViewModels;

public class ImageViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "File name is required.")]
    public string FileName { get; set; } = string.Empty;

    public byte[]? Content { get; set; }

    [Required]
    public DateTime UploadDate { get; set; }

    public int RecipeId { get; set; }
}