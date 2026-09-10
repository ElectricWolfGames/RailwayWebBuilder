using eWolfBootstrap.SiteBuilder;
using eWolfBootstrap.SiteBuilder.Attributes;
using eWolfBootstrap.SiteBuilder.Enums;
using RailwayWebBuilderCore._Site.Railways.Locomotives;
using RailwayWebBuilderCore._SiteData;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RailwayWebBuilderCore._Site.Railways;

[PageTitle("Info.html")]
[Navigation(NavigationTypes.Main, 1)]
public class InfoPage : PageDetails
{
    private const int FromYear = 1900;

    public InfoPage()
    {
        WebPage = new WebPage(this);
        DisplayTitle = "Info";
        MenuTitle = "Info";

        Keywords.AddRange(new[]
        {
            "steam locomotive designers", "chief mechanical engineer", "CME",
            "locomotive superintendent", "British steam", "pre-grouping railways",
            "Big Four railways", "Gresley", "Stanier", "Churchward", "Bulleid",
        });
    }

    public override void CreatePage()
    {
        WebPage.AddHeader(this, string.Empty);
        WebPage.AddNavigation(NavigationTypes.Main, @"../");
        WebPage.StartBody();

        WebPage.Append("<div class='container mt-4'>");
        WebPage.Append("<h2>Steam Locomotive Designers, 1900 Onwards</h2>");
        WebPage.Append(@"<p class='lead mb-3'>The men who ran the drawing offices of Britain's main line railways from 1900 to the
end of steam &mdash; when each of them held the post, and which railway they held it for.</p>");
        WebPage.Append(@"<p class='text-muted small mb-4'>Anyone still in post in 1900 is included, so several entries start
earlier. A designer who served two companies appears once for each appointment.</p>");

        // Designers still in post in 1900 or appointed later, earliest appointment first.
        var designers = UKSteamLocomotiveData.AllDesigners
            .Where(d => d.ActiveTo >= FromYear)
            .OrderBy(d => d.ActiveFrom)
            .ThenBy(d => d.Name)
            .ToList();

        WebPage.Append(BuildEra(designers, "Pre-Grouping (to 1922)", d => d.ActiveFrom < 1923,
            "The independent companies, before the 1923 Grouping swept them into the Big Four."));
        WebPage.Append(BuildEra(designers, "The Big Four (1923&ndash;1947)", d => d.ActiveFrom >= 1923 && d.ActiveFrom < 1948,
            "Appointed under the GWR, LMS, LNER and Southern."));
        WebPage.Append(BuildEra(designers, "British Railways (1948 onwards)", d => d.ActiveFrom >= 1948,
            "Nationalisation, the BR Standard classes and the end of steam construction."));

        WebPage.Append("</div>");
        WebPage.EndBody();
        WebPage.Output();
    }

    private static string BuildEra(List<DesignerInfo> designers, string title, System.Func<DesignerInfo, bool> inEra, string blurb)
    {
        var inThisEra = designers.Where(inEra).ToList();
        if (inThisEra.Count == 0)
            return string.Empty;

        var sb = new StringBuilder();
        sb.AppendLine($"<h4 class='mt-4 mb-1'>{title}</h4>");
        sb.AppendLine($"<p class='text-muted small mb-3'>{blurb}</p>");
        sb.AppendLine("<div class='table-responsive mb-4'>");
        sb.AppendLine("<table class='table table-sm table-striped'>");
        sb.AppendLine(@"<thead><tr>
  <th style='width:7rem'>Years</th>
  <th>Designer</th>
  <th>Railway</th>
  <th>Role</th>
</tr></thead>");
        sb.AppendLine("<tbody>");

        foreach (var designer in inThisEra)
        {
            string color = DesignerListPage.GetRailwayColor(designer.RailwayCode);
            string slug = DesignerListPage.ToSlug(designer.Name);

            sb.AppendLine($@"<tr>
  <td class='text-muted'>{designer.ActiveFrom}&ndash;{designer.ActiveTo}</td>
  <td><a href='Locomotives/Designers/{slug}.html'>{designer.Name}</a></td>
  <td><span class='badge mr-1' style='background-color:{color};color:#fff'>{designer.RailwayCode}</span>{designer.RailwayName}</td>
  <td class='text-muted small'>{designer.Role}</td>
</tr>");
        }

        sb.AppendLine("</tbody>");
        sb.AppendLine("</table>");
        sb.AppendLine("</div>");
        return sb.ToString();
    }
}
