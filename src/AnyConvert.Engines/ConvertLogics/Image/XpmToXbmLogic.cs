using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → XBM.</summary>
public sealed class XpmToXbmLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to XBM";
}
