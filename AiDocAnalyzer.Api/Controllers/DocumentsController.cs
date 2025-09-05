using AiDocAnalyzer.Api.Data;
using AiDocAnalyzer.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace AiDocAnalyzer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DocumentsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly BlobContainerClient _container;

    public DocumentsController(AppDbContext db, IConfiguration cfg)
    {
        _db = db;
        var conn = cfg["Azure:Storage:ConnectionString"];
        var containerName = cfg["Azure:Storage:Container"];
        _container = new BlobContainerClient(conn, containerName);
        _container.CreateIfNotExists(PublicAccessType.None);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Document>>> GetMyDocs()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                                User.FindFirstValue(ClaimTypes.Name) ?? // fallback
                                Guid.Empty.ToString());

        var docs = await _db.Documents
            .Where(d => d.OwnerId == userId && !d.IsDeleted)
            .OrderByDescending(d => d.UploadedAt)
            .ToListAsync();
        return Ok(docs);
    }

    [HttpPost("upload")]
    [RequestSizeLimit(50_000_000)]
    public async Task<ActionResult<Document>> Upload(IFormFile file)
    {
        if (file is null || file.Length == 0) return BadRequest("No file");

        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
                          ?? User.FindFirstValue(ClaimTypes.Name);
        var ownerId = Guid.Parse(userIdClaim!);

        var blobName = $"{ownerId}/{Guid.NewGuid()}_{file.FileName}";
        var blob = _container.GetBlobClient(blobName);

        await using var stream = file.OpenReadStream();
        await blob.UploadAsync(stream, new BlobUploadOptions
        {
            HttpHeaders = new BlobHttpHeaders { ContentType = file.ContentType }
        });

        var doc = new Document
        {
            FileName = file.FileName,
            ContentType = file.ContentType,
            SizeBytes = file.Length,
            BlobUri = blob.Uri.ToString(),
            OwnerId = ownerId
        };

        _db.Documents.Add(doc);
        await _db.SaveChangesAsync();
        return Ok(doc);
    }
}
