using eWolfBootstrap.SiteBuilder;
using eWolfBootstrap.SiteBuilder.Attributes;
using eWolfBootstrap.SiteBuilder.Enums;
using RailwayWebBuilderCore.Configuration;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;

namespace RailwayWebBuilderCore._Site.Railways.ABriefHistoryOf;

[PageTitle("ABriefHistoryOfPlaceholder.html")]
[Navigation(NavigationTypes.Main, 2)]
public class BriefHistoryArticlePage : PageDetails
{
    private const string Styles = @"<style>
  .history h2 { margin-top: 2.5rem; padding-bottom: .3rem; border-bottom: 2px solid #dee2e6; }
  .history h3 { margin-top: 1.5rem; font-size: 1.25rem; }
  .history section { scroll-margin-top: 1rem; }
  .history-nav a { display: inline-block; margin: 0 .25rem .5rem 0; padding: .25rem .75rem; background: #e9ecef; border-radius: 1rem; }
  .history .era { font-size: .8rem; font-weight: 700; letter-spacing: 1px; text-transform: uppercase; color: #6c757d; }
  .history .timeline { border-left: 3px solid #007bff; margin-left: .5rem; padding-left: 1.25rem; }
  .history .timeline div { margin-bottom: 1rem; }
  .history .timeline b { display: block; color: #007bff; }
  .history .tablewrap { overflow-x: auto; }
  .history .box { background: #f8f9fa; border: 1px solid #dee2e6; border-left: 5px solid #28a745; border-radius: .5rem; padding: 1rem 1.25rem; margin: 1.25rem 0; }
  .history .box.warn { border-left-color: #ffc107; }
  .history .box ul { margin-bottom: 0; }
  .history figure { margin: 1.5rem auto; max-width: 720px; border: 1px solid #dee2e6; border-radius: .5rem; overflow: hidden; }
  .history figure img { display: block; width: 100%; height: auto; }
  .history figcaption { padding: .6rem .8rem; font-size: .9rem; }
  .history figcaption span { display: block; color: #6c757d; }
  .history .sources, .history .credits { font-size: .9rem; word-break: break-word; }
</style>";

    public BriefHistoryArticlePage()
    {
        WebPage = new WebPage(this);
        WebPage.HtmlPath = Constants.BriefHistoryPath;
        DisplayTitle = "A brief history of";
        MenuTitle = "A brief history of";
        DontShowNavigation = true;
        DontBuildPage = true;
    }

    public _SiteData.BriefHistory History { get; set; }

    public override void CreatePage()
    {
        string heading = WebUtility.HtmlEncode(History.Heading);

        // The header writes this into single quoted attributes, so it must be encoded.
        DisplayTitle = heading;
        MenuTitle = History.Heading;

        WebPage.AddHeader(this, string.Empty);
        WebPage.AddNavigation(NavigationTypes.Main, @"../../");
        WebPage.StartBody();
        WebPage.Append(Styles);

        WebPage.Append("<div class='container mt-4 history'>");

        // Breadcrumb
        WebPage.Append(@"<nav aria-label='breadcrumb' class='mb-3'>
  <ol class='breadcrumb'>
    <li class='breadcrumb-item'><a href='ABriefHistoryOf.html'>A brief history of</a></li>
    <li class='breadcrumb-item active'>" + heading + @"</li>
  </ol>
</nav>");

        // Title block
        WebPage.Append($"<h1>{heading}</h1>");
        WebPage.Append($"<p class='lead'>{WebUtility.HtmlEncode(History.Summary)}</p>");
        WebPage.Append($"<p class='text-muted small mb-3'>&#128197; {History.Published} &nbsp;&#9201; {History.Duration}</p>");

        // YouTube embed
        WebPage.Append($@"<div class='embed-responsive embed-responsive-16by9 mb-4'>
  <iframe class='embed-responsive-item' src='https://www.youtube.com/embed/{History.VideoId}'
    title='{WebUtility.HtmlEncode(History.Title)}' frameborder='0'
    allow='accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture'
    allowfullscreen></iframe>
</div>");

        WebPage.Append(History.Body);

        // YouTube link
        WebPage.Append($@"<div class='my-4'><a href='{WebUtility.HtmlEncode(History.WatchUrl)}' class='btn btn-danger mr-2' target='_blank'>&#9654; Watch on YouTube</a>");
        WebPage.Append(@"<a href='ABriefHistoryOf.html' class='btn btn-outline-secondary'>&larr; Back to A brief history of</a></div>");

        WebPage.Append("</div>");

        WebPage.HtmlTitle = History.PageName;
        WebPage.SetDontBuild = false;

        WebPage.EndBody();
        WebPage.Output();

        CopyImages();
    }

    /// <summary>
    /// Copies the images the text uses from the notes folder to sit beside the page.
    /// </summary>
    private void CopyImages()
    {
        string pageFolder = Path.GetDirectoryName(FullLocalFilename);

        foreach (Match match in Regex.Matches(History.Body, "<img src=\"(images/[^\"]+)\""))
        {
            string image = match.Groups[1].Value;
            string source = Path.Combine(History.SourceFolder, image);
            if (!File.Exists(source))
                continue;

            string destination = Path.Combine(pageFolder, image);
            Directory.CreateDirectory(Path.GetDirectoryName(destination));
            File.Copy(source, destination, true);
        }
    }
}
