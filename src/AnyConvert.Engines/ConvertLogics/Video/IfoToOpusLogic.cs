using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → OPUS.</summary>
public sealed class IfoToOpusLogic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to OPUS";
}
