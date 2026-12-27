using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → TS.</summary>
public sealed class AviToTsLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to TS";
}
