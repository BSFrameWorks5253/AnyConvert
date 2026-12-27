using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → MIFF.</summary>
public sealed class IcnsToMiffLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to MIFF";
}
