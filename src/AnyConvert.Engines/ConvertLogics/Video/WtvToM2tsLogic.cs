using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → M2TS.</summary>
public sealed class WtvToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to M2TS";
}
