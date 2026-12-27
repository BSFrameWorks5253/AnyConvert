using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → WBMP.</summary>
public sealed class TiffToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to WBMP";
}
