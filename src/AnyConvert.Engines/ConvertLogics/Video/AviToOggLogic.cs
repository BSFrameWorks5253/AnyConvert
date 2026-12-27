using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → OGG.</summary>
public sealed class AviToOggLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to OGG";
}
