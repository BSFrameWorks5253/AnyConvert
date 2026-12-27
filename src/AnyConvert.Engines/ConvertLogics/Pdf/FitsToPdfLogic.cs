using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for FITS → PDF.</summary>
public sealed class FitsToPdfLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "FITS to PDF";
}
