using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for WBK → PDF.</summary>
public sealed class WbkToPdfLogic : ConversionPairLogicBase
{
    public override string From => "wbk";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "WBK to PDF";
}
