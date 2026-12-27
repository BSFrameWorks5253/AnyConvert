using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for SDA → POTX.</summary>
public sealed class SdaToPotxLogic : ConversionPairLogicBase
{
    public override string From => "sda";
    public override string To => "potx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "SDA to POTX";
}
