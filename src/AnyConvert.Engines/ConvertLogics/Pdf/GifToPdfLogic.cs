using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for GIF → PDF.</summary>
public sealed class GifToPdfLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "GIF to PDF";
}
