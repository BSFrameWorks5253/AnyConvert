using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PPSX → PDF.</summary>
public sealed class PpsxToPdfLogic : ConversionPairLogicBase
{
    public override string From => "ppsx";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PPSX to PDF";
}
