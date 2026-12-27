using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → ICNS.</summary>
public sealed class WbmpToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to ICNS";
}
