using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → AVIF.</summary>
public sealed class IcnsToAvifLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to AVIF";
}
