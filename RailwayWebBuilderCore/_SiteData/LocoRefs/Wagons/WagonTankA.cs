using RailwayWebBuilderCore.Enums;

namespace RailwayWebBuilderCore._SiteData.LocoRefs.Wagons;

public class WagonTank20T : WagonsClassBase
{
    public WagonTank20T()
    {
        ClassName = "Tank A 20T";
        StockType = StockTypes.Wagon;
        Paragraph1 = "Tank, 20T";
        LoadCapacity = "20T";

        LocoNumbers.AddRange(new[]
        {
            new LocoDetails("A4513" ),
            new LocoDetails("A6581" ),
            });
    }
}