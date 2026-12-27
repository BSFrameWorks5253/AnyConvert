using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PPSM → PDF.</summary>
public sealed class PpsmToPdfLogic : ConversionPairLogicBase
{
    public override string From => "ppsm";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PPSM to PDF";
}
