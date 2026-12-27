using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → AAC.</summary>
public sealed class IfoToAacLogic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to AAC";
}
