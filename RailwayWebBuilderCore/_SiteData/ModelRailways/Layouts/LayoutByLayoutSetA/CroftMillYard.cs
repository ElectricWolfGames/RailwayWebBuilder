using RailwayWebBuilderCore.Enums;
using RailwayWebBuilderCore.Interfaces;

namespace RailwayWebBuilderCore._SiteData.ModelRailways.Layouts;

internal class CroftMillYard : LayoutBase, ILayoutByLayoutSetA
{
    public CroftMillYard()
    {
        Name = LayoutNamesEnums.CroftMillWharf;
        Owner = "Ian Atkinson";
        Description = "Once upon a time materials for the mill arrived either by barge or into the sidings by rail. Both have now gone, replaced by the new diesel shed where maintenance and refuelling are carried out. A succession of diesels fitted with DCC and sound, most of them weathered, can be seen on shed, and occasionally tank wagons are brought in to top up the main storage tanks at the depot. The layout currently depicts the blue diesel period, and can now also depict the triple grey and Dutch liveries.";
    }
}