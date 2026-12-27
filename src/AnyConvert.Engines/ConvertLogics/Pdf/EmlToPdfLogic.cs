using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for EML → PDF.</summary>
public sealed class EmlToPdfLogic : ConversionPairLogicBase
{
    public override string From => "eml";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "EML to PDF";
}
