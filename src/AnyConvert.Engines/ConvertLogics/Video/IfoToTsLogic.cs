using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → TS.</summary>
public sealed class IfoToTsLogic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to TS";
}
