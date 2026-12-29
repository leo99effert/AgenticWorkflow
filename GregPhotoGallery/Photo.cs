using System.ComponentModel.DataAnnotations;

namespace GregPhotoGallery;

// Only photos that are in a folder are saved here. A photo without a row is unsorted.
public class Photo
{
    [Key]
    public required string BlobName { get; set; }

    public int FolderId { get; set; }
}
