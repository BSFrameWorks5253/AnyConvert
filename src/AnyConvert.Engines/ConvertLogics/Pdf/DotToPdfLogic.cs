using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for DOT → PDF.</summary>
public sealed class DotToPdfLogic : ConversionPairLogicBase
{
    public override string From => "dot";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "DOT to PDF";
}
