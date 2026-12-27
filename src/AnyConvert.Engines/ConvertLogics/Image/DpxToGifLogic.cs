using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → GIF.</summary>
public sealed class DpxToGifLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to GIF";
}
