using System.ComponentModel.DataAnnotations;

namespace GregPhotoGallery;

public class Folder
{
    public const int NameMaxLength = 50;

    public int Id { get; set; }

    [MaxLength(NameMaxLength)]
    public required string Name { get; set; }
}
