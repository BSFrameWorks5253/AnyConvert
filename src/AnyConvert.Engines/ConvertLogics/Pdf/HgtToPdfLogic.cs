using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for SRTM elevation tile → PDF.</summary>
public sealed class HgtToPdfLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "SRTM elevation tile to PDF";
}
