using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for LaTeX → PDF.</summary>
public sealed class TexToPdfLogic : ConversionPairLogicBase
{
    public override string From => "tex";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "LaTeX to PDF";
}
