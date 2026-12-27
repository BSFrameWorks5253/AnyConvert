using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for JPEG 2000 → PDF.</summary>
public sealed class Jp2ToPdfLogic : ConversionPairLogicBase
{
    public override string From => "jp2";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "JPEG 2000 to PDF";
}
