using System.Collections.Generic;

namespace RailwayWebBuilderCore._SiteData;

/// <summary>
/// One video from the "Loco Reviews" YouTube playlist, in playlist order.
/// https://www.youtube.com/playlist?list=PLNf9gBDTdAH3IW8Y7GCf_xRjsH_GZXwGw
/// </summary>
public class LocoReview
{
    public const string PlaylistId = "PLNf9gBDTdAH3IW8Y7GCf_xRjsH_GZXwGw";

    public const string Locomotive = "Locomotive";
    public const string Wagon = "Wagon";

    public static readonly IReadOnlyList<LocoReview> All = new List<LocoReview>
    {
        new()
        {
            VideoId = "D-5SpCvPoW8",
            Title = "MR 483 Class 4-4-0 Review | A Closer Look at This Model Railway Locomotive",
            Category = Locomotive,
            Duration = "19:02",
            Tags = new List<string> { "Steam", "Midland Railway" },
        },
        new()
        {
            VideoId = "-EDi27CQMJU",
            Title = "£60 vs £90: Hornby Railroad vs Bachmann Class 08 Review | Which is Best? R30430 vs 32-107",
            Category = Locomotive,
            Duration = "12:06",
            Tags = new List<string> { "Diesel", "Hornby", "Bachmann", "Comparison" },
        },
        new()
        {
            VideoId = "birerVHgRDY",
            Title = "Accurascale GWR Manor Class Locomotive Model – Review!",
            Category = Locomotive,
            Duration = "13:54",
            Tags = new List<string> { "Steam", "Accurascale", "GWR" },
        },
        new()
        {
            VideoId = "YFg9OYFQHmI",
            Title = "Heljan | 35-Ton Esso Silver/Red Tank Wagons Review | Detailed Look & Running Test!",
            Category = Wagon,
            Duration = "11:01",
            Tags = new List<string> { "Heljan", "Tank Wagon" },
        },
        new()
        {
            VideoId = "7lBPf9IiO3g",
            Title = "Accurascale | BR 16T Mineral Wagon - ICI Mond division - REVIEW",
            Category = Wagon,
            Duration = "12:45",
            Tags = new List<string> { "Accurascale", "Mineral Wagon" },
        },
        new()
        {
            VideoId = "WPFsLknlG8M",
            Title = "Accurascale Class 31 Review & Comparison with Bachmann & Hornby | Which One is Best?",
            Category = Locomotive,
            Duration = "21:31",
            Tags = new List<string> { "Diesel", "Accurascale", "Bachmann", "Hornby", "Comparison" },
        },
        new()
        {
            VideoId = "pURavmMbFmA",
            Title = "BR Class 07 Review – Heljan's Shunter in Detail! - 29051",
            Category = Locomotive,
            Duration = "6:34",
            Tags = new List<string> { "Diesel", "Heljan" },
        },
        new()
        {
            VideoId = "FXhN-qw7q90",
            Title = "GCR Ruston & Hornsby Review [Hornby R30012]",
            Category = Locomotive,
            Duration = "7:40",
            Tags = new List<string> { "Diesel", "Hornby", "GCR" },
        },
        new()
        {
            VideoId = "ihG3l1_tQOY",
            Title = "BR Class 08 Review [Hornby R3484]",
            Category = Locomotive,
            Duration = "7:05",
            Tags = new List<string> { "Diesel", "Hornby" },
        },
        new()
        {
            VideoId = "ZAGfYbJVEj0",
            Title = "Princess Coronation Class Review [Hornby R3555]",
            Category = Locomotive,
            Duration = "5:07",
            Tags = new List<string> { "Steam", "Hornby", "LMS" },
        },
    };

    public string Category { get; init; } = Locomotive;
    public string Duration { get; init; } = string.Empty;
    public List<string> Tags { get; init; } = new();
    public string ThumbnailUrl => $"https://img.youtube.com/vi/{VideoId}/hqdefault.jpg";
    public string Title { get; init; } = string.Empty;
    public string VideoId { get; init; } = string.Empty;
    public string WatchUrl => $"https://www.youtube.com/watch?v={VideoId}&list={PlaylistId}";
}
