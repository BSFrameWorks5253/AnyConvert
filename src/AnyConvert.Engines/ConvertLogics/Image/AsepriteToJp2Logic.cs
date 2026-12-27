using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → JPEG 2000.</summary>
public sealed class AsepriteToJp2Logic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to JPEG 2000";
}
