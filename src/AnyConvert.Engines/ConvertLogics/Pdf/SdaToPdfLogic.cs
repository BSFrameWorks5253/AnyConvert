using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for SDA → PDF.</summary>
public sealed class SdaToPdfLogic : ConversionPairLogicBase
{
    public override string From => "sda";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "SDA to PDF";
}
