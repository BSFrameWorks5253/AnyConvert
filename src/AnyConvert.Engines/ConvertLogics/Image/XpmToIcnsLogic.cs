using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → ICNS.</summary>
public sealed class XpmToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to ICNS";
}
