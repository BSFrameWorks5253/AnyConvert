using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for T602 → PDF.</summary>
public sealed class Six02ToPdfLogic : ConversionPairLogicBase
{
    public override string From => "602";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "T602 to PDF";
}
