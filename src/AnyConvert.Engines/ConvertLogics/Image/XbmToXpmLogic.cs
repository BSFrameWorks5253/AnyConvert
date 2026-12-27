using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → XPM.</summary>
public sealed class XbmToXpmLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to XPM";
}
