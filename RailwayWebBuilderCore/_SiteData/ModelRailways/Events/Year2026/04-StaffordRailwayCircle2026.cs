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

        Layouts.Add(new LayoutDetails(LayoutNamesEnums.AlbertRoad));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Auswiss));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.BartonRoad));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.BoomerangLane));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Bradley));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.BranstonAndHeightington));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.BrettellRoad));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.BristolAvonBridge));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.BrunswickYard));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Burdock));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.CherryWillingham));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.CorporationRoad));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Cottleston));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.CrantockJunction));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.CroftMillWharf));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.CrookedHouse));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.DevilsBridge));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Faringdon));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Freshwater));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.FryersLane));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Funville));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.GaraBridge));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.HardwickGrange));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.HighlandSulzers));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.KnypeBridge));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Linbury));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Lochgorm));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.MewnCof));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Midchester));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Newfield));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.NorthCornwallBrewery));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.OverTheFence));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.PenrhynQuarries));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.QueensburyDepot));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.RedHookBay));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Richmond));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Seagone));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Silverton));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.StEtienne_En_Caux));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.StudioTour));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Swaynton));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.TheElectricTram));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.TheEstate));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Tidworth));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.TrainsPlanesEverything));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Trelissick));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Uppingham));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.WantageTramway));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Wardwood));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.WathRoad));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Wedmore));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.WeekendYard));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.WelfordCoppice));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Wellpark));
        Layouts.Add(new LayoutDetails(LayoutNamesEnums.Zeedijk));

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