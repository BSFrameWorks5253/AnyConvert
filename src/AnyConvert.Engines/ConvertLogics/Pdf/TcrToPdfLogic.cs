using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for TCR → PDF.</summary>
public sealed class TcrToPdfLogic : ConversionPairLogicBase
{
    public override string From => "tcr";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "TCR to PDF";
}
