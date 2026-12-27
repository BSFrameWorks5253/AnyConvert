using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → JPG.</summary>
public sealed class XpmToJpgLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to JPG";
}
