using RailwayWebBuilderCore._SiteData.ModelRailways.EventLocations;
using RailwayWebBuilderCore.Configuration;
using RailwayWebBuilderCore.Data;
using RailwayWebBuilderCore.Enums;
using RailwayWebBuilderCore.Interfaces;
using System;

namespace RailwayWebBuilderCore._SiteData.ModelRailways.Events.Year2026;

public class StaffordRailwayCircle2026 : ModelEventPageDetails, IBlogger
{
    public StaffordRailwayCircle2026()
    {
        Name = "Stafford Railway Circle";
        Location = new StaffordCountyShowground();
        EventDates = "Sat 26th - Sun 27th September";
        Descrption = "Stafford Railway Circle";
        ImagesPath = Constants.RawDataPath + @"ModelEvents\2024-09-26 StaffordRailwayCircle";
        TripDate = new DateTime(2026, 09, 26);

        YouTubeLink = "https://www.youtube.com/embed/???????????";
        ImageFolder = "20260926-StaffordRailwayCircle";
        Title = "Stafford Railway Circle 2026";
        ImagePreview = "?????????-thumb.JPG";

        Layouts.Add(new LayoutDetails(LayoutNamesEnums.AtherleyNarrows));

        Keywords.AddRange(ModelEventKeywords());
        Keywords.AddRange(new string[] {
            "Stafford Railway Circle",
            "Stafford Railway Circle 2026",
            "Stafford County Showground",
            "Stafford",
            "Staffordshire", });
    }

    public IBlog GetBlog()
    {
        return new Blog
        {
            Name = "Stafford Railway Circle",
            Date = new DateTime(2026, 09, 26),
            Paragraph = "Large Model show at the Stafford County Showground.",
            Link = $"{Constants.ModelEvents}/20260926-StaffordRailwayCircle/index.html",
            ModelEvent = this,
        };
    }
}