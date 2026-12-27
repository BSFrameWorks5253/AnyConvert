using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for AZW3 → PDF.</summary>
public sealed class Azw3ToPdfLogic : ConversionPairLogicBase
{
    public override string From => "azw3";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "AZW3 to PDF";
}
