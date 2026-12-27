using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for SVGZ → PDF.</summary>
public sealed class SvgzToPdfLogic : ConversionPairLogicBase
{
    public override string From => "svgz";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "SVGZ to PDF";
}
