using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → ICNS.</summary>
public sealed class AvifToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to ICNS";
}
