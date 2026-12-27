using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for RB → PDF.</summary>
public sealed class RbToPdfLogic : ConversionPairLogicBase
{
    public override string From => "rb";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "RB to PDF";
}
