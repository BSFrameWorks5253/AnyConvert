using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for GIMP (XCF) → PDF.</summary>
public sealed class XcfToPdfLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "GIMP (XCF) to PDF";
}
