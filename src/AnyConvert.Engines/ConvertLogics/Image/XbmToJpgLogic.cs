using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → JPG.</summary>
public sealed class XbmToJpgLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to JPG";
}
