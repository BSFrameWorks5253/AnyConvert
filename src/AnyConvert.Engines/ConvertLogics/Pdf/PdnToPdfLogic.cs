using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Paint.NET (PDN) → PDF.</summary>
public sealed class PdnToPdfLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Paint.NET (PDN) to PDF";
}
