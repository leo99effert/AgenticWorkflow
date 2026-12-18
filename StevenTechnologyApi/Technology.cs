using System.ComponentModel.DataAnnotations;

namespace StevenTechnologyApi;

public class Technology
{
    [Key]
    public required string ShortName { get; set; }
    public required string FullName { get; set; }
    public required string Description { get; set; }
}
