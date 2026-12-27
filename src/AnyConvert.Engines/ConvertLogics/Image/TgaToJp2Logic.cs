using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → JPEG 2000.</summary>
public sealed class TgaToJp2Logic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to JPEG 2000";
}
