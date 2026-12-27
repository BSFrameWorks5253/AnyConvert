using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → TS.</summary>
public sealed class MkvToTsLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to TS";
}
