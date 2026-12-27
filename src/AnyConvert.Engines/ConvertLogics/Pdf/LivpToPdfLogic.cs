using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Live Photo (LIVP) → PDF.</summary>
public sealed class LivpToPdfLogic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Live Photo (LIVP) to PDF";
}
