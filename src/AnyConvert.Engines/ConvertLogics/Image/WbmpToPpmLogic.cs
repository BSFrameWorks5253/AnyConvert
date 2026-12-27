using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → PPM.</summary>
public sealed class WbmpToPpmLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to PPM";
}
