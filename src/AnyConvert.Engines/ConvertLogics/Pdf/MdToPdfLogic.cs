using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Markdown → PDF.</summary>
public sealed class MdToPdfLogic : ConversionPairLogicBase
{
    public override string From => "md";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Markdown to PDF";
}
