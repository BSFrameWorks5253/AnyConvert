using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PSD → PDF.</summary>
public sealed class PsdToPdfLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PSD to PDF";
}
