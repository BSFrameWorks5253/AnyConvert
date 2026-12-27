using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for WEBP → PDF.</summary>
public sealed class WebpToPdfLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "WEBP to PDF";
}
