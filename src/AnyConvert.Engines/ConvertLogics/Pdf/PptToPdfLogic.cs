using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PPT → PDF.</summary>
public sealed class PptToPdfLogic : ConversionPairLogicBase
{
    public override string From => "ppt";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PPT to PDF";
}
