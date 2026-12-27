using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for XPS → PDF.</summary>
public sealed class XpsToPdfLogic : ConversionPairLogicBase
{
    public override string From => "xps";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "XPS to PDF";
}
