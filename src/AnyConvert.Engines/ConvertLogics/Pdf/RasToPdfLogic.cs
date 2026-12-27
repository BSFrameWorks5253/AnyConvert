using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Sun Raster → PDF.</summary>
public sealed class RasToPdfLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Sun Raster to PDF";
}
