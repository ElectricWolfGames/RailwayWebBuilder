using RailwayWebBuilderCore.Enums;

namespace RailwayWebBuilderCore._SiteData.LocoRefs.Wagons;

public class WagonVanfit : WagonsClassBase
{
    public WagonVanfit()
    {
        ClassName = "Vanfit";
        StockType = StockTypes.Wagon;

        Paragraph1 = "";

        LocoNumbers.AddRange(new[]
        {
            new LocoDetails("B779978" ),
            new LocoDetails("B780282" ),
            });
    }
}