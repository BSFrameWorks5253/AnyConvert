using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → WBMP.</summary>
public sealed class XbmToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to WBMP";
}
