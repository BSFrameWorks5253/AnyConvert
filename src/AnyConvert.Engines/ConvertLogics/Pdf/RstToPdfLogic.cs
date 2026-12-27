using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for reStructuredText → PDF.</summary>
public sealed class RstToPdfLogic : ConversionPairLogicBase
{
    public override string From => "rst";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "reStructuredText to PDF";
}
