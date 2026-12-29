using Microsoft.AspNetCore.Mvc;

namespace GregPhotoGallery.Pages;

public class IndexModel(Gallery gallery) : GalleryPageModel
{
    public const int NameMaxLength = 200;
    public const string RenameDialog = "rename";

    // What the Undo button needs after a move.
    [TempData]
    public string? MovedPhoto { get; set; }
    [TempData]
    public int MovedNumber { get; set; }

    public List<Gallery.FolderContent> Folders { get; private set; } = [];
    public Gallery.FolderContent CurrentFolder { get; private set; } = null!;
    public string? Photo { get; private set; }
    public Uri? PhotoUrl { get; private set; }

    public Task OnGetAsync(CancellationToken cancellationToken) => LoadAsync(cancellationToken);

    public async Task<IActionResult> OnPostMoveAsync(string photo, int? to, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        await LoadAsync(cancellationToken);
        var folder = Folders.Find(f => f.Id == to);
        if (folder is null || !Exists(photo))
            return NotFound();

        await gallery.MovePhotoAsync(photo, to, cancellationToken);

        Status = $"Moved to {folder.Name}";
        MovedPhoto = photo;
        MovedNumber = Number;

        // The photo has left this folder, so the same number is now the next photo.
        return RedirectToPhoto(Number);
    }

    public async Task<IActionResult> OnPostUndoAsync(string photo, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        await gallery.MovePhotoAsync(photo, FolderId, cancellationToken);
        return RedirectToPhoto(Number);
    }

    public async Task<IActionResult> OnPostRenameAsync(string photo, string? name, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        await LoadAsync(cancellationToken);
        if (!Exists(photo))
            return NotFound();

        name = name?.Trim() ?? "";
        var oldName = Gallery.PhotoName(photo);
        var newName = name + Path.GetExtension(oldName);
        var newPhoto = photo[..^oldName.Length] + newName;

        if (name.Length is 0 or > NameMaxLength)
            return Refuse(RenameDialog, name, $"The name must be 1 to {NameMaxLength} characters.");
        if (name.Any(c => c is '/' or '\\' || char.IsControl(c)) || newName.EndsWith('.'))
            return Refuse(RenameDialog, name, "The name can't contain / or \\, or end with a dot.");
        if (Folders.SelectMany(f => f.Photos).Any(p => p != photo
            && Gallery.PhotoName(p).Equals(newName, StringComparison.OrdinalIgnoreCase)))
            return Refuse(RenameDialog, name, "There is already a photo with that name.");

        if (newPhoto != photo)
        {
            await gallery.RenamePhotoAsync(photo, newPhoto);

            // Photos are in name order, so a new name can mean a new place.
            await LoadAsync(cancellationToken);
        }

        return RedirectToPhoto(CurrentFolder.Photos.IndexOf(newPhoto) + 1);
    }

    public async Task<IActionResult> OnPostRemoveAsync(string photo, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        await LoadAsync(cancellationToken);
        if (!Exists(photo))
            return NotFound();

        await gallery.RemovePhotoAsync(photo);

        Status = "Photo removed";
        return RedirectToPhoto(Number);
    }

    private bool Exists(string photo) => Folders.Any(f => f.Photos.Contains(photo));

    private RedirectToPageResult RedirectToPhoto(int number) =>
        RedirectToPage(new { folderId = FolderId, number });

    private async Task LoadAsync(CancellationToken cancellationToken)
    {
        Folders = await gallery.GetFoldersAsync(cancellationToken);
        CurrentFolder = Folders.Find(f => f.Id == FolderId) ?? Folders[0];
        FolderId = CurrentFolder.Id;

        // Past the last photo comes the first one again.
        if (Number < 1 || Number > CurrentFolder.Photos.Count)
            Number = 1;

        Photo = CurrentFolder.Photos.ElementAtOrDefault(Number - 1);
        if (Photo is not null)
            PhotoUrl = await gallery.CreateLinkAsync(Photo, cancellationToken);
    }
}
