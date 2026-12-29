using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Specialized;
using Azure.Storage.Sas;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GregPhotoGallery.Pages;

// The page holds a link that expires, so the browser must not reuse a stored copy.
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class IndexModel(BlobContainerClient photos, GregDbContext db) : PageModel
{
    // Unsorted is not in the database, so it has no id.
    public record FolderItem(int? Id, string Name, int Count);

    private const string Unsorted = "Unsorted";
    private static readonly TimeSpan LinkLifetime = TimeSpan.FromMinutes(5);

    // The folder being looked in. Null is Unsorted.
    [BindProperty(SupportsGet = true)]
    public int? FolderId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int Number { get; set; } = 1;

    // What the Undo button needs. TempData keeps it until the next page is shown.
    [TempData]
    public string? MovedPhoto { get; set; }
    [TempData]
    public string? MovedTo { get; set; }
    [TempData]
    public int MovedNumber { get; set; }

    public List<FolderItem> Folders { get; } = [];
    public FolderItem CurrentFolder { get; private set; } = null!;
    public string? PhotoName { get; private set; }
    public Uri? PhotoUrl { get; private set; }
    public string? NewFolderName { get; private set; }
    public string? NewFolderError { get; private set; }

    public Task OnGetAsync(CancellationToken cancellationToken) => LoadAsync(cancellationToken);

    public async Task<IActionResult> OnPostMoveAsync(string photo, int? to, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var folderName = to is null
            ? Unsorted
            : await db.Folders.Where(f => f.Id == to).Select(f => f.Name).SingleOrDefaultAsync(cancellationToken);
        if (folderName is null)
            return NotFound();

        await MoveAsync(photo, to, cancellationToken);

        MovedPhoto = photo;
        MovedTo = folderName;
        MovedNumber = Number;

        // The photo has left this folder, so the same number is now the next photo.
        return RedirectToCurrent();
    }

    public async Task<IActionResult> OnPostUndoAsync(string photo, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        await MoveAsync(photo, FolderId, cancellationToken);
        return RedirectToCurrent();
    }

    public async Task<IActionResult> OnPostCreateFolderAsync(string? name, CancellationToken cancellationToken)
    {
        name = name?.Trim() ?? "";

        if (name.Length is 0 or > Folder.NameMaxLength)
            NewFolderError = $"The name must be 1 to {Folder.NameMaxLength} characters.";
        else if (name.Equals(Unsorted, StringComparison.OrdinalIgnoreCase)
            || await db.Folders.AnyAsync(f => f.Name == name, cancellationToken))
            NewFolderError = "There is already a folder with that name.";

        if (NewFolderError is not null)
        {
            NewFolderName = name;
            await LoadAsync(cancellationToken);
            return Page();
        }

        db.Folders.Add(new Folder { Name = name });
        await db.SaveChangesAsync(cancellationToken);
        return RedirectToCurrent();
    }

    private RedirectToPageResult RedirectToCurrent() =>
        RedirectToPage(new { folderId = FolderId, number = Number });

    private async Task MoveAsync(string blobName, int? folderId, CancellationToken cancellationToken)
    {
        var photo = await db.Photos.FindAsync([blobName], cancellationToken);

        if (folderId is null)
        {
            if (photo is not null)
                db.Photos.Remove(photo);
        }
        else if (photo is null)
            db.Photos.Add(new Photo { BlobName = blobName, FolderId = folderId.Value });
        else
            photo.FolderId = folderId.Value;

        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task LoadAsync(CancellationToken cancellationToken)
    {
        // Tracking would mix up photos whose names differ only in upper and lower case.
        var folderIds = await db.Photos.AsNoTracking()
            .ToDictionaryAsync(p => p.BlobName, p => p.FolderId, cancellationToken);
        var folders = await db.Folders.OrderBy(f => f.Id).ToListAsync(cancellationToken);

        var names = new List<string>();
        await foreach (var blob in photos.GetBlobsAsync(cancellationToken: cancellationToken))
            names.Add(blob.Name);

        var namesByFolder = names.ToLookup(name => folderIds.TryGetValue(name, out var id) ? id : (int?)null);

        Folders.Add(new FolderItem(null, Unsorted, namesByFolder[null].Count()));
        Folders.AddRange(folders.Select(f => new FolderItem(f.Id, f.Name, namesByFolder[f.Id].Count())));

        CurrentFolder = Folders.Find(f => f.Id == FolderId) ?? Folders[0];
        FolderId = CurrentFolder.Id;

        // Past the last photo comes the first one again.
        if (Number < 1 || Number > CurrentFolder.Count)
            Number = 1;

        PhotoName = namesByFolder[FolderId].ElementAtOrDefault(Number - 1);
        if (PhotoName is not null)
            PhotoUrl = await CreateLinkAsync(PhotoName, cancellationToken);
    }

    private async Task<Uri> CreateLinkAsync(string name, CancellationToken cancellationToken)
    {
        var expiresOn = DateTimeOffset.UtcNow.Add(LinkLifetime);
        var key = await photos.GetParentBlobServiceClient()
            .GetUserDelegationKeyAsync(null, expiresOn, cancellationToken);

        var sas = new BlobSasBuilder(BlobSasPermissions.Read, expiresOn) { Protocol = SasProtocol.Https };
        return photos.GetBlobClient(name).GenerateUserDelegationSasUri(sas, key.Value);
    }
}
