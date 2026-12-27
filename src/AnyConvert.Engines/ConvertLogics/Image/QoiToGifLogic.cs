using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → GIF.</summary>
public sealed class QoiToGifLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to GIF";
}
