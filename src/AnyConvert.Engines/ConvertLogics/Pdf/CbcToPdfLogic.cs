using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for CBC → PDF.</summary>
public sealed class CbcToPdfLogic : ConversionPairLogicBase
{
    public override string From => "cbc";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "CBC to PDF";
}
