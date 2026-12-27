using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → TS.</summary>
public sealed class MpgToTsLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to TS";
}
