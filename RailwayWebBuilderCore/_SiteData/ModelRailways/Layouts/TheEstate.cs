using RailwayWebBuilderCore.Enums;

namespace RailwayWebBuilderCore._SiteData.ModelRailways.Layouts;

internal class TheEstate : LayoutBase
{
    public TheEstate()
    {
        Name = LayoutNamesEnums.TheEstate;
        Owner = "Amerton Railway";
        Description = "A layout showing models of the locomotives that run on the Amerton Railway.";
    }
}