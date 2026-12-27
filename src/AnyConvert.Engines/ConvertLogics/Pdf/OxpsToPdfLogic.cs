using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for OpenXPS → PDF.</summary>
public sealed class OxpsToPdfLogic : ConversionPairLogicBase
{
    public override string From => "oxps";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "OpenXPS to PDF";
}
