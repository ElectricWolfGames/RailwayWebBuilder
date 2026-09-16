using eWolfBootstrap.SiteBuilder;
using eWolfBootstrap.SiteBuilder.Attributes;
using eWolfBootstrap.SiteBuilder.Enums;
using RailwayWebBuilderCore._SiteData;
using System.Linq;
using System.Net;
using System.Text;

namespace RailwayWebBuilderCore._Site.Railways.LocoReviews;

[PageTitle("LocoReviews.html")]
[Navigation(NavigationTypes.Main, 1)]
public class LocoReviewsPage : PageDetails
{
    public LocoReviewsPage()
    {
        WebPage = new WebPage(this);
        DisplayTitle = "Loco Reviews";
        MenuTitle = "Loco Reviews";

        Keywords.AddRange(new[]
        {
            "model railway reviews", "locomotive review", "wagon review", "OO gauge review",
            "Hornby review", "Bachmann review", "Accurascale review", "Heljan review",
            "model train review", "railway YouTube",
        });
    }

    public override void CreatePage()
    {
        WebPage.AddHeader(this, string.Empty);
        WebPage.AddNavigation(NavigationTypes.Main, @"../../");
        WebPage.StartBody();

        WebPage.Append("<div class='container mt-4'>");
        WebPage.Append("<h2>Loco Reviews</h2>");
        WebPage.Append("<p class='lead mb-2'>Our reviews of model railway locomotives and wagons, with a closer look at the detail and how they run.</p>");
        WebPage.Append($@"<p class='mb-4'><a href='https://www.youtube.com/playlist?list={LocoReview.PlaylistId}'
  class='btn btn-danger' target='_blank'>&#9654; Watch the full playlist on YouTube</a></p>");

        WebPage.Append(BuildFilterBar());

        foreach (string category in new[] { LocoReview.Locomotive, LocoReview.Wagon })
        {
            var reviews = LocoReview.All.Where(r => r.Category == category).ToList();
            if (reviews.Count == 0)
                continue;

            WebPage.Append($"<h4 class='mt-4 mb-3 review-group'>{category}s</h4>");
            WebPage.Append("<div class='row review-group-row'>");
            foreach (LocoReview review in reviews)
                WebPage.Append(BuildCard(review));
            WebPage.Append("</div>");
        }

        WebPage.Append("</div>");
        WebPage.EndBody();
        WebPage.Output();
    }

    private static string BuildCard(LocoReview review)
    {
        string title = WebUtility.HtmlEncode(review.Title);
        string tagList = string.Join("|", review.Tags.Prepend(review.Category));

        var sb = new StringBuilder();
        sb.AppendLine($"<div class='col-md-4 mb-4 review-card' data-tags='{tagList}'>");
        sb.AppendLine("<div class='card h-100'>");

        sb.AppendLine($@"  <a href='{review.WatchUrl}' target='_blank'>
    <img src='{review.ThumbnailUrl}' class='card-img-top' alt='{title}' loading='lazy' style='object-fit:cover;height:180px;'>
  </a>");

        sb.AppendLine("  <div class='card-body d-flex flex-column'>");
        sb.AppendLine($"    <h6 class='card-title'><a href='{review.WatchUrl}' target='_blank'>{title}</a></h6>");
        sb.AppendLine($"    <p class='text-muted small mb-2'>&#9201; {review.Duration}</p>");

        if (review.Tags.Count > 0)
        {
            sb.AppendLine("    <div class='mb-2 flex-grow-1'>");
            foreach (string tag in review.Tags)
                sb.AppendLine($"      <span class='badge badge-secondary mr-1'>{WebUtility.HtmlEncode(tag)}</span>");
            sb.AppendLine("    </div>");
        }

        sb.AppendLine($"    <a href='{review.WatchUrl}' target='_blank' class='btn btn-sm btn-outline-primary mt-auto'>&#9654; Watch on YouTube</a>");
        sb.AppendLine("  </div>");
        sb.AppendLine("</div>");
        sb.AppendLine("</div>");
        return sb.ToString();
    }

    private static string BuildFilterBar()
    {
        var allTags = LocoReview.All
            .SelectMany(r => r.Tags.Prepend(r.Category))
            .Distinct()
            .OrderBy(t => t)
            .ToList();

        var sb = new StringBuilder();
        sb.AppendLine("<div class='mb-4'>");
        sb.AppendLine("<h6 class='text-muted mb-2'>Filter by type</h6>");
        sb.AppendLine("<div class='d-flex flex-wrap' id='tag-filters'>");
        sb.AppendLine("<button class='btn btn-sm btn-secondary mr-1 mb-1 tag-filter active' data-tag='all'>All</button>");
        foreach (string tag in allTags)
            sb.AppendLine($"<button class='btn btn-sm btn-outline-secondary mr-1 mb-1 tag-filter' data-tag='{WebUtility.HtmlEncode(tag)}'>{WebUtility.HtmlEncode(tag)}</button>");
        sb.AppendLine("</div>");
        sb.AppendLine("</div>");
        sb.AppendLine(@"<script>
(function() {
    document.getElementById('tag-filters').addEventListener('click', function(e) {
        var btn = e.target.closest('.tag-filter');
        if (!btn) return;
        var tag = btn.getAttribute('data-tag');

        document.querySelectorAll('.tag-filter').forEach(function(b) {
            b.classList.remove('active', 'btn-secondary');
            b.classList.add('btn-outline-secondary');
        });
        btn.classList.add('active', 'btn-secondary');
        btn.classList.remove('btn-outline-secondary');

        document.querySelectorAll('.review-card').forEach(function(card) {
            if (tag === 'all') {
                card.style.display = '';
            } else {
                var tags = card.getAttribute('data-tags').split('|');
                card.style.display = tags.indexOf(tag) >= 0 ? '' : 'none';
            }
        });

        document.querySelectorAll('.review-group').forEach(function(heading) {
            var row = heading.nextElementSibling;
            if (!row) return;
            var anyVisible = false;
            row.querySelectorAll('.review-card').forEach(function(c) {
                if (c.style.display !== 'none') anyVisible = true;
            });
            heading.style.display = anyVisible ? '' : 'none';
            row.style.display = anyVisible ? '' : 'none';
        });
    });
})();
</script>");
        return sb.ToString();
    }
}
