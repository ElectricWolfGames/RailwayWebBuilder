using RailwayWebBuilderCore.Enums;
using RailwayWebBuilderCore.Interfaces;

namespace RailwayWebBuilderCore._SiteData.ModelRailways.Layouts;

internal class Burdock : LayoutBase, ILayoutByLayoutSetA
{
    public Burdock()
    {
        Name = LayoutNamesEnums.Burdock;

        Owner = "Dave Westwood";
        Description = "Burdock is a fictional village supposedly along the Golden Valley line between Swindon and Stroud. The name is borrowed from Cider With Rosie by Laurie Lee, which was set not far away in the Slad Valley - Burdock was Rosie's surname. The station is not based on anywhere specific but hopes to convey something of the flavour of this picturesque line. The imaginary history supposes that the station began life as a halt but, following local demands for better facilities, a new station was built at the same time as the conversion from broad gauge in 1872. Nothing much changed in the intervening years until the period depicted, summer 1964, just a few months before most of the stations along the line were closed. The layout is a 12ft x 3ft roundy-roundy with a fiddle yard holding 16 scale length trains. The viewing side features the station set in a steep wooded valley with literally hundreds of hand made trees. Traffic is typical of the time, although various prototype, experimental or proposed locomotives also feature, many scratch built.";
        LayoutByLayoutVideos = ["https://youtu.be/iaUUBBh4mjg"];
    }
}