using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PCX → PDF.</summary>
public sealed class PcxToPdfLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PCX to PDF";
}
