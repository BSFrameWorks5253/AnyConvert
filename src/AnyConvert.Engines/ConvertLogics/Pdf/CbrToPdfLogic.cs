using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for CBR → PDF.</summary>
public sealed class CbrToPdfLogic : ConversionPairLogicBase
{
    public override string From => "cbr";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "CBR to PDF";
}
