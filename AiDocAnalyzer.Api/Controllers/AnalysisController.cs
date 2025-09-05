using AiDocAnalyzer.Api.Data;
using AiDocAnalyzer.Api.Models;
using Azure;
using Azure.AI.DocumentIntelligence;
using Azure.AI.TextAnalytics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Linq;

namespace AiDocAnalyzer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AnalysisController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly DocumentIntelligenceClient _di;
    private readonly TextAnalyticsClient _ta;

    public AnalysisController(AppDbContext db, IConfiguration cfg)
    {
        _db = db;

        _di = new DocumentIntelligenceClient(
            new Uri(cfg["Azure:DocumentIntelligence:Endpoint"]!),
            new AzureKeyCredential(cfg["Azure:DocumentIntelligence:Key"]!));

        _ta = new TextAnalyticsClient(
            new Uri(cfg["Azure:Language:Endpoint"]!),
            new AzureKeyCredential(cfg["Azure:Language:Key"]!));
    }

    public record AnalyzeRequest(Guid DocumentId);

    [HttpPost("run")]
    public async Task<ActionResult<AnalysisRun>> Run(AnalyzeRequest req)
    {
        var doc = await _db.Documents.FirstOrDefaultAsync(d => d.Id == req.DocumentId);
        if (doc is null) return NotFound();

        var analyzeOperation = await _di.AnalyzeDocumentAsync(
            WaitUntil.Completed,
            modelId: "prebuilt-read",
            uriSource: new Uri(doc.BlobUri));

        var result = analyzeOperation.Value;
        var text = result.Content ?? string.Empty;

        var lang = _ta.DetectLanguage(text).Value.Iso6391Name;
        var sentiment = _ta.AnalyzeSentiment(text, language: lang).Value;
        float sentimentScore = (float)sentiment.ConfidenceScores.Positive;

        var phrases = _ta.ExtractKeyPhrases(text, language: lang).Value;
        var keyPhrasesJson = JsonSerializer.Serialize(phrases);

        var entities = _ta.RecognizeEntities(text, language: lang).Value
            .Select(e => new { e.Text, e.Category, e.ConfidenceScore, e.Offset, e.Length });
        var entitiesJson = JsonSerializer.Serialize(entities);

        var run = new AnalysisRun
        {
            DocumentId = doc.Id,
            ExtractedText = text,
            Language = lang,
            SentimentScore = sentimentScore,
            KeyPhrasesJson = keyPhrasesJson,
            EntitiesJson = entitiesJson,

            //  Updated: Use ModelId (the only model-related metadata available)
            ModelVersion = result.ModelId ?? "unknown"
        };

        _db.AnalysisRuns.Add(run);
        await _db.SaveChangesAsync();

        return Ok(run);
    }

    [HttpGet("by-doc/{documentId:guid}")]
    public async Task<ActionResult<IEnumerable<AnalysisRun>>> ByDocument(Guid documentId)
    {
        var runs = await _db.AnalysisRuns
            .Where(a => a.DocumentId == documentId)
            .OrderByDescending(a => a.AnalyzedAt)
            .ToListAsync();

        return Ok(runs);
    }
}
