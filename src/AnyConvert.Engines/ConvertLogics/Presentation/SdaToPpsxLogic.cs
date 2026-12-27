using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for SDA → PPSX.</summary>
public sealed class SdaToPpsxLogic : ConversionPairLogicBase
{
    public override string From => "sda";
    public override string To => "ppsx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "SDA to PPSX";
}
