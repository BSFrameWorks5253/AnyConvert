using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PSB → PDF.</summary>
public sealed class PsbToPdfLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PSB to PDF";
}
