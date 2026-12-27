using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → APNG.</summary>
public sealed class IcnsToApngLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to APNG";
}
