using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → TS.</summary>
public sealed class WebmToTsLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to TS";
}
