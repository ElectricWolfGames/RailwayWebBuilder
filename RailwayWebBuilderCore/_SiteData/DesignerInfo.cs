namespace RailwayWebBuilderCore._SiteData;

public class DesignerInfo
{
    public int ActiveFrom { get; init; }
    public int ActiveTo { get; init; }
    public string Name { get; init; } = string.Empty;
    public string RailwayCode { get; init; } = string.Empty;
    public string RailwayName { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;

    /// <summary>
    /// Who took the department over, where the next appointment is on a different railway — a
    /// handover across the 1923 Grouping or nationalisation. Left empty when the successor is
    /// simply the next appointment on the same railway, which is worked out from the dates.
    /// </summary>
    public string SucceededBy { get; init; } = string.Empty;
}