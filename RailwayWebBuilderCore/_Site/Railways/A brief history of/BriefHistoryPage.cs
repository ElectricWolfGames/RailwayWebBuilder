using eWolfBootstrap.SiteBuilder;
using eWolfBootstrap.SiteBuilder.Attributes;
using eWolfBootstrap.SiteBuilder.Enums;
using RailwayWebBuilderCore._SiteData;
using RailwayWebBuilderCore.Configuration;
using System.Net;
using System.Text;

namespace RailwayWebBuilderCore._Site.Railways.ABriefHistoryOf;

[PageTitle("ABriefHistoryOf.html")]
[Navigation(NavigationTypes.Main, 1)]
public class BriefHistoryPage : PageDetails
{
    public BriefHistoryPage()
    {
        WebPage = new WebPage(this);

        // The folder name has spaces, so it can't come from the namespace.
        WebPage.HtmlPath = Constants.BriefHistoryPath;

        DisplayTitle = "A brief history of";
        MenuTitle = "A brief history of";

        Keywords.AddRange(new[]
        {
            "railway history", "UK wagons", "cattle wagon", "conflat", "fish van", "horse box",
            "British Railways", "model railway",
        });
    }

    public override void CreatePage()
    {
        WebPage.AddHeader(this, string.Empty);
        WebPage.AddNavigation(NavigationTypes.Main, @"../../");
        WebPage.StartBody();

        WebPage.Append("<div class='container mt-4'>");
        WebPage.Append("<h2>A brief history of</h2>");
        WebPage.Append("<p class='lead mb-2'>Short histories of the wagons on Britain's railways. Watch the video, or read the written version.</p>");
        WebPage.Append($@"<p class='mb-4'><a href='https://www.youtube.com/playlist?list={_SiteData.BriefHistory.PlaylistId}'
  class='btn btn-danger' target='_blank'>&#9654; Watch the full playlist on YouTube</a></p>");

        WebPage.Append("<div class='row'>");
        foreach (_SiteData.BriefHistory history in _SiteData.BriefHistory.All)
            WebPage.Append(BuildCard(history));
        WebPage.Append("</div>");

        WebPage.Append("</div>");
        WebPage.EndBody();
        WebPage.Output();

        // Generate the written versions
        foreach (var history in _SiteData.BriefHistory.All)
        {
            var page = new BriefHistoryArticlePage { History = history, RootAddress = RootAddress };
            page.CreatePage();
        }
    }

    private static string BuildCard(_SiteData.BriefHistory history)
    {
        string title = WebUtility.HtmlEncode(history.Title);

        var sb = new StringBuilder();
        sb.AppendLine("<div class='col-md-6 mb-4'>");
        sb.AppendLine("<div class='card h-100'>");
        sb.AppendLine($@"  <a href='{history.PageName}'>
    <img src='{history.ThumbnailUrl}' class='card-img-top' alt='{title}' loading='lazy' style='object-fit:cover;height:260px;'>
  </a>");
        sb.AppendLine("  <div class='card-body d-flex flex-column'>");
        sb.AppendLine($"    <h5 class='card-title'><a href='{history.PageName}'>{title}</a></h5>");
        sb.AppendLine($"    <p class='text-muted small mb-2'>&#128197; {history.Published} &nbsp;&#9201; {history.Duration}</p>");
        sb.AppendLine($"    <p class='card-text flex-grow-1'>{WebUtility.HtmlEncode(history.Summary)}</p>");
        sb.AppendLine("    <div>");
        sb.AppendLine($"      <a href='{history.PageName}' class='btn btn-sm btn-outline-primary mr-2'>Read the written version &rarr;</a>");
        sb.AppendLine($"      <a href='{WebUtility.HtmlEncode(history.WatchUrl)}' class='btn btn-sm btn-outline-danger' target='_blank'>&#9654; Watch on YouTube</a>");
        sb.AppendLine("    </div>");
        sb.AppendLine("  </div>");
        sb.AppendLine("</div>");
        sb.AppendLine("</div>");
        return sb.ToString();
    }
}
