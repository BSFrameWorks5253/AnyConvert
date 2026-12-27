using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → TIFF.</summary>
public sealed class GifToTiffLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to TIFF";
}
