using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for SDA → PPTM.</summary>
public sealed class SdaToPptmLogic : ConversionPairLogicBase
{
    public override string From => "sda";
    public override string To => "pptm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "SDA to PPTM";
}
