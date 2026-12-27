using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → M2TS.</summary>
public sealed class WebmToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to M2TS";
}
