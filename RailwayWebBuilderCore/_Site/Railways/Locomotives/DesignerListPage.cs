using eWolfBootstrap.SiteBuilder;
using eWolfBootstrap.SiteBuilder.Attributes;
using eWolfBootstrap.SiteBuilder.Enums;
using RailwayWebBuilderCore._SiteData;
using RailwayWebBuilderCore._SiteData.LocoRefs;
using RailwayWebBuilderCore.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace RailwayWebBuilderCore._Site.Railways.Locomotives;

[PageTitle("LocoDesigners.html")]
[Navigation(NavigationTypes.Main, 2)]
public class DesignerListPage : PageDetails
{
    public DesignerListPage()
    {
        WebPage = new WebPage(this);
        DisplayTitle = "Locomotive Designers";
        MenuTitle = "Loco Designers";
        DontShowNavigation = true;
    }

    public override void CreatePage()
    {
        var collectionLookup = BuildCollectionLookup();

        // Loco entries keyed by designer name for detail pages
        var locosByDesigner = UKSteamLocomotiveData.AllLocos
            .GroupBy(e => e.Designer)
            .ToDictionary(g => g.Key, g => g.ToList());

        // Designers sorted chronologically
        var designers = UKSteamLocomotiveData.AllDesigners
            .OrderBy(d => d.ActiveFrom)
            .ToList();

        WebPage.AddHeader(this, string.Empty);
        WebPage.AddNavigation(NavigationTypes.Main, @"../../");
        WebPage.StartBody();
        WebPage.Append("<div class='container mt-4'>");
        WebPage.Append(LocoRef.CreateHero(this));
        WebPage.Append(LocoRef.CreateGroups(this, ""));

        WebPage.Append("<p class='lead mb-4'>The Chief Mechanical Engineers and Locomotive Superintendents who shaped British steam — listed in chronological order of appointment.</p>");
        WebPage.Append("<div class='row'>");

        foreach (var designer in designers)
        {
            string color = GetRailwayColor(designer.RailwayCode);
            string slug = ToSlug(designer.Name);

            locosByDesigner.TryGetValue(designer.Name, out var entries);
            int collectionCount = entries?.Count(e => !string.IsNullOrEmpty(e.CollectionKey)) ?? 0;
            string collBadge = collectionCount > 0
                ? $"<span class='badge badge-light ml-1' style='color:{color}'>{collectionCount} in collection</span>"
                : "";

            WebPage.Append($@"<div class='col-md-3 mb-3'>
  <div class='card h-100' style='border-top: 4px solid {color}'>
    <div class='card-body'>
      <div class='d-flex justify-content-between align-items-start mb-1'>
        <h6 class='card-title mb-0'><a href='Designers/{slug}.html'>{designer.Name}</a></h6>
        <span class='badge' style='background-color:{color};color:#fff;white-space:nowrap'>{designer.RailwayCode}</span>
      </div>
      <p class='text-muted small mb-1'>{designer.ActiveFrom}–{designer.ActiveTo}</p>
      <p class='text-muted small mb-1'>{designer.RailwayName}</p>
      <p class='text-muted small mb-0'><em>{designer.Role}</em>{collBadge}</p>
    </div>
  </div>
</div>");
        }

        WebPage.Append("</div>");
        WebPage.Append("</div>");
        WebPage.EndBody();
        WebPage.Output();

        // Generate individual designer detail pages
        foreach (var designer in designers)
        {
            locosByDesigner.TryGetValue(designer.Name, out var entries);
            UKSteamLocomotiveData.DesignerBios.TryGetValue(designer.Name, out string bio);

            // A designer who served two railways has an entry per post, but only one page.
            var posts = designers.Where(d => d.Name == designer.Name).ToList();
            if (posts[0] != designer)
                continue;

            var page = new SteamReferencePageDetails
            {
                RefTitle = designer.Name,
                CategoryLabel = BuildCareerLabel(posts),
                Description = bio ?? string.Empty,
                DescriptionFooterHtml = BuildSuccessionButtons(posts),
                ProfileHtml = BuildProfile(designer.Name, posts, entries ?? new List<SteamLocoEntry>()),
                Entries = entries ?? new List<SteamLocoEntry>(),
                CollectionLookup = collectionLookup,
                OutputSubPath = Constants.LocoDesigners,
                OutputSlug = $"{ToSlug(designer.Name)}.html",
                SortByBuildDate = true,
                ShowStockTypeLinks = false
            };
            page.CreatePage();
        }
    }

    private static string BuildCareerLabel(List<DesignerInfo> posts)
    {
        var first = posts[0];
        if (posts.Count == 1)
            return $"{first.Role} · {first.RailwayName} · {first.ActiveFrom}–{first.ActiveTo}";

        string railways = string.Join(" and ", posts.Select(p => p.RailwayName));
        return $"{railways} · {first.ActiveFrom}–{posts[posts.Count - 1].ActiveTo}";
    }

    private static string BuildProfile(string name, List<DesignerInfo> posts, List<SteamLocoEntry> entries)
    {
        UKSteamLocomotiveData.DesignerProfiles.TryGetValue(name, out DesignerProfile profile);

        int built = entries.Sum(e => e.TotalProduced);
        var sb = new StringBuilder();

        sb.AppendLine("<div class='row mb-4'>");

        // ── At a glance ──
        sb.AppendLine("<div class='col-md-5 mb-3'>");
        sb.AppendLine("<div class='card h-100'><div class='card-body'>");
        sb.AppendLine("<h6 class='card-title text-muted mb-3'>At a glance</h6>");
        sb.AppendLine("<dl class='row mb-0 small'>");

        if (profile != null)
            sb.AppendLine($"<dt class='col-5'>Lifespan</dt><dd class='col-7'>{profile.Born}–{profile.Died}</dd>");

        if (!string.IsNullOrEmpty(profile?.TrainedAt))
            sb.AppendLine($"<dt class='col-5'>Trained</dt><dd class='col-7'>{profile.TrainedAt}</dd>");

        sb.AppendLine($"<dt class='col-5'>In post</dt><dd class='col-7'>{posts[0].ActiveFrom}–{posts[posts.Count - 1].ActiveTo}</dd>");
        sb.AppendLine($"<dt class='col-5'>Classes listed</dt><dd class='col-7'>{entries.Count}</dd>");

        if (built > 0)
            sb.AppendLine($"<dt class='col-5'>Locomotives built</dt><dd class='col-7'>{built:N0} <span class='text-muted'>(listed classes)</span></dd>");

        sb.AppendLine("</dl>");
        sb.AppendLine("</div></div>");
        sb.AppendLine("</div>");

        // ── Career ──
        sb.AppendLine("<div class='col-md-7 mb-3'>");
        sb.AppendLine("<div class='card h-100'><div class='card-body'>");
        sb.AppendLine("<h6 class='card-title text-muted mb-3'>Career</h6>");

        foreach (var post in posts)
        {
            string color = GetRailwayColor(post.RailwayCode);
            sb.AppendLine($@"<p class='mb-1'>
  <span class='badge mr-1' style='background-color:{color};color:#fff'>{post.RailwayCode}</span>
  <strong>{post.ActiveFrom}–{post.ActiveTo}</strong> {post.Role}, {post.RailwayName}
</p>");
        }

        sb.AppendLine("</div></div>");
        sb.AppendLine("</div>");

        sb.AppendLine("</div>");
        return sb.ToString();
    }

    /// <summary>
    /// Who took this post over. Normally the next appointment on the same railway; where the
    /// department passed to another company — the Grouping, or nationalisation — the designer
    /// data names the successor outright.
    /// </summary>
    private static DesignerInfo SuccessorOf(DesignerInfo post)
    {
        if (!string.IsNullOrEmpty(post.SucceededBy))
        {
            var named = UKSteamLocomotiveData.AllDesigners
                .Where(d => d.Name == post.SucceededBy)
                .OrderBy(d => d.ActiveFrom)
                .ToList();

            // The post the successor held when the handover happened.
            return named.FirstOrDefault(d => d.ActiveTo >= post.ActiveTo) ?? named.FirstOrDefault();
        }

        return UKSteamLocomotiveData.AllDesigners
            .Where(d => d.RailwayCode == post.RailwayCode && d.Name != post.Name && d.ActiveFrom > post.ActiveFrom)
            .OrderBy(d => d.ActiveFrom)
            .FirstOrDefault();
    }

    /// <summary>
    /// The reverse of <see cref="SuccessorOf"/>, so the two always agree. Several pre-Grouping
    /// designers hand over to the same person, so the one who left office latest is the one they
    /// took over from; a genuine tie — the four Big Four CMEs at nationalisation — gives none.
    /// </summary>
    private static DesignerInfo PredecessorOf(DesignerInfo post)
    {
        var candidates = UKSteamLocomotiveData.AllDesigners
            .Where(d => d.ActiveTo <= post.ActiveFrom && SuccessorOf(d) == post)
            .ToList();

        if (candidates.Count == 0)
            return null;

        int latest = candidates.Max(c => c.ActiveTo);
        var closest = candidates.Where(c => c.ActiveTo == latest).ToList();
        return closest.Count == 1 ? closest[0] : null;
    }

    private static string BuildSuccessionButtons(List<DesignerInfo> posts)
    {
        var sb = new StringBuilder();

        foreach (var post in posts)
        {
            var before = PredecessorOf(post);
            var after = SuccessorOf(post);

            if (before == null && after == null)
                continue;

            if (posts.Count > 1)
                sb.AppendLine($"<p class='text-muted small mb-1 mt-3'>{post.RailwayName}</p>");

            sb.AppendLine("<div class='d-flex justify-content-between align-items-center flex-wrap mt-3'>");

            sb.AppendLine(before == null
                ? "<span></span>"
                : $@"<a href='{ToSlug(before.Name)}.html' class='btn btn-sm btn-outline-primary mr-2 mb-1'>
  &larr; Took over from {before.Name}</a>");

            sb.AppendLine(after == null
                ? "<span></span>"
                : $@"<a href='{ToSlug(after.Name)}.html' class='btn btn-sm btn-outline-primary mb-1'>
  Handed over to {after.Name} &rarr;</a>");

            sb.AppendLine("</div>");
        }

        return sb.ToString();
    }

    internal static Dictionary<string, string> BuildCollectionLookup()
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var type in Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => t.IsSubclassOf(typeof(SteamClassBase)) && !t.IsAbstract))
        {
            try
            {
                var sc = (SteamClassBase)Activator.CreateInstance(type);
                if (sc.LocoNumbers.Count > 0)
                    result[sc.ClassName.Trim()] = sc.LocoNumbers[0].Number;
            }
            catch { }
        }
        return result;
    }

    internal static string GetRailwayColor(string code)
    {
        UKSteamLocomotiveData.RailwayColors.TryGetValue(code, out string color);
        return color ?? "#6c757d";
    }

    internal static string ToSlug(string value)
    {
        var s = Regex.Replace(value.ToLowerInvariant(), @"[^a-z0-9]", "-");
        return Regex.Replace(s, @"-+", "-").Trim('-');
    }
}
