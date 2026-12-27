using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → TS.</summary>
public sealed class WtvToTsLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to TS";
}
