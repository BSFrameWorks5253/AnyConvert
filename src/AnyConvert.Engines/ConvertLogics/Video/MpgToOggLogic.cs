using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → OGG.</summary>
public sealed class MpgToOggLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to OGG";
}
