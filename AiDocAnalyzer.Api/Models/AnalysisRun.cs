using System;
namespace AiDocAnalyzer.Api.Models;

public class AnalysisRun
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DocumentId { get; set; }
    public Document Document { get; set; } = default!;
    public string? Language { get; set; }
    public string? ModelVersion { get; set; }
    public string ExtractedText { get; set; } = "";
    public float? SentimentScore { get; set; }
    public string? KeyPhrasesJson { get; set; }
    public string? EntitiesJson { get; set; }
    public DateTime AnalyzedAt { get; set; } = DateTime.UtcNow;
}
