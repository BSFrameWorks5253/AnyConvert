using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → QOI.</summary>
public sealed class PngToQoiLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to QOI";
}
