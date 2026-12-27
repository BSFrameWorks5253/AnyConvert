using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PPM → PDF.</summary>
public sealed class PpmToPdfLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PPM to PDF";
}
