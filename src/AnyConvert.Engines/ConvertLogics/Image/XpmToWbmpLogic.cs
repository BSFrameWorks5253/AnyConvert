using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → WBMP.</summary>
public sealed class XpmToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to WBMP";
}
