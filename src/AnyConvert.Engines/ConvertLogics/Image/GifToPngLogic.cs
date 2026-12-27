using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → PNG.</summary>
public sealed class GifToPngLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to PNG";
}
