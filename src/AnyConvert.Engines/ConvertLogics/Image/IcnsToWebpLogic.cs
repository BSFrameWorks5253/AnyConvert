using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → WEBP.</summary>
public sealed class IcnsToWebpLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to WEBP";
}
