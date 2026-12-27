using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for TGA → PDF.</summary>
public sealed class TgaToPdfLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "TGA to PDF";
}
