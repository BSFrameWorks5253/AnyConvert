using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Textile → PDF.</summary>
public sealed class TextileToPdfLogic : ConversionPairLogicBase
{
    public override string From => "textile";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Textile to PDF";
}
