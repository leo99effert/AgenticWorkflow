using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GregPhotoGallery.Pages;

public class FoldersModel(Gallery gallery, GregDbContext db) : GalleryPageModel
{
    public const string NewDialog = "new";
    public static string RenameDialog(int? id) => $"rename-{id}";

    public List<Gallery.FolderContent> Folders { get; private set; } = [];

    public Task OnGetAsync(CancellationToken cancellationToken) => LoadAsync(cancellationToken);

    public async Task<IActionResult> OnPostCreateAsync(string? name, CancellationToken cancellationToken)
    {
        name = name?.Trim() ?? "";

        if (await FindProblemAsync(name, null, cancellationToken) is { } problem)
        {
            await LoadAsync(cancellationToken);
            return Refuse(NewDialog, name, problem);
        }

        db.Folders.Add(new Folder { Name = name });
        await db.SaveChangesAsync(cancellationToken);

        Status = $"{name} created";
        return RedirectToFolders();
    }

    public async Task<IActionResult> OnPostRenameAsync(int id, string? name, CancellationToken cancellationToken)
    {
        var folder = await db.Folders.FindAsync([id], cancellationToken);
        if (folder is null)
            return NotFound();

        name = name?.Trim() ?? "";

        if (await FindProblemAsync(name, id, cancellationToken) is { } problem)
        {
            await LoadAsync(cancellationToken);
            return Refuse(RenameDialog(id), name, problem);
        }

        folder.Name = name;
        await db.SaveChangesAsync(cancellationToken);
        return RedirectToFolders();
    }

    public async Task<IActionResult> OnPostRemoveAsync(int id, CancellationToken cancellationToken)
    {
        var folder = await db.Folders.FindAsync([id], cancellationToken);
        if (folder is null)
            return NotFound();

        // The database also deletes the folder's Photo rows, which makes those photos unsorted.
        db.Folders.Remove(folder);
        await db.SaveChangesAsync(cancellationToken);

        Status = $"{folder.Name} removed";
        return RedirectToFolders();
    }

    // Says what is wrong with a folder's name, or null if it can be used.
    private async Task<string?> FindProblemAsync(string name, int? id, CancellationToken cancellationToken)
    {
        if (name.Length is 0 or > Folder.NameMaxLength)
            return $"The name must be 1 to {Folder.NameMaxLength} characters.";

        if (name.Equals(Gallery.Unsorted, StringComparison.OrdinalIgnoreCase)
            || await db.Folders.AnyAsync(f => f.Name == name && f.Id != id, cancellationToken))
            return "There is already a folder with that name.";

        return null;
    }

    private RedirectToPageResult RedirectToFolders() =>
        RedirectToPage(new { folderId = FolderId, number = Number });

    private async Task LoadAsync(CancellationToken cancellationToken) =>
        Folders = await gallery.GetFoldersAsync(cancellationToken);
}
