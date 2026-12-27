using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for PNG → PDF.</summary>
public sealed class PngToPdfLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "PNG to PDF";
}
