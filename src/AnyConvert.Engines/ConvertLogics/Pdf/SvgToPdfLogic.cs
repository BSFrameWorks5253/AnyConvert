using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for SVG → PDF.</summary>
public sealed class SvgToPdfLogic : ConversionPairLogicBase
{
    public override string From => "svg";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "SVG to PDF";
}
