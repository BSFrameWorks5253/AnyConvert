using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for DST → PDF.</summary>
public sealed class DstToPdfLogic : ConversionPairLogicBase
{
    public override string From => "dst";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "DST to PDF";
}
