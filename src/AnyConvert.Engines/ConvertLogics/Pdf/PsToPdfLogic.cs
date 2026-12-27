using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PS → PDF.</summary>
public sealed class PsToPdfLogic : ConversionPairLogicBase
{
    public override string From => "ps";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PS to PDF";
}
