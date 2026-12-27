using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PML → PDF.</summary>
public sealed class PmlToPdfLogic : ConversionPairLogicBase
{
    public override string From => "pml";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PML to PDF";
}
