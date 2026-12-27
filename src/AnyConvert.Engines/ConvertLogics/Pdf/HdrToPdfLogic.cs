using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Radiance HDR → PDF.</summary>
public sealed class HdrToPdfLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Radiance HDR to PDF";
}
