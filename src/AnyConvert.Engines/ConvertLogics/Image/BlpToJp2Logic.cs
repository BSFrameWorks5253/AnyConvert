using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Blizzard Texture (BLP) → JPEG 2000.</summary>
public sealed class BlpToJp2Logic : ConversionPairLogicBase
{
    public override string From => "blp";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Blizzard Texture (BLP) to JPEG 2000";
}
