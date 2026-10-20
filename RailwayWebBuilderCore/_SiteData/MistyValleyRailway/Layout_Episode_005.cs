using RailwayWebBuilderCore._SiteData.MyLayouts.Details;
using RailwayWebBuilderCore.Configuration;
using RailwayWebBuilderCore.Data;
using RailwayWebBuilderCore.Interfaces;
using System;

namespace RailwayWebBuilderCore._SiteData.MistyValleyRailway;

public class Layout_Episode_005 : MistyLayoutBase, IBlogger
{
    public Layout_Episode_005()
    {
        Active = true;
        When = new DateTime(2026, 10, 20);
        EpisodeNumber = 005;

        InitDatedPaths();

        Title = "<h2>005: Weathering and Bridges | Model Railway Episode 5</h2>";
        Details.Append("<p>Welcome back to the Misty Valley Railway!</p>");
        Details.Append("<p></p>");
        Details.Append("<p>In this episode, we're adding more character and realism to the layout. Debbie has been busy weathering some of our locomotives and wagons, giving them that well-used, hard-working railway look.</p>");
        Details.Append("<p>Meanwhile, there's exciting progress on our river crossing, as we've completed the structure of the river bridge! It's another big step forward in bringing Misty Valley Railway to life.</p>");

        Details.Append("</br>");
        YouTubeLink = "NA7UtGIg6Ow";
    }

    public IBlog GetBlog()
    {
        return new Blog
        {
            Name = $"The Misty Valley Railway {EpisodeNumber}",
            Date = When,
            Link = $"{Constants.MVRLayouts}/index.html",
            Paragraph = "Weathering and Bridges",
            KeyImage = $@"{Constants.MVRLayouts}\images\{When.ToString("yyyyMMdd")}\IMG_9247-thumb.JPG",
        };
    }
}