using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → OGG.</summary>
public sealed class IfoToOggLogic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to OGG";
}
