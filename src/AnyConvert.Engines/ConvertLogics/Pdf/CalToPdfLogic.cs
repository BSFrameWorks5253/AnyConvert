using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for CALS raster → PDF.</summary>
public sealed class CalToPdfLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "CALS raster to PDF";
}
