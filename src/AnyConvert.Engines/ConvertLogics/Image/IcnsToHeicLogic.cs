using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → HEIC.</summary>
public sealed class IcnsToHeicLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to HEIC";
}
