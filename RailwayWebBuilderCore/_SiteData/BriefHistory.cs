using RailwayWebBuilderCore._SiteData.BriefHistoryText;
using RailwayWebBuilderCore.Configuration;
using System.Collections.Generic;

namespace RailwayWebBuilderCore._SiteData;

/// <summary>
/// One video from the "A brief history of (UK Wagons)" YouTube playlist, in playlist order.
/// https://www.youtube.com/playlist?list=PLIJBJKWO0wVQ
/// </summary>
public class BriefHistory
{
    public const string PlaylistId = "PLIJBJKWO0wVQ";

    public static readonly IReadOnlyList<BriefHistory> All = new List<BriefHistory>
    {
        new()
        {
            VideoId = "ceTtEO2nrtk",
            Title = "A Brief History of Cattle Wagons | Britain’s Railways 1830–1975",
            Heading = "Cattle Wagons on Britain's Railways",
            Published = "21 November 2026",
            Duration = "9:17",
            Summary = "From the first livestock trains of the 1830s to the last cattle specials of the 1970s, with notes for modelling them on the Misty Valley Railway.",
            NotesFolder = "History of UK Cattle Wagons",
            Body = CattleWagonsText.Body,
        },
        new()
        {
            VideoId = "cWVFmY6F_rI",
            Title = "A Brief History of Conflats | Britain's Door-to-Door Container Wagons",
            Heading = "The Conflat and the Door-to-Door Container",
            Published = "11 December 2026",
            Duration = "7:33",
            Summary = "Short flat wagons that carried Britain's first railway containers from the 1920s, until large modern containers and Freightliner trains took over in the 1960s.",
            NotesFolder = "History of UK Conflats",
            Body = ConflatsText.Body,
        },
        new()
        {
            VideoId = "P_f545Xi15g",
            Title = "A Brief History of Fish Vans | Britain's Overnight Fish Trains",
            Heading = "Fish Vans and the Fish Trains",
            Published = "27 November 2026",
            Duration = "10:01",
            Summary = "How Britain’s fishing ports sent fresh fish to the cities overnight, and the insulated \"Insul-Fish\" and \"Blue Spot\" vans that carried it until road transport took over.",
            NotesFolder = "History of UK Fish Vans",
            Body = FishVansText.Body,
        },
        new()
        {
            VideoId = "MOFQVlcqcvA",
            Title = "A Brief History of Horse Boxes | Express Travel for Racehorses and Their Grooms",
            Heading = "The Railway Horse Box",
            Published = "4 December 2026",
            Duration = "7:37",
            Summary = "Short, passenger-rated vehicles that carried racehorses, show and circus horses at express speed, with a compartment for the groom, until the traffic ended in 1972.",
            NotesFolder = "History of UK Horse Boxes",
            Body = HorseBoxesText.Body,
        },
    };

    public string Body { get; init; } = string.Empty;
    public string Duration { get; init; } = string.Empty;
    public string Heading { get; init; } = string.Empty;

    /// <summary>
    /// Folder holding the notes, and their images, for this video.
    /// </summary>
    public string NotesFolder { get; init; } = string.Empty;

    public string PageName => $"{VideoId}.html";
    public string Published { get; init; } = string.Empty;
    public string SourceFolder => Constants.BriefHistoryNotes + NotesFolder;
    public string Summary { get; init; } = string.Empty;
    public string ThumbnailUrl => $"https://img.youtube.com/vi/{VideoId}/hqdefault.jpg";
    public string Title { get; init; } = string.Empty;
    public string VideoId { get; init; } = string.Empty;
    public string WatchUrl => $"https://www.youtube.com/watch?v={VideoId}&list={PlaylistId}";
}
