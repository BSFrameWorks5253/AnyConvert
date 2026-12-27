using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DVD-Video folder (IFO) → M2TS.</summary>
public sealed class IfoToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "ifo";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DVD-Video folder (IFO) to M2TS";
}
