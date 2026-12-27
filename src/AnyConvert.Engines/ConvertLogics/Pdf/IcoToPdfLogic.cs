using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for ICO → PDF.</summary>
public sealed class IcoToPdfLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "ICO to PDF";
}
