using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Specialized;
using Azure.Storage.Sas;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GregPhotoGallery.Pages;

// The page holds a link that expires, so the browser must not reuse a stored copy.
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class IndexModel(BlobContainerClient photos) : PageModel
{
    private static readonly TimeSpan LinkLifetime = TimeSpan.FromMinutes(5);

    [BindProperty(SupportsGet = true)]
    public int Number { get; set; } = 1;

    public int Count { get; private set; }
    public string? PhotoName { get; private set; }
    public Uri? PhotoUrl { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var names = new List<string>();
        await foreach (var blob in photos.GetBlobsAsync(cancellationToken: cancellationToken))
            names.Add(blob.Name);

        Count = names.Count;
        if (Count == 0)
            return;

        Number = Math.Clamp(Number, 1, Count);
        PhotoName = names[Number - 1];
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
