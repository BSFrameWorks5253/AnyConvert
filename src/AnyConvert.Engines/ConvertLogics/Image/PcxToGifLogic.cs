using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → GIF.</summary>
public sealed class PcxToGifLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to GIF";
}
