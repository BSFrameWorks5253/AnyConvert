using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → PNG.</summary>
public sealed class TgaToPngLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to PNG";
}
