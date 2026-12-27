using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for DPX → PDF.</summary>
public sealed class DpxToPdfLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "DPX to PDF";
}
