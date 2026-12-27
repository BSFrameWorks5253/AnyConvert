using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → QOI.</summary>
public sealed class AsepriteToQoiLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to QOI";
}
