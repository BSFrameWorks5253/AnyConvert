using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PLT → PDF.</summary>
public sealed class PltToPdfLogic : ConversionPairLogicBase
{
    public override string From => "plt";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PLT to PDF";
}
