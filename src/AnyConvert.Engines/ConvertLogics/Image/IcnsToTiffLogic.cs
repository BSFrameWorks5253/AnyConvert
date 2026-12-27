using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → TIFF.</summary>
public sealed class IcnsToTiffLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to TIFF";
}
