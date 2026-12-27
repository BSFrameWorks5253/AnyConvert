using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → WBMP.</summary>
public sealed class FitsToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to WBMP";
}
