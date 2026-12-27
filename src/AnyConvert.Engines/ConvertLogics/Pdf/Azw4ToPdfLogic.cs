using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for AZW4 → PDF.</summary>
public sealed class Azw4ToPdfLogic : ConversionPairLogicBase
{
    public override string From => "azw4";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "AZW4 to PDF";
}
