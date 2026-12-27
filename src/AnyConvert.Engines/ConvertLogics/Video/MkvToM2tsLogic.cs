using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → M2TS.</summary>
public sealed class MkvToM2tsLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "m2ts";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to M2TS";
}
