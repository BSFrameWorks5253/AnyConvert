using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → WBMP.</summary>
public sealed class SgiToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to WBMP";
}
