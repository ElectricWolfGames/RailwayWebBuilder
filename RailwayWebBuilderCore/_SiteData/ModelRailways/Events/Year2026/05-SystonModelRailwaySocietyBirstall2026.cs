using RailwayWebBuilderCore._SiteData.ModelRailways.EventLocations;
using RailwayWebBuilderCore.Configuration;
using RailwayWebBuilderCore.Data;
using RailwayWebBuilderCore.Enums;
using RailwayWebBuilderCore.Interfaces;
using System;

namespace RailwayWebBuilderCore._SiteData.ModelRailways.Events.Year2026;

public class SystonModelRailwaySocietyBirstall2026 : ModelEventPageDetails, IBlogger
{
    public SystonModelRailwaySocietyBirstall2026()
    {
        Name = "Syston Model Railway Society Birstall 2026";
        Location = new BirstallSystonModelRailwaySociety();
        EventDates = "04 October";
        Descrption = "Syston Model Railway Society";
        ImagesPath = Constants.RawDataPath + @"ModelEvents\2026-10-04 Syston Model Railway";
        TripDate = new DateTime(2026, 10, 03);

        YouTubeLink = "";
        ImageFolder = "20261003-Birstall";
        Title = "Syston Model Railway Society 2026";
        ImagePreview = "IMG_7742-?????.JPG";

        Layouts.Add(new LayoutDetails(LayoutNamesEnums.BrookfieldPark));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.DentonSidings));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.ElmtonBromway));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.LisworthBay));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Llabonk));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.ManversStreet));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.NoPlace));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.OrestoneQuay));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Rawdon));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.TheWarren));

        Keywords.AddRange(ModelEventKeywords());
        Keywords.AddRange(new string[] {
            "Syston Model Railway Society",
            "Syston Model Railway Society Birstall 2026",
            "Syston",
            "Birstall",
            "Birstall Social Club",
            "Leicestershire", });
    }

    public IBlog GetBlog()
    {
        return new Blog
        {
            Name = "Syston Model Railway Society",
            Date = new DateTime(2026, 09, 28),
            Paragraph = "We visited the Syston Model Railway Society on the 3rd and 4th October 2026, lots of amazing models displays.",
            Link = $"{Constants.ModelEvents}/20261003-Birstall/index.html",
            ModelEvent = this,
        };
    }
}