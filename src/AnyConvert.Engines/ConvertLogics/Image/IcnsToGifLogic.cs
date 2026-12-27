using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → GIF.</summary>
public sealed class IcnsToGifLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to GIF";
}
