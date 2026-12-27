using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → M2TS.</summary>
public sealed class VobToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to M2TS";
}
