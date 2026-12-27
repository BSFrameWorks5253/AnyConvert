using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for AVIF → PDF.</summary>
public sealed class AvifToPdfLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "AVIF to PDF";
}
