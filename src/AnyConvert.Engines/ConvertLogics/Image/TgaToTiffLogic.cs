using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → TIFF.</summary>
public sealed class TgaToTiffLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to TIFF";
}
