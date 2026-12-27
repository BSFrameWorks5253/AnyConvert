using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → QOI.</summary>
public sealed class GifToQoiLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to QOI";
}
