using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for HWPX → PDF.</summary>
public sealed class HwpxToPdfLogic : ConversionPairLogicBase
{
    public override string From => "hwpx";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "HWPX to PDF";
}
