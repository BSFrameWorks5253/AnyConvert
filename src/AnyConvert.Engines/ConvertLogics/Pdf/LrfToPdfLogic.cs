using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for LRF → PDF.</summary>
public sealed class LrfToPdfLogic : ConversionPairLogicBase
{
    public override string From => "lrf";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "LRF to PDF";
}
