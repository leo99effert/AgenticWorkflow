using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GregPhotoGallery.Pages;

// What the Photos and Folders pages share.
// The photo link expires, so the browser must not reuse a stored copy of a page.
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public abstract class GalleryPageModel : PageModel
{
    // The place on the Photos page. The Folders page passes it along, so that going back returns there.
    // A FolderId of null is Unsorted.
    [BindProperty(SupportsGet = true), ViewData]
    public int? FolderId { get; set; }
    [BindProperty(SupportsGet = true), ViewData]
    public int Number { get; set; } = 1;

    // What was just done. TempData keeps it until the next page is shown.
    [TempData]
    public string? Status { get; set; }

    // When a name is refused, its dialog opens again with the name and the reason.
    [ViewData]
    public string? OpenDialog { get; private set; }
    public string? RefusedName { get; private set; }
    public string? RefusedBecause { get; private set; }

    protected PageResult Refuse(string dialog, string name, string reason)
    {
        (OpenDialog, RefusedName, RefusedBecause) = (dialog, name, reason);
        return Page();
    }
}
