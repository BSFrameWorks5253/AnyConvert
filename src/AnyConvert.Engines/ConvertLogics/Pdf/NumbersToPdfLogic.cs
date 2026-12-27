using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Numbers → PDF.</summary>
public sealed class NumbersToPdfLogic : ConversionPairLogicBase
{
    public override string From => "numbers";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Numbers to PDF";
}
