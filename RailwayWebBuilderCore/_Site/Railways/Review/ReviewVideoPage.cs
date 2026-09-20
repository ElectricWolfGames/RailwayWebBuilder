using eWolfBootstrap.SiteBuilder;
using eWolfBootstrap.SiteBuilder.Attributes;
using eWolfBootstrap.SiteBuilder.Enums;
using RailwayWebBuilderCore._SiteData;
using RailwayWebBuilderCore.Configuration;
using System.Net;
using System.Text;

namespace RailwayWebBuilderCore._Site.Railways.Review;

[PageTitle("ReviewVideoPlaceholder.html")]
[Navigation(NavigationTypes.Main, 2)]
public class ReviewVideoPage : PageDetails
{
    public ReviewVideoPage()
    {
        WebPage = new WebPage(this);
        DisplayTitle = "Review";
        MenuTitle = "Review";
        DontShowNavigation = true;
        DontBuildPage = true;
    }

    public _SiteData.Review Review { get; set; }

    public override void CreatePage()
    {
        string title = WebUtility.HtmlEncode(Review.Title);

        DisplayTitle = Review.Title;
        MenuTitle = Review.Title;

        WebPage.AddHeader(this, string.Empty);
        WebPage.AddNavigation(NavigationTypes.Main, @"../../");
        WebPage.StartBody();

        WebPage.Append("<div class='container mt-4'>");

        // Breadcrumb
        WebPage.Append(@"<nav aria-label='breadcrumb' class='mb-3'>
  <ol class='breadcrumb'>
    <li class='breadcrumb-item'><a href='Review.html'>Reviews</a></li>
    <li class='breadcrumb-item active'>" + title + @"</li>
  </ol>
</nav>");

        // Title block
        WebPage.Append($"<h2>{title}</h2>");

        if (!string.IsNullOrEmpty(Review.Model))
            WebPage.Append($"<p class='text-muted mb-1'><strong>{WebUtility.HtmlEncode(Review.Model)}</strong></p>");

        WebPage.Append($"<p class='text-muted small mb-3'>{Review.Category} &nbsp;&#128197; {Review.Published} &nbsp;&#9201; {Review.Duration}</p>");

        // Tags
        if (Review.Tags.Count > 0)
        {
            var tagHtml = new StringBuilder();
            tagHtml.Append("<div class='mb-3'>");
            foreach (var tag in Review.Tags)
                tagHtml.Append($"<span class='badge badge-secondary mr-1'>{WebUtility.HtmlEncode(tag)}</span>");
            tagHtml.Append("</div>");
            WebPage.Append(tagHtml.ToString());
        }

        // YouTube embed
        WebPage.Append($@"<div class='embed-responsive embed-responsive-16by9 mb-4'>
  <iframe class='embed-responsive-item' src='https://www.youtube.com/embed/{Review.VideoId}'
    title='{title}' frameborder='0'
    allow='accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture'
    allowfullscreen></iframe>
</div>");

        // Description, one paragraph per blank line
        if (!string.IsNullOrEmpty(Review.Description))
        {
            string[] paragraphs = Review.Description.Split("\n\n", System.StringSplitOptions.RemoveEmptyEntries);

            WebPage.Append("<div class='card bg-light mb-4'><div class='card-body'>");
            for (int index = 0; index < paragraphs.Length; index++)
            {
                string spacing = index == paragraphs.Length - 1 ? "mb-0" : "mb-3";
                WebPage.Append($"<p class='{spacing}'>{WebUtility.HtmlEncode(paragraphs[index].Trim())}</p>");
            }
            WebPage.Append("</div></div>");
        }

        // Model details
        if (Review.Details.Count > 0)
        {
            var detailHtml = new StringBuilder();
            detailHtml.Append("<div class='card mb-4'><div class='card-body py-2'>");
            detailHtml.Append("<h6 class='text-muted mb-2'>Model details</h6>");
            detailHtml.Append("<ul class='list-unstyled mb-0'>");
            foreach (var detail in Review.Details)
                detailHtml.Append($"<li>&#10003; {WebUtility.HtmlEncode(detail)}</li>");
            detailHtml.Append("</ul></div></div>");
            WebPage.Append(detailHtml.ToString());
        }

        // YouTube link
        WebPage.Append($@"<a href='{WebUtility.HtmlEncode(Review.WatchUrl)}' class='btn btn-danger mr-2' target='_blank'>&#9654; Watch on YouTube</a>");
        WebPage.Append(@"<a href='Review.html' class='btn btn-outline-secondary'>&larr; Back to Reviews</a>");

        WebPage.Append("</div>");

        WebPage.HtmlPath = Constants.Review;
        WebPage.HtmlTitle = $"{Review.VideoId}.html";
        WebPage.SetRootAddress = RootAddress = @"E:\eWolfSiteUploads\Railways";
        WebPage.SetDontBuild = false;

        WebPage.EndBody();
        WebPage.Output();
    }
}
