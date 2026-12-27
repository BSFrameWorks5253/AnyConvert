using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for TIFF → PDF.</summary>
public sealed class TiffToPdfLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "TIFF to PDF";
}
