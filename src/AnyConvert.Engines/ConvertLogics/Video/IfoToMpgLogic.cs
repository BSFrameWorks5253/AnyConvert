using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → MPEG.</summary>
public sealed class IfoToMpgLogic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "mpg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to MPEG";
}
