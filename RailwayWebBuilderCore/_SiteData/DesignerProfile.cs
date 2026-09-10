namespace RailwayWebBuilderCore._SiteData;

/// <summary>
/// Person level facts about a locomotive designer. Held separately from <see cref="DesignerInfo"/>,
/// which has one entry per appointment, so a designer who served two railways is described once.
/// </summary>
public class DesignerProfile
{
    public int Born { get; init; }
    public int Died { get; init; }

    /// <summary>Where the designer served their apprenticeship or pupillage. Empty when not recorded.</summary>
    public string TrainedAt { get; init; } = string.Empty;
}
