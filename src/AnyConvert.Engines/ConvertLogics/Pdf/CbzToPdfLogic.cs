using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for CBZ → PDF.</summary>
public sealed class CbzToPdfLogic : ConversionPairLogicBase
{
    public override string From => "cbz";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "CBZ to PDF";
}
