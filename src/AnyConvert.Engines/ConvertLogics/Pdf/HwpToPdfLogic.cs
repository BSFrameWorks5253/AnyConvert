using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for HWP → PDF.</summary>
public sealed class HwpToPdfLogic : ConversionPairLogicBase
{
    public override string From => "hwp";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "HWP to PDF";
}
