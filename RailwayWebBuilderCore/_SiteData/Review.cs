using System.Collections.Generic;

namespace RailwayWebBuilderCore._SiteData;

/// <summary>
/// One video from the "Loco Reviews" YouTube playlist, in playlist order.
/// https://www.youtube.com/playlist?list=PLNf9gBDTdAH3IW8Y7GCf_xRjsH_GZXwGw
/// Descriptions are taken from the videos, minus the sign-off and hashtags.
/// </summary>
public class Review
{
    public const string PlaylistId = "PLNf9gBDTdAH3IW8Y7GCf_xRjsH_GZXwGw";

    public const string Locomotive = "Locomotive";
    public const string Wagon = "Wagon";

    public static readonly IReadOnlyList<Review> All = new List<Review>
    {
        new()
        {
            VideoId = "kN8J6WCeA6Q",
            Title = "Heljan BR Class 42 Warship | Review & Running Session",
            Category = Locomotive,
            Published = "10 November 2026",
            Duration = "13:33",
            Model = "Heljan BR Class 42 Warship",
            Description = "Join us as we take a closer look at the Heljan BR Class 42 Warship, one of British Railways' most distinctive diesel locomotives.\n\nIntroduced in the late 1950s, the Class 42 Warships were diesel-hydraulic locomotives designed for the Western Region. With their distinctive shape, impressive performance and powerful engines, they became a familiar sight on express passenger services across the West Country.\n\nIn this video, we'll be exploring the Heljan model, looking at its detailing, finish, and overall appearance before seeing it out on the rails and comparing it with Bachmann's Class 42.",
            Tags = new List<string> { "Diesel", "Heljan", "Bachmann", "Comparison" },
        },
        new()
        {
            VideoId = "FCtjFzXiOiM",
            Title = "Hornby Spam Cans Reviewed (OO Gauge)",
            Category = Locomotive,
            Published = "11 October 2026",
            Duration = "14:30",
            Model = "Hornby Bulleid Pacifics – six models",
            Details = new List<string>
            {
                "R3632 East Asiatic Company",
                "R3860 United States Lines",
                "R3649 Ellerman Lines",
                "R3716 Holland America Line",
                "R3866TMC Winston Churchill",
                "R1119 Boscastle",
            },
            Description = "I've taken a look at the Hornby Bulleid locos; I have six Spam cans on loan to take a look at.",
            Tags = new List<string> { "Steam", "Hornby", "Southern" },
        },
        new()
        {
            VideoId = "srUnF6mzCD0",
            Title = "Heljan Class 47 – A Look Back at the 2002 Model | British Rail Class 47",
            Category = Locomotive,
            Published = "18 September 2026",
            Duration = "10:28",
            Model = "Heljan Class 47 D1519",
            Details = new List<string> { "BR two-tone green", "OO gauge (4mm scale)", "DCC Ready" },
            Description = "In this video we take a look at the Heljan Class 47 model, dating from around 2002, and see how this early Heljan offering stands up today.\n\nThe Class 47 is one of Britain's most recognisable diesel locomotives, and Heljan produced a detailed model of this popular prototype during the early 2000s.",
            Tags = new List<string> { "Diesel", "Heljan" },
        },
        new()
        {
            VideoId = "D-5SpCvPoW8",
            Title = "MR 483 Class 4-4-0 Review | A Closer Look at This Model Railway Locomotive",
            Category = Locomotive,
            Published = "7 September 2026",
            Duration = "19:02",
            Model = "Midland Railway 483 Class 4-4-0",
            Description = "I take a look at this Midland Railway locomotive and test it running on my layout, through sets of points and up an incline, to see how she runs.\n\nLet me know if you have one, and whether you had the same problems I did!",
            Tags = new List<string> { "Steam", "Midland Railway" },
        },
        new()
        {
            VideoId = "-EDi27CQMJU",
            Title = "£60 vs £90: Hornby Railroad vs Bachmann Class 08 Review | Which is Best? R30430 vs 32-107",
            Category = Locomotive,
            Published = "31 July 2026",
            Duration = "12:06",
            Model = "Hornby RailRoad R30430 vs Bachmann Branchline 32-107",
            Description = "A detailed look at two iconic OO gauge shunters: the Hornby RailRoad Class 08 and the Bachmann Branchline Class 08.\n\nWith a £30 price difference between these two models, we wanted to see exactly what you get for your money. We compare the level of detail, the paint finish, and of course put both through their paces with a running test on the layout.\n\nIs the affordable Hornby model the better value choice for your layout, or does the Bachmann version justify the extra investment?",
            Tags = new List<string> { "Diesel", "Hornby", "Bachmann", "Comparison" },
        },
        new()
        {
            VideoId = "birerVHgRDY",
            Title = "Accurascale GWR Manor Class Locomotive Model – Review!",
            Category = Locomotive,
            Published = "11 April 2025",
            Duration = "13:54",
            Model = "Accurascale GWR Manor Class",
            Description = "A close look at the highly anticipated GWR Manor Class model from Accurascale, a stunningly detailed representation of one of the Great Western Railway's most iconic locomotives.\n\nWhether you're a collector, a model railway enthusiast, or simply a fan of classic British steam, this model is sure to impress with its exceptional detail, prototypical accuracy, and smooth performance on the rails.\n\nFrom the intricately detailed cab to the beautifully rendered nameplates, Accurascale's Manor Class is a must-have for any GWR fan or steam-era layout.",
            Tags = new List<string> { "Steam", "Accurascale", "GWR" },
        },
        new()
        {
            VideoId = "YFg9OYFQHmI",
            Title = "Heljan | 35-Ton Esso Silver/Red Tank Wagons Review | Detailed Look & Running Test!",
            Category = Wagon,
            Published = "21 March 2025",
            Duration = "11:01",
            Model = "Heljan 1155 – 35t 'A Tank' ESSO Silver/Red",
            Description = "An in-depth look at the 35-Ton Esso Tank Wagons by Heljan. These iconic tankers were a vital part of Britain's rail freight network, transporting fuel across the country. Heljan has delivered an impressive model packed with fine details, accurate markings, and excellent build quality.",
            Tags = new List<string> { "Heljan", "Tank Wagon" },
        },
        new()
        {
            VideoId = "7lBPf9IiO3g",
            Title = "Accurascale | BR 16T Mineral Wagon - ICI Mond division - REVIEW",
            Category = Wagon,
            Published = "7 March 2025",
            Duration = "12:45",
            Model = "Accurascale ACC1063 – BR 16T Mineral, ICI Mond Division, Blue/Red triple pack",
            Description = "A close look at the BR 16T Mineral Wagon – ICI Mond Division from Accurascale. These iconic wagons played a crucial role in the transport of bulk materials, and Accurascale has done a fantastic job of capturing the details and authenticity of these workhorses of the rails.\n\nJoin me as I take a detailed look at the features and build quality and see how they perform on the layout. If you're a fan of freight rolling stock, this is one you won't want to miss!",
            Tags = new List<string> { "Accurascale", "Mineral Wagon" },
        },
        new()
        {
            VideoId = "WPFsLknlG8M",
            Title = "Accurascale Class 31 Review & Comparison with Bachmann & Hornby | Which One is Best?",
            Category = Locomotive,
            Published = "28 February 2025",
            Duration = "21:31",
            Model = "Accurascale Class 31 vs Bachmann Class 31 (2024) vs Hornby Class 31 (2025)",
            Description = "A closer look at the brand-new Accurascale Class 31 model, put head-to-head with the Bachmann Class 31 (2024) and the Hornby Class 31 (2025) to see how they compare.\n\nWhich Class 31 model stands out as the best? Watch the full review to find out.",
            Tags = new List<string> { "Diesel", "Accurascale", "Bachmann", "Hornby", "Comparison" },
        },
        new()
        {
            VideoId = "pURavmMbFmA",
            Title = "BR Class 07 Review – Heljan's Shunter in Detail! - 29051",
            Category = Locomotive,
            Published = "2 February 2025",
            Duration = "6:34",
            Model = "Heljan 29051 – BR Class 07 D2988",
            Description = "A deep dive into Heljan's BR Class 07, a powerful and compact diesel shunter built for the Southern Region of British Railways. With its unique design, intricate detailing, and smooth running performance, this model is a must-have for shunter fans and railway modellers alike.\n\nWe explore the history of the Class 07, take a detailed look at Heljan's model, and see how it performs on the layout. Whether you're a fan of industrial and dockside shunters or just love classic BR diesels, this is one to watch!",
            Tags = new List<string> { "Diesel", "Heljan" },
        },
        new()
        {
            VideoId = "FXhN-qw7q90",
            Title = "GCR Ruston & Hornsby Review [Hornby R30012]",
            Category = Locomotive,
            Published = "7 July 2024",
            Duration = "7:40",
            Model = "Hornby R30012 – GCR Ruston & Hornsby 48DS 0-4-0 'Qwag' No.1 with flatbed wagon",
            Details = new List<string> { "Era 5", "DCC Ready (6 pin)", "3 pole skew wound motor" },
            Description = "Qwag spent all of its working life at Frederick Parker Ltd in Leicester, operating until 1969 when it was placed into storage.\n\nIt was the first locomotive to be based at the newly preserved Great Central Railway, arriving at Loughborough in 1972. The locomotive was extremely useful in the early days of the railway, performing most of the shunting duties and assisting with the rebuilding of the line. Eventually the needs of the growing line outgrew the locomotive's capabilities, and more powerful shunters were gradually acquired.\n\nQwag fell out of use and spent a number of years in storage at the dock at Quorn. In 2004 it was purchased by one of the volunteers at the Ruddington end, and the locomotive was restored to working condition in 2010.",
            Tags = new List<string> { "Diesel", "Hornby", "GCR" },
        },
        new()
        {
            VideoId = "ihG3l1_tQOY",
            Title = "BR Class 08 Review [Hornby R3484]",
            Category = Locomotive,
            Published = "23 June 2024",
            Duration = "7:05",
            Model = "Hornby R3484 – BR Class 08 0-6-0 diesel-electric shunter",
            Details = new List<string> { "Era 5", "DCC Ready (8 pin)", "5 pole skew wound motor", "NEM couplings" },
            Description = "The British Rail Class 08 is a class of diesel-electric shunting locomotives built by British Railways. As the standard BR general-purpose diesel shunter, the class became a familiar sight at major stations and freight yards. Since their introduction in 1952, however, the nature of rail traffic in Britain has changed considerably, and a large proportion of the class has been withdrawn from mainline use and stored, scrapped, exported or sold to industrial or heritage railways.\n\nThe Class 08 design was based on the LMS 12033 series (later TOPS Class 11). The pioneer locomotive, number 13000, was built in 1952 although it did not enter service until 1953. Production continued until 1962 with 996 locomotives produced, making it the most numerous of any British locomotive class.",
            Tags = new List<string> { "Diesel", "Hornby" },
        },
        new()
        {
            VideoId = "ZAGfYbJVEj0",
            Title = "Princess Coronation Class Review [Hornby R3555]",
            Category = Locomotive,
            Published = "8 June 2024",
            Duration = "5:07",
            Model = "Hornby R3555 – LMS 8P Coronation Class 46256 'Sir William A. Stanier F.R.S.'",
            Details = new List<string> { "Era 5", "DCC Ready (8 pin)", "5 pole skew wound motor" },
            Description = "My review of the Hornby Princess Coronation Class from 2017.\n\nThe real-life version was built between 1937 and 1948, with 38 of them made. The LMS Coronation Class is a class of express passenger steam locomotives designed by William Stanier, and on test they were the most powerful steam locomotives ever used in Britain. They were designed for power, as they were intended for express services between London Euston and Glasgow Central, including the non-stop Coronation Scot.\n\nThe first ten were built in streamlined form in 1937 with a steel casing. From 1944 until production ended in 1948 all new engines were built unstreamlined, and the streamliners had their casings removed.",
            Tags = new List<string> { "Steam", "Hornby", "LMS" },
        },
    };

    public string Category { get; init; } = Locomotive;
    public string Description { get; init; } = string.Empty;
    public List<string> Details { get; init; } = new();
    public string Duration { get; init; } = string.Empty;
    public string Model { get; init; } = string.Empty;
    public string Published { get; init; } = string.Empty;
    public List<string> Tags { get; init; } = new();
    public string ThumbnailUrl => $"https://img.youtube.com/vi/{VideoId}/hqdefault.jpg";
    public string Title { get; init; } = string.Empty;
    public string VideoId { get; init; } = string.Empty;
    public string WatchUrl => $"https://www.youtube.com/watch?v={VideoId}&list={PlaylistId}";
}
