using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs.Specialized;
using Azure.Storage.Sas;
using Microsoft.EntityFrameworkCore;

namespace GregPhotoGallery;

// The photos are files in stgreg. The database only knows which folder a photo is in.
public class Gallery(BlobContainerClient photos, GregDbContext db)
{
    // Unsorted is not in the database, so it has no id. Photos holds the full blob names.
    public record FolderContent(int? Id, string Name, List<string> Photos);

    public const string Unsorted = "Unsorted";
    private static readonly TimeSpan LinkLifetime = TimeSpan.FromMinutes(5);

    // A blob name can hold a path, like "2024/IMG_0001.jpg". The photo's name is the last part.
    public static string PhotoName(string blobName) => blobName[(blobName.LastIndexOf('/') + 1)..];

    public async Task<List<FolderContent>> GetFoldersAsync(CancellationToken cancellationToken)
    {
        // Tracking would mix up photos whose names differ only in upper and lower case.
        var folderIds = await db.Photos.AsNoTracking()
            .ToDictionaryAsync(p => p.BlobName, p => p.FolderId, cancellationToken);
        var folders = await db.Folders.AsNoTracking().OrderBy(f => f.Id).ToListAsync(cancellationToken);

        var names = new List<string>();
        await foreach (var blob in photos.GetBlobsAsync(cancellationToken: cancellationToken))
            names.Add(blob.Name);

        var namesByFolder = names.ToLookup(name => folderIds.TryGetValue(name, out var id) ? id : (int?)null);

        return
        [
            new FolderContent(null, Unsorted, [.. namesByFolder[null]]),
            .. folders.Select(f => new FolderContent(f.Id, f.Name, [.. namesByFolder[f.Id]]))
        ];
    }

    public async Task<Uri> CreateLinkAsync(string blobName, CancellationToken cancellationToken)
    {
        var expiresOn = DateTimeOffset.UtcNow.Add(LinkLifetime);
        var key = await photos.GetParentBlobServiceClient()
            .GetUserDelegationKeyAsync(null, expiresOn, cancellationToken);

        var sas = new BlobSasBuilder(BlobSasPermissions.Read, expiresOn) { Protocol = SasProtocol.Https };
        return photos.GetBlobClient(blobName).GenerateUserDelegationSasUri(sas, key.Value);
    }

    public async Task MovePhotoAsync(string blobName, int? folderId, CancellationToken cancellationToken)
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

    // Files in stgreg can't be renamed, only copied. There is no cancellation token because
    // closing the page halfway must not leave two copies of the photo.
    public async Task RenamePhotoAsync(string blobName, string newBlobName)
    {
        var original = photos.GetBlobClient(blobName);
        var copy = photos.GetBlobClient(newBlobName);

        var copying = await copy.StartCopyFromUriAsync(
            await CreateLinkAsync(blobName, CancellationToken.None),
            new BlobCopyFromUriOptions
            {
                // Never overwrite another photo.
                DestinationConditions = new BlobRequestConditions { IfNoneMatch = ETag.All }
            });
        await copying.WaitForCompletionAsync();

        // The original is about to be deleted, so make sure the copy really is complete.
        BlobProperties copied = await copy.GetPropertiesAsync();
        if (copied.BlobCopyStatus != CopyStatus.Success)
            throw new InvalidOperationException($"Copying {blobName} to {newBlobName} ended as {copied.BlobCopyStatus}.");

        // The new name can have a leftover row, if a photo with that name was deleted outside Greg.
        await db.Photos.Where(p => p.BlobName == newBlobName).ExecuteDeleteAsync();
        await db.Photos.Where(p => p.BlobName == blobName)
            .ExecuteUpdateAsync(set => set.SetProperty(p => p.BlobName, newBlobName));

        await original.DeleteAsync();
    }

    public async Task RemovePhotoAsync(string blobName)
    {
        await photos.GetBlobClient(blobName).DeleteIfExistsAsync();
        await db.Photos.Where(p => p.BlobName == blobName).ExecuteDeleteAsync();
    }
}
