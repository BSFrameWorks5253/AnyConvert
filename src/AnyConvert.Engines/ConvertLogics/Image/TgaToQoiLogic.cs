using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → QOI.</summary>
public sealed class TgaToQoiLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to QOI";
}
