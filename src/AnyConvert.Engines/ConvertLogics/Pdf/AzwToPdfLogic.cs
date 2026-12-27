using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for AZW → PDF.</summary>
public sealed class AzwToPdfLogic : ConversionPairLogicBase
{
    public override string From => "azw";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "AZW to PDF";
}
