using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for SDA → POTM.</summary>
public sealed class SdaToPotmLogic : ConversionPairLogicBase
{
    public override string From => "sda";
    public override string To => "potm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "SDA to POTM";
}
