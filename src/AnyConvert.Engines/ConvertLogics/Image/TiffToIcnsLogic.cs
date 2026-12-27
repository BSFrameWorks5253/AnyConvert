using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → ICNS.</summary>
public sealed class TiffToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to ICNS";
}
