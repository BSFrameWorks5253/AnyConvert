using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for ABW → PDF.</summary>
public sealed class AbwToPdfLogic : ConversionPairLogicBase
{
    public override string From => "abw";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "ABW to PDF";
}
