using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for FODP → PDF.</summary>
public sealed class FodpToPdfLogic : ConversionPairLogicBase
{
    public override string From => "fodp";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "FODP to PDF";
}
