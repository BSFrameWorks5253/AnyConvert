using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PRC → PDF.</summary>
public sealed class PrcToPdfLogic : ConversionPairLogicBase
{
    public override string From => "prc";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PRC to PDF";
}
