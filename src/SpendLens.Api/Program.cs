using Azure.Storage.Blobs;
using Azure.Storage.Sas;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();
builder.AddAzureBlobServiceClient("blobs");

var app = builder.Build();
app.MapDefaultEndpoints();

var greeting = app.Configuration["Greeting"] ?? "no Greeting setting found";

app.MapGet("/", () => greeting);
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.MapGet("/expenses", () => Results.Ok(new[]
{
    new { id = 1, merchant = "Sample Cafe", amount = 250.00m, category = "Food" }
}));

const string ReceiptsContainer = "receipts";
string[] allowedExtensions = [".jpg", ".jpeg", ".png", ".pdf"];

// Step 1 of an upload: the client asks for a short-lived write-only URL, then PUTs the file straight to Blob Storage.
app.MapPost("/receipts/upload-url", async (UploadUrlRequest req, BlobServiceClient blobs) =>
{
    var ext = Path.GetExtension(req.FileName ?? "").ToLowerInvariant();
    if (!allowedExtensions.Contains(ext))
        return Results.BadRequest(new { error = $"Allowed file types: {string.Join(", ", allowedExtensions)}" });

    var container = blobs.GetBlobContainerClient(ReceiptsContainer);
    await container.CreateIfNotExistsAsync();

    var blobName = $"{Guid.NewGuid():N}{ext}";
    var expires = DateTimeOffset.UtcNow.AddMinutes(10);
    var uploadUrl = container.GetBlobClient(blobName)
        .GenerateSasUri(BlobSasPermissions.Create | BlobSasPermissions.Write, expires);

    return Results.Ok(new { blobName, uploadUrl, expiresAt = expires });
});

// Step 2 (later): a read-only URL so the web app can show the receipt.
app.MapGet("/receipts/{blobName}/download-url", (string blobName, BlobServiceClient blobs) =>
{
    var expires = DateTimeOffset.UtcNow.AddMinutes(5);
    var url = blobs.GetBlobContainerClient(ReceiptsContainer).GetBlobClient(blobName)
        .GenerateSasUri(BlobSasPermissions.Read, expires);
    return Results.Ok(new { downloadUrl = url, expiresAt = expires });
});

app.Run();

record UploadUrlRequest(string? FileName);
