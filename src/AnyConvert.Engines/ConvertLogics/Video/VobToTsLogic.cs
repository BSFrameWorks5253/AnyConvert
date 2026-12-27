using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → TS.</summary>
public sealed class VobToTsLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to TS";
}
