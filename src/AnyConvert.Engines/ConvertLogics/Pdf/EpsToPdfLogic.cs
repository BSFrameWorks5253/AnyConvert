using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for EPS → PDF.</summary>
public sealed class EpsToPdfLogic : ConversionPairLogicBase
{
    public override string From => "eps";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "EPS to PDF";
}
